using System;
using System.Diagnostics;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace BuildInfo.Editor
{
    /// <summary>
    /// Updates BuildInfo asset before each build starts.
    /// </summary>
    public class BuildInfoUpdater : IPreprocessBuildWithReport
    {
        private const string AssetPath = "Assets/BuildInfo/Resources/BuildInfo.asset";
        private const string ResourcesFolder = "Assets/BuildInfo/Resources";

        public int callbackOrder => 0;

        public void OnPreprocessBuild(BuildReport report)
        {
            UpdateBuildInfo(report);
        }

        private static void UpdateBuildInfo(BuildReport report)
        {
            var asset = GetOrCreateAsset();
            var buildTarget = report.summary.platform;
            var buildTargetGroup = BuildPipeline.GetBuildTargetGroup(buildTarget);

            asset.appVersion = Application.version;
            asset.unityVersion = Application.unityVersion;
            asset.androidVersionCode = PlayerSettings.Android.bundleVersionCode;
            asset.iosBuildNumber = PlayerSettings.iOS.buildNumber;
            asset.gitBranch = GetGitBranch();
            asset.gitSha1 = GetGitSha1();
            asset.buildTimestamp = DateTime.UtcNow.ToString("o");
            asset.isDebugBuild = UnityEngine.Debug.isDebugBuild;
            asset.isDevelopmentBuild = EditorUserBuildSettings.development;
            asset.scriptingBackend = PlayerSettings.GetScriptingBackend(buildTargetGroup).ToString();
            asset.bundleIdentifier = Application.identifier;
            asset.scriptingDefines = PlayerSettings.GetScriptingDefineSymbolsForGroup(buildTargetGroup);
            asset.buildMachine = Environment.MachineName;
            asset.buildOS = Environment.OSVersion.ToString();
            asset.buildGuid = report.summary.guid.ToString();

            EditorUtility.SetDirty(asset);
            AssetDatabase.SaveAssets();

            Debug.Log($"[BuildInfo] Updated: v{asset.appVersion}, git:{asset.gitSha1?.Substring(0, Math.Min(7, asset.gitSha1?.Length ?? 0))}");
        }

        private static BuildInfoData GetOrCreateAsset()
        {
            var asset = AssetDatabase.LoadAssetAtPath<BuildInfoData>(AssetPath);

            if (asset == null)
            {
                if (!Directory.Exists(ResourcesFolder))
                {
                    Directory.CreateDirectory(ResourcesFolder);
                    AssetDatabase.Refresh();
                }

                asset = ScriptableObject.CreateInstance<BuildInfoData>();
                AssetDatabase.CreateAsset(asset, AssetPath);
                AssetDatabase.SaveAssets();
                Debug.Log("[BuildInfo] Created new BuildInfo asset.");
            }

            return asset;
        }

        private static string GetGitBranch()
        {
            return RunGitCommand("rev-parse --abbrev-ref HEAD");
        }

        private static string GetGitSha1()
        {
            return RunGitCommand("rev-parse HEAD");
        }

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
                    CreateNoWindow = true
                };

                using (var process = Process.Start(startInfo))
                {
                    if (process == null)
                        return string.Empty;

                    var output = process.StandardOutput.ReadToEnd().Trim();
                    process.WaitForExit();

                    return process.ExitCode == 0 ? output : string.Empty;
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[BuildInfo] Git command failed: {e.Message}");
                return string.Empty;
            }
        }
    }
}
