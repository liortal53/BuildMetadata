using UnityEngine;

namespace BuildMetadata.Samples
{
    public sealed class ExampleBuildConfig : ScriptableObject
    {
        [SerializeField] private string m_ReleaseLabel = "internal-preview";
        [SerializeField] private string m_BackendRegion = "eu-west";

        public string ReleaseLabel => m_ReleaseLabel;
        public string BackendRegion => m_BackendRegion;
    }
}
