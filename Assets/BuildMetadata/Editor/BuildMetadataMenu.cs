using UnityEditor;

namespace BuildMetadata.Editor
{
    internal static class BuildMetadataMenu
    {
        [MenuItem("Tools/Build Metadata/Generate Now", priority = 100)]
        private static void GenerateNow()
        {
            BuildMetadataProcessor.Generate();
        }
    }
}
