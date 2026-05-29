using System.IO;
using UnityEditor;
using UnityEngine;

namespace BuildMetadata.Editor
{
    /// <summary>
    /// Ensures BuildMetadata.json exists before entering Play mode.
    /// If the file is already present (e.g. from a prior build or play session) it is
    /// left untouched so there is zero delay. When the file is missing it is regenerated
    /// synchronously — this takes roughly the same time as two git commands + a JSON
    /// write, which is imperceptible in practice.
    /// </summary>
    [InitializeOnLoad]
    internal static class PlayModeMetadataGenerator
    {
        static PlayModeMetadataGenerator()
        {
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
        }

        private static void OnPlayModeStateChanged(PlayModeStateChange state)
        {
            if (state != PlayModeStateChange.ExitingEditMode) return;

            if (File.Exists(BuildMetadataGenerator.JsonPath)) return;

            Debug.Log("[BuildMetadata] JSON not found — generating before Play mode...");

            var targetGroup = EditorUserBuildSettings.selectedBuildTargetGroup;

            var data = BuildMetadataGenerator.Generate(
                buildGuid:          string.Empty,
                isDevelopmentBuild: EditorUserBuildSettings.development,
                scriptingDefines:   PlayerSettings.GetScriptingDefineSymbolsForGroup(targetGroup),
                scriptingBackend:   PlayerSettings.GetScriptingBackend(targetGroup).ToString()
            );

            var shortSha = data.GitSha1?.Length >= 7 ? data.GitSha1.Substring(0, 7) : data.GitSha1;
            Debug.Log($"[BuildMetadata] Generated for Play mode: v{data.AppVersion}, git:{shortSha}");
        }
    }
}
