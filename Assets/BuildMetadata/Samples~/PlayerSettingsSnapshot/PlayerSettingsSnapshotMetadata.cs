namespace BuildMetadata.Samples
{
    [CustomBuildMetadata]
    public sealed class PlayerSettingsSnapshotMetadata
    {
        public string PlayerColorSpace { get; } = "";
        public int PlayerDefaultScreenWidth { get; }
        public int PlayerDefaultScreenHeight { get; }
        public bool PlayerRunInBackground { get; }
        public bool PlayerStripEngineCode { get; }

        public PlayerSettingsSnapshotMetadata()
        {
#if UNITY_EDITOR
            PlayerColorSpace = UnityEditor.PlayerSettings.colorSpace.ToString();
            PlayerDefaultScreenWidth = UnityEditor.PlayerSettings.defaultScreenWidth;
            PlayerDefaultScreenHeight = UnityEditor.PlayerSettings.defaultScreenHeight;
            PlayerRunInBackground = UnityEditor.PlayerSettings.runInBackground;
            PlayerStripEngineCode = UnityEditor.PlayerSettings.stripEngineCode;
#endif
        }
    }
}
