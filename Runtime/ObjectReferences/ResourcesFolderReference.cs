using System;

namespace GameDevKit.ObjectReferences
{
    /// <summary> Serializes the path of a folder inside a Resources folder as a string. </summary>
    [Serializable]
    public class ResourcesFolderReference : FolderReference
    {
        private const string ResourcesFolder = "/Resources/";

        private string _resourcesPath = string.Empty;
        private string _resourcesPathSource;

        /// <summary>
        /// Path relative to the Resources folder, as expected by <see cref="UnityEngine.Resources.LoadAll(string)"/>.
        /// <br/>E.g. Assets/Resources/Prefabs gives Prefabs.
        /// <br/>The Resources folder itself gives an empty string.
        /// </summary>
        public string ResourcesPath
        {
            get
            {
                // The result is cached per path value, so repeated access does not allocate.
                if (ReferenceEquals(_resourcesPathSource, _path)) { return _resourcesPath; }

                _resourcesPathSource = _path;
                var index = _path.LastIndexOf(ResourcesFolder, StringComparison.Ordinal);
                _resourcesPath = index < 0 ? string.Empty : _path.Substring(index + ResourcesFolder.Length);
                return _resourcesPath;
            }
        }

#if UNITY_EDITOR
        public override bool IsAssetValid
        {
            get
            {
                if (!base.IsAssetValid) { return false; }

                var path = GetAssetPath();
                return path.EndsWith("/Resources", StringComparison.Ordinal) || path.Contains(ResourcesFolder);
            }
        }

        protected override string InvalidAssetMessage => $"{_asset.name} must be a folder inside any Resources folder!";
#endif
    }
}