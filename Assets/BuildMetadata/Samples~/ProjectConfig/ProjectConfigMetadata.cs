using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace BuildMetadata.Samples
{
    [CustomBuildMetadata]
    public sealed class ProjectConfigMetadata
    {
        private readonly ExampleBuildConfig m_Config;

        public ProjectConfigMetadata()
        {
#if UNITY_EDITOR
            var path = AssetDatabase.GUIDToAssetPath("67f76ed57b4a4b64af2bd95d46a23636");
            if (!string.IsNullOrEmpty(path))
            {
                m_Config = AssetDatabase.LoadAssetAtPath<ExampleBuildConfig>(path);
            }
#else
            m_Config = null;
#endif
        }

        public string ConfigReleaseLabel => m_Config != null ? m_Config.ReleaseLabel : "";
        public string ConfigBackendRegion => m_Config != null ? m_Config.BackendRegion : "";
    }
}
