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

            BuildMetadataGenerator.Generate(
                EditorUserBuildSettings.selectedBuildTargetGroup,
                string.Empty,
                "Generated for Play mode");
        }
    }
}
