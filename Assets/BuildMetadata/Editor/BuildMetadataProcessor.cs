using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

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

            var data = BuildMetadataGenerator.Generate(
                buildGuid:          report.summary.guid.ToString(),
                isDevelopmentBuild: EditorUserBuildSettings.development,
                scriptingDefines:   PlayerSettings.GetScriptingDefineSymbolsForGroup(buildTargetGroup),
                scriptingBackend:   PlayerSettings.GetScriptingBackend(buildTargetGroup).ToString()
            );

            var shortSha = data.GitSha1?.Length >= 7 ? data.GitSha1.Substring(0, 7) : data.GitSha1;
            Debug.Log($"[BuildMetadata] Updated: v{data.AppVersion}, git:{shortSha}");
        }
    }
}
