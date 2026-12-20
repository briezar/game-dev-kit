using System;
using System.Linq;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace GameDevKit.ObjectReferences
{
    /// <summary> Serializes the path of a folder as a string. </summary>
    // DefaultAsset is in UnityEditor namespace and is used to narrow the object picker to mostly folders.
    [Serializable]
    public class FolderReference
#if UNITY_EDITOR
        : PathReference<DefaultAsset>
#else
        : PathReference
#endif
    {
        /// <summary> Project-relative path of the referenced folder. </summary>
        public string FolderPath => _path;

#if UNITY_EDITOR
        public override bool IsAssetValid => base.IsAssetValid && AssetDatabase.IsValidFolder(GetAssetPath());

        protected override string InvalidAssetMessage => $"{_asset.name} must be a folder!";
#endif
    }

    public static class FolderReferenceExtensions
    {
        /// <summary> Returns the folder path of each reference. </summary>
        public static string[] ToPaths(this FolderReference[] folderReferences) => folderReferences.Select(f => f.FolderPath).ToArray();
    }
}