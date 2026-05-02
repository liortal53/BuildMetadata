using UnityEngine;

namespace BuildMetadata
{
    /// <summary>
    /// Runtime API for accessing build metadata.
    /// </summary>
    public static class Build
    {
        private const string CoreResourcePath = "Generated/BuildMetadata";

        private static BuildMetadataData _data;
        private static bool _loaded;

        /// <summary>
        /// The build metadata snapshot. Loaded lazily from Resources on first access.
        /// Returns <c>null</c> if no build has been run yet.
        /// </summary>
        public static BuildMetadataData Metadata {
            get {
                if (!_loaded) {
                    _loaded = true;
                    var asset = Resources.Load<TextAsset>(CoreResourcePath);
                    _data = asset != null ? JsonUtility.FromJson<BuildMetadataData>(asset.text) : null;
                }
                return _data;
            }
        }

        /// <summary>
        /// Clears the cached data, forcing a reload from Resources on next access.
        /// </summary>
        public static void ClearCache()
        {
            _data = null;
            _loaded = false;
        }
    }
}
