using UnityEditor.Build.Reporting;

namespace BuildMetadata.Editor
{
    /// <summary>
    /// Implement this interface to contribute custom extension data to the build metadata system.
    /// Implementations are discovered automatically via reflection at build time — no registration required.
    ///
    /// For the common case, inherit from <see cref="BuildMetadataContributorBase{T}"/> instead of
    /// implementing this interface directly.
    /// </summary>
    public interface IBuildMetadataContributor
    {
        /// <summary>
        /// Controls the order in which contributors run. Lower values run first.
        /// The core <c>BuildMetadataUpdater</c> always runs at order 0.
        /// </summary>
        int callbackOrder { get; }

        /// <summary>
        /// The name used to identify this extension's JSON asset in Resources.
        /// Must be unique across all contributors. Defaults to the data type name.
        /// The asset is stored as <c>Resources/BuildMetadata_{ExtensionName}.json</c>
        /// and loaded at runtime via <c>Build.GetExtension&lt;T&gt;()</c>.
        /// </summary>
        string ExtensionName { get; }

        /// <summary>
        /// Called before each build. Return a JSON string representing your extension data.
        /// The string is written to Resources and loaded at runtime by <c>Build.GetExtension&lt;T&gt;()</c>.
        /// </summary>
        string Serialize(BuildReport report);
    }
}
