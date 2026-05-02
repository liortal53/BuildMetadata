using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace BuildMetadata.Editor
{
    /// <summary>
    /// Runs before each build. Writes the unified build metadata JSON.
    /// Core fields are populated directly; fields generated from <see cref="CustomBuildMetadataAttribute"/>
    /// classes are populated via reflection.
    /// </summary>
    public class BuildMetadataProcessor : IPreprocessBuildWithReport
    {
        private const string ResourcesFolder = "Assets/BuildMetadata/Resources/Generated";

        /// <inheritdoc/>
        public int callbackOrder => 0;

        /// <inheritdoc/>
        public void OnPreprocessBuild(BuildReport report)
        {
            var buildTargetGroup = BuildPipeline.GetBuildTargetGroup(report.summary.platform);
            Generate(buildTargetGroup, report.summary.guid.ToString());
        }

        /// <summary>
        /// Generates and writes the build metadata JSON using the active build target.
        /// Can be called without starting a build.
        /// </summary>
        public static void Generate()
        {
            var buildTargetGroup = BuildPipeline.GetBuildTargetGroup(EditorUserBuildSettings.activeBuildTarget);
            Generate(buildTargetGroup, Guid.NewGuid().ToString());
        }

        private static void Generate(BuildTargetGroup buildTargetGroup, string buildGuid)
        {
            var data = new BuildMetadataData(
                appVersion:         Application.version,
                unityVersion:       Application.unityVersion,
                androidVersionCode: PlayerSettings.Android.bundleVersionCode,
                iosBuildNumber:     PlayerSettings.iOS.buildNumber,
                gitBranch:          GitUtility.RunCommand("rev-parse --abbrev-ref HEAD"),
                gitSha1:            GitUtility.RunCommand("rev-parse HEAD"),
                buildTimestamp:     DateTime.UtcNow.ToString("o"),
                isDebugBuild:       Debug.isDebugBuild,
                isDevelopmentBuild: EditorUserBuildSettings.development,
                scriptingBackend:   PlayerSettings.GetScriptingBackend(buildTargetGroup).ToString(),
                bundleIdentifier:   Application.identifier,
                scriptingDefines:   PlayerSettings.GetScriptingDefineSymbolsForGroup(buildTargetGroup),
                buildMachine:       Environment.MachineName,
                buildOS:            Environment.OSVersion.ToString(),
                buildGuid:          buildGuid
            );

            PopulateExtensions(data);

            WriteJson("BuildMetadata", data);

            var shortSha = data.GitSha1?.Length >= 7 ? data.GitSha1.Substring(0, 7) : data.GitSha1;
            Debug.Log($"[BuildMetadata] Updated: v{data.AppVersion}, git:{shortSha}");
        }

        // ── Extension population ──────────────────────────────────────────────

        private static void PopulateExtensions(BuildMetadataData data)
        {
            var dataType = typeof(BuildMetadataData);

            foreach (var type in TypeCache.GetTypesWithAttribute<CustomBuildMetadataAttribute>()) {
                try {
                    var instance = Activator.CreateInstance(type);
                    foreach (var prop in type.GetProperties(BindingFlags.Public | BindingFlags.Instance)) {
                        var fieldName = char.ToLowerInvariant(prop.Name[0]) + prop.Name.Substring(1);
                        var field = dataType.GetField(fieldName, BindingFlags.NonPublic | BindingFlags.Instance);
                        if (field == null) {
                            Debug.LogWarning($"[BuildMetadata] No backing field for {type.Name}.{prop.Name} — rebuild the generator.");
                            continue;
                        }
                        field.SetValue(data, prop.GetValue(instance));
                    }
                    Debug.Log($"[BuildMetadata] Extension populated: {type.Name}");
                }
                catch (Exception e) {
                    Debug.LogWarning($"[BuildMetadata] Extension {type.Name} failed: {e.Message}");
                }
            }
        }

        // ── JSON helpers ──────────────────────────────────────────────────────

        private static void WriteJson(string resourceName, object data)
        {
            WriteJson(resourceName, JsonUtility.ToJson(data, true));
        }

        private static void WriteJson(string resourceName, string json)
        {
            EnsureResourcesFolder();
            var path = $"{ResourcesFolder}/{resourceName}.json";
            File.WriteAllText(path, json);
            AssetDatabase.ImportAsset(path);
        }

        private static void EnsureResourcesFolder()
        {
            if (Directory.Exists(ResourcesFolder)) {
                return;
            }
            Directory.CreateDirectory(ResourcesFolder);
            AssetDatabase.Refresh();
        }
    }
}
