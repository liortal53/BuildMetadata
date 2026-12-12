namespace BuildMetadata.Samples
{
    [CustomBuildMetadata]
    public sealed class ProjectConfigMetadata
    {
        public string ConfigReleaseLabel { get; } = "";
        public string ConfigBackendRegion { get; } = "";

        public ProjectConfigMetadata()
        {
#if UNITY_EDITOR
            const string configGuid = "67f76ed57b4a4b64af2bd95d46a23636";
            var path = UnityEditor.AssetDatabase.GUIDToAssetPath(configGuid);
            var config = UnityEditor.AssetDatabase.LoadAssetAtPath<ExampleBuildConfig>(path);
            if (config != null)
            {
                ConfigReleaseLabel = config.ReleaseLabel;
                ConfigBackendRegion = config.BackendRegion;
            }
#endif
        }
    }
}
