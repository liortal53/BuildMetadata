using System;
using UnityEngine;

namespace BuildMetadata
{
    /// <summary>
    /// Immutable snapshot of build metadata. Populated by <c>BuildMetadataUpdater</c> at build time
    /// and deserialized from JSON at runtime. All fields are read-only after construction.
    /// Access via <see cref="Build.Data"/>.
    /// </summary>
    [Serializable]
    public class BuildMetadataData
    {
        // Private backing fields — JsonUtility can write these during deserialization,
        // but no external code can modify them after the object is constructed.
        [SerializeField] private string appVersion;
        [SerializeField] private string unityVersion;
        [SerializeField] private int    androidVersionCode;
        [SerializeField] private string iosBuildNumber;
        [SerializeField] private string gitBranch;
        [SerializeField] private string gitSha1;
        [SerializeField] private string buildTimestamp;
        [SerializeField] private bool   isDebugBuild;
        [SerializeField] private bool   isDevelopmentBuild;
        [SerializeField] private string scriptingBackend;
        [SerializeField] private string bundleIdentifier;
        [SerializeField] private string scriptingDefines;
        [SerializeField] private string buildMachine;
        [SerializeField] private string buildOS;
        [SerializeField] private string buildGuid;

        /// <summary>Application version string (<c>Application.version</c>) at build time.</summary>
        public string AppVersion        => appVersion;

        /// <summary>Unity editor version used to produce the build (e.g. <c>"2022.3.0f1"</c>).</summary>
        public string UnityVersion      => unityVersion;

        /// <summary>Android <c>bundleVersionCode</c> at build time. 0 for non-Android builds.</summary>
        public int    AndroidVersionCode => androidVersionCode;

        /// <summary>iOS build number string at build time. Empty for non-iOS builds.</summary>
        public string IosBuildNumber    => iosBuildNumber;

        /// <summary>Git branch that was active at build time. Empty if Git was unavailable.</summary>
        public string GitBranch         => gitBranch;

        /// <summary>Full 40-character Git commit SHA1 at build time. Empty if Git was unavailable.</summary>
        public string GitSha1           => gitSha1;

        /// <summary>ISO 8601 UTC timestamp of when the build started (e.g. <c>"2024-01-15T10:30:00.0000000Z"</c>).</summary>
        public string BuildTimestamp    => buildTimestamp;

        /// <summary><c>true</c> if the build was produced with debug symbols enabled.</summary>
        public bool   IsDebugBuild      => isDebugBuild;

        /// <summary><c>true</c> if the build was produced as a Unity development build.</summary>
        public bool   IsDevelopmentBuild => isDevelopmentBuild;

        /// <summary>Scripting backend used (e.g. <c>"Mono"</c> or <c>"IL2CPP"</c>).</summary>
        public string ScriptingBackend  => scriptingBackend;

        /// <summary>Application bundle identifier (e.g. <c>"com.company.app"</c>).</summary>
        public string BundleIdentifier  => bundleIdentifier;

        /// <summary>Semicolon-separated list of scripting define symbols active at build time.</summary>
        public string ScriptingDefines  => scriptingDefines;

        /// <summary>Hostname of the machine that produced the build.</summary>
        public string BuildMachine      => buildMachine;

        /// <summary>Operating system of the machine that produced the build.</summary>
        public string BuildOS           => buildOS;

        /// <summary>Unique GUID assigned to this specific build by Unity.</summary>
        public string BuildGuid         => buildGuid;
    }
}
