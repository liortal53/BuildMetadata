using System;
using System.IO;
using UnityEngine;

namespace BuildMetadata.Samples
{
    [CustomBuildMetadata]
    public sealed class PlayerSettingsSnapshotMetadata
    {
        public string SavedPlayerSettingsSnapshot
        {
            get
            {
#if UNITY_EDITOR
                if (Environment.GetEnvironmentVariable("IMAGINARI_CAPTURE_PLAYER_SETTINGS") == "1")
                {
                    var path = Path.Combine(Application.dataPath, "..", "ProjectSettings", "ProjectSettings.asset");
                    return File.ReadAllText(path);
                }
#endif
                return "";
            }
        }
    }
}
