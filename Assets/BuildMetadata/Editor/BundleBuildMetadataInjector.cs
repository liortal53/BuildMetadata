#if UNITY_6000_1_OR_NEWER
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

namespace BuildMetadata.Editor
{
    /// <summary>
    /// Injects build metadata into asset bundle builds (Unity 6.1+).
    /// Implements <see cref="IPostprocessBuildWithContext"/>, which is invoked automatically
    /// by the Unity build pipeline after each bundle build completes.
    /// Writes the same core metadata JSON and contributor extensions as
    /// <see cref="BuildMetadataUpdater"/> does for player builds.
    /// </summary>
    public class BundleBuildMetadataInjector : IPostprocessBuildWithContext
    {
        public int callbackOrder => 0;

        public void OnPostprocessBuild(BuildReport report, IBuildContext context)
        {
            BuildMetadataUpdater.WriteCoreData(report);
            BuildMetadataUpdater.RunContributors(report);
        }
    }
}
#endif
