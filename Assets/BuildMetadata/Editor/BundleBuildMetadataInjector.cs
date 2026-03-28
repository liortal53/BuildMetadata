#if UNITY_6000_1_OR_NEWER
using UnityEditor.Build;

namespace BuildMetadata.Editor
{
    /// <summary>
    /// Injects build metadata into asset bundle builds (Unity 6.1+).
    /// Implements <see cref="IPostprocessBuildWithContext"/>, which is invoked automatically
    /// by the Unity build pipeline after each bundle build completes.
    /// Writes the same core metadata JSON and contributor extensions as
    /// <see cref="BuildMetadataUpdater"/> does for player builds.
    /// Only runs for <see cref="BuildType.AssetBundle"/> builds; player builds are
    /// handled by <see cref="BuildMetadataUpdater"/> via IPreprocessBuildWithReport.
    /// </summary>
    public class BundleBuildMetadataInjector : IPostprocessBuildWithContext
    {
        public int callbackOrder => 0;

        public void OnPostprocessBuild(BuildCallbackContext ctx)
        {
            if (ctx.buildType != BuildType.AssetBundle)
                return;

            BuildMetadataUpdater.WriteCoreData(ctx.report);
            BuildMetadataUpdater.RunContributors(ctx.report);
        }
    }
}
#endif
