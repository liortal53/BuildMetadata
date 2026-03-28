using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace BuildMetadata.Editor
{
    /// <summary>
    /// Runs before each build. Writes the core build metadata JSON and invokes all discovered
    /// <see cref="IBuildMetadataContributor"/> implementations.
    /// </summary>
    public class BuildMetadataUpdater : IPreprocessBuildWithReport
    {
        // Mutable write-only mirror of BuildMetadataData used solely for JSON serialization.
        // Field names must exactly match the [SerializeField] backing fields in BuildMetadataData
        // so that JsonUtility produces matching JSON keys.
        [Serializable]
        private class CoreDataSnapshot
        {
            public string appVersion;
            public string unityVersion;
            public int    androidVersionCode;
            public string iosBuildNumber;
            public string gitBranch;
            public string gitSha1;
            public string buildTimestamp;
            public bool   isDebugBuild;
            public bool   isDevelopmentBuild;
            public string scriptingBackend;
            public string bundleIdentifier;
            public string scriptingDefines;
            public string buildMachine;
            public string buildOS;
            public string buildGuid;
        }

        private const string ResourcesFolder = "Assets/BuildMetadata/Resources";

        public int callbackOrder => 0;

        public void OnPreprocessBuild(BuildReport report)
        {
            WriteCoreData(report);
            RunContributors(report);
        }

        // ── Core data ─────────────────────────────────────────────────────────

        internal static void WriteCoreData(BuildReport report)
        {
            var buildTargetGroup = BuildPipeline.GetBuildTargetGroup(report.summary.platform);

            var data = new CoreDataSnapshot
            {
                appVersion        = Application.version,
                unityVersion      = Application.unityVersion,
                androidVersionCode = PlayerSettings.Android.bundleVersionCode,
                iosBuildNumber    = PlayerSettings.iOS.buildNumber,
                gitBranch         = RunGitCommand("rev-parse --abbrev-ref HEAD"),
                gitSha1           = RunGitCommand("rev-parse HEAD"),
                buildTimestamp    = DateTime.UtcNow.ToString("o"),
                isDebugBuild      = Debug.isDebugBuild,
                isDevelopmentBuild = EditorUserBuildSettings.development,
                scriptingBackend  = PlayerSettings.GetScriptingBackend(buildTargetGroup).ToString(),
                bundleIdentifier  = Application.identifier,
                scriptingDefines  = PlayerSettings.GetScriptingDefineSymbolsForGroup(buildTargetGroup),
                buildMachine      = Environment.MachineName,
                buildOS           = Environment.OSVersion.ToString(),
                buildGuid         = report.summary.guid.ToString(),
            };

            WriteJson("BuildMetadata", data);

            var shortSha = data.gitSha1?.Length >= 7 ? data.gitSha1.Substring(0, 7) : data.gitSha1;
            Debug.Log($"[BuildMetadata] Updated: v{data.appVersion}, git:{shortSha}");
        }

        // ── Contributor discovery ─────────────────────────────────────────────

        internal static void RunContributors(BuildReport report)
        {
            var contributors = FindContributors();
            foreach (var contributor in contributors)
            {
                try
                {
                    var json = contributor.Serialize(report);
                    WriteJson("BuildMetadata_" + contributor.ExtensionName, json);
                    Debug.Log($"[BuildMetadata] Contributor ran: {contributor.GetType().Name}");
                }
                catch (Exception e)
                {
                    Debug.LogWarning($"[BuildMetadata] Contributor {contributor.GetType().Name} failed: {e.Message}");
                }
            }
        }

        private static List<IBuildMetadataContributor> FindContributors()
        {
            var contributorType = typeof(IBuildMetadataContributor);
            var results = new List<IBuildMetadataContributor>();

            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                foreach (var type in assembly.GetTypes())
                {
                    if (!contributorType.IsAssignableFrom(type) || type.IsInterface || type.IsAbstract)
                        continue;

                    try
                    {
                        results.Add((IBuildMetadataContributor)Activator.CreateInstance(type));
                    }
                    catch (Exception e)
                    {
                        Debug.LogWarning($"[BuildMetadata] Could not instantiate contributor {type.Name}: {e.Message}");
                    }
                }
            }

            results.Sort((a, b) => a.callbackOrder.CompareTo(b.callbackOrder));
            return results;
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
            if (Directory.Exists(ResourcesFolder)) return;
            Directory.CreateDirectory(ResourcesFolder);
            AssetDatabase.Refresh();
        }

        // ── Git helpers ───────────────────────────────────────────────────────

        private static string RunGitCommand(string args)
        {
            try
            {
                var projectRoot = Directory.GetParent(Application.dataPath)?.FullName;
                if (string.IsNullOrEmpty(projectRoot))
                    return string.Empty;

                var startInfo = new ProcessStartInfo
                {
                    FileName = "git",
                    Arguments = args,
                    WorkingDirectory = projectRoot,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                };

                using (var process = Process.Start(startInfo))
                {
                    if (process == null) return string.Empty;
                    var output = process.StandardOutput.ReadToEnd().Trim();
                    process.WaitForExit();
                    return process.ExitCode == 0 ? output : string.Empty;
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[BuildMetadata] Git command failed: {e.Message}");
                return string.Empty;
            }
        }
    }
}
