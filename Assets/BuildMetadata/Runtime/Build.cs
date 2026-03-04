using UnityEngine;

namespace BuildMetadata
{
    /// <summary>
    /// Runtime API for accessing build metadata.
    /// Core data is available via <see cref="Data"/> or the convenience properties.
    /// Extension data added by third-party contributors is available via <see cref="GetExtension{T}"/>.
    /// </summary>
    public static class Build
    {
        private const string CoreResourcePath = "BuildMetadata";

        private static BuildMetadataData _data;
        private static bool _loaded;

        /// <summary>
        /// The core build info snapshot. Loaded lazily from Resources on first access.
        /// Returns <c>null</c> if no build has been run yet.
        /// </summary>
        public static BuildMetadataData Data
        {
            get
            {
                if (!_loaded)
                {
                    _loaded = true;
                    var asset = Resources.Load<TextAsset>(CoreResourcePath);
                    _data = asset != null ? JsonUtility.FromJson<BuildMetadataData>(asset.text) : null;
                }
                return _data;
            }
        }

        // ── Extension API ─────────────────────────────────────────────────────

        /// <summary>
        /// Loads a build info extension by its data type.
        /// The type must be <c>[Serializable]</c> and must have been written by a
        /// corresponding <c>IBuildInfoContributor</c> implementation at build time.
        /// Returns <c>null</c> if the extension was never built.
        /// </summary>
        /// <typeparam name="T">
        /// The extension data class. Must be <c>[Serializable]</c>.
        /// The resource name is derived from <c>typeof(T).Name</c>.
        /// </typeparam>
        public static T GetExtension<T>() where T : class
        {
            var asset = Resources.Load<TextAsset>("BuildMetadata_" + typeof(T).Name);
            return asset != null ? JsonUtility.FromJson<T>(asset.text) : null;
        }

        /// <summary>
        /// Clears the cached core data, forcing a reload from Resources on next access.
        /// Useful in Editor play-mode or when hot-reloading assets.
        /// </summary>
        public static void ClearCache()
        {
            _data = null;
            _loaded = false;
        }
    }
}
