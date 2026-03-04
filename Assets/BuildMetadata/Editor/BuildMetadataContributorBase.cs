using UnityEditor.Build.Reporting;
using UnityEngine;

namespace BuildMetadata.Editor
{
    /// <summary>
    /// Convenience base class for build metadata contributors.
    /// Handles JSON serialization automatically — just implement <see cref="GetData"/>.
    ///
    /// Usage:
    /// <code>
    /// // 1. Define your data class (Runtime assembly):
    /// [Serializable]
    /// public class MyCIData
    /// {
    ///     public string pipelineId;
    ///     public string triggeredBy;
    /// }
    ///
    /// // 2. Define your contributor (Editor assembly):
    /// public class MyCIContributor : BuildMetadataContributorBase<<MyCIData>
    /// {
    ///     protected override MyCIData GetData(BuildReport report)
    ///     {
    ///         return new MyCIData
    ///         {
    ///             pipelineId = Environment.GetEnvironmentVariable("CI_PIPELINE_ID"),
    ///             triggeredBy = Environment.GetEnvironmentVariable("CI_TRIGGERER"),
    ///         };
    ///     }
    /// }
    ///
    /// // 3. Read at runtime:
    /// var ci = Build.GetExtension&lt;MyCIData&gt;();
    /// Debug.Log(ci.pipelineId);
    /// </code>
    /// </summary>
    /// <typeparam name="T">
    /// Your extension data class. Must be <c>[Serializable]</c> and live in a Runtime assembly
    /// so it is available both at build time and at runtime.
    /// </typeparam>
    public abstract class BuildMetadataContributorBase<T> : IBuildMetadataContributor where T : class, new()
    {
        /// <inheritdoc/>
        public virtual int callbackOrder => 0;

        /// <inheritdoc/>
        /// Defaults to <c>typeof(T).Name</c>. Override to use a custom identifier.
        public virtual string ExtensionName => typeof(T).Name;

        /// <summary>
        /// Return an instance of <typeparamref name="T"/> populated with your build-time data.
        /// </summary>
        protected abstract T GetData(BuildReport report);

        /// <inheritdoc/>
        public string Serialize(BuildReport report) => JsonUtility.ToJson(GetData(report), true);
    }
}
