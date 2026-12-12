using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace BuildMetadata.Editor
{
    /// <summary>
    /// Shared logic for generating and writing the BuildMetadata JSON.
    /// Used by both the build pipeline hook and the play-mode hook.
    /// </summary>
    internal static class BuildMetadataGenerator
    {
        internal const string ResourcesFolder = "Assets/BuildMetadata/Resources/Generated";
        internal const string ResourceName = "BuildMetadata";

        internal static string JsonPath => $"{ResourcesFolder}/{ResourceName}.json";

        /// <summary>
        /// Generates and writes BuildMetadata.json. Pass an empty string for
        /// <paramref name="buildGuid"/> when not running inside an actual build.
        /// </summary>
        internal static void Generate(BuildTargetGroup targetGroup, string buildGuid, string logAction)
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
                scriptingBackend:   PlayerSettings.GetScriptingBackend(targetGroup).ToString(),
                bundleIdentifier:   Application.identifier,
                scriptingDefines:   PlayerSettings.GetScriptingDefineSymbolsForGroup(targetGroup),
                buildMachine:       Environment.MachineName,
                buildOS:            Environment.OSVersion.ToString(),
                buildGuid:          buildGuid
            );

            PopulateExtensions(data);
            WriteJson(data);

            var shortSha = data.GitSha1?.Length >= 7 ? data.GitSha1.Substring(0, 7) : data.GitSha1;
            Debug.Log($"[BuildMetadata] {logAction}: v{data.AppVersion}, git:{shortSha}");
        }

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
                }
                catch (Exception e) {
                    Debug.LogWarning($"[BuildMetadata] Extension {type.Name} failed: {e.Message}");
                }
            }
        }

        private static void WriteJson(object data)
        {
            EnsureResourcesFolder();
            File.WriteAllText(JsonPath, JsonUtility.ToJson(data, true));
            AssetDatabase.ImportAsset(JsonPath);
        }

        private static void EnsureResourcesFolder()
        {
            if (Directory.Exists(ResourcesFolder)) return;
            Directory.CreateDirectory(ResourcesFolder);
            AssetDatabase.Refresh();
        }
    }
}
