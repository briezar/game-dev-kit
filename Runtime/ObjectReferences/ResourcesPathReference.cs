using System;
using System.IO;
using UnityEngine;

namespace GameDevKit.ObjectReferences
{
    /// <summary> Serializes the path of an asset inside a Resources folder as a string. </summary>
    [Serializable]
    public class ResourcesPathReference : PathReference
    {
        private const string ResourcesFolder = "/Resources/";

        private string _resourcesPath = string.Empty;
        private string _resourcesPathSource;

        /// <summary>
        /// Path relative to the Resources folder without extension, as expected by <see cref="Resources.Load(string)"/>.
        /// <br/>E.g. Assets/Resources/Prefabs/Enemy.prefab gives Prefabs/Enemy.
        /// </summary>
        public string ResourcesPath
        {
            get
            {
                // The result is cached per path value, so repeated access does not allocate.
                if (ReferenceEquals(_resourcesPathSource, _path)) { return _resourcesPath; }

                _resourcesPathSource = _path;
                var index = _path.LastIndexOf(ResourcesFolder, StringComparison.Ordinal);
                _resourcesPath = index < 0 ? string.Empty : Path.ChangeExtension(_path.Substring(index + ResourcesFolder.Length), null);
                return _resourcesPath;
            }
        }

#if UNITY_EDITOR
        public override bool IsAssetValid => base.IsAssetValid && GetAssetPath().Contains(ResourcesFolder);

        protected override string InvalidAssetMessage => $"{_asset.name} must be inside a Resources folder!";
#endif
    }
}