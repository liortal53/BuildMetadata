using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

namespace BuildMetadata.Editor
{
    /// <summary>
    /// Runs before each build. Writes the unified build metadata JSON.
    /// Core fields are populated directly; fields generated from <see cref="CustomBuildMetadataAttribute"/>
    /// classes are populated via reflection.
    /// </summary>
    public class BuildMetadataProcessor : IPreprocessBuildWithReport
    {
        /// <inheritdoc/>
        public int callbackOrder => 0;

        /// <inheritdoc/>
        public void OnPreprocessBuild(BuildReport report)
        {
            var buildTargetGroup = BuildPipeline.GetBuildTargetGroup(report.summary.platform);

            BuildMetadataGenerator.Generate(buildTargetGroup, report.summary.guid.ToString(), "Updated");
        }
    }
}
