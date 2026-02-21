using UnityEngine;

namespace BuildInfo
{
    /// <summary>
    /// Runtime-accessible ScriptableObject holding build information.
    /// Values are captured automatically before each build.
    /// </summary>
    public class BuildInfoData : ScriptableObject
    {
        public string appVersion;
        public string unityVersion;
        public int androidVersionCode;
        public string iosBuildNumber;
        public string gitBranch;
        public string gitSha1;
        public string buildTimestamp;
        public bool isDebugBuild;
        public bool isDevelopmentBuild;
        public string scriptingBackend;
        public string bundleIdentifier;
        public string scriptingDefines;
        public string buildMachine;
        public string buildOS;
        public string buildGuid;

        /// <summary>
        /// Loads the BuildInfo asset from Resources.
        /// </summary>
        /// <returns>The BuildInfoData instance, or null if not found.</returns>
        public static BuildInfoData Load() => Resources.Load<BuildInfoData>("BuildInfo");
    }
}
