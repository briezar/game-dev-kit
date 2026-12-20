using System;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace GameDevKit.ObjectReferences
{
    /// <summary>
    /// Serializes the path of an asset as a string, so it stays available at runtime.
    /// <br/>The editor rewrites the path from the asset reference on every serialization.
    /// </summary>
    /// <typeparam name="T"> The asset type the editor field accepts. </typeparam>
    [Serializable]
    public abstract class PathReference<T>
#if UNITY_EDITOR
        : ISerializationCallbackReceiver
#endif
        where T : UnityEngine.Object
    {
        // Written only by serialization callbacks.
        [InlineField]
        [HideInInspector]
        [SerializeField] protected string _path = string.Empty;

        /// <summary> Project-relative path of the referenced asset. </summary>
        public string AssetPath => _path;

        public static implicit operator string(PathReference<T> reference) => reference?.AssetPath;

        public override string ToString() => _path;

#if UNITY_EDITOR
        [SerializeField]
        protected T _asset;

        /// <summary> Whether the referenced asset is allowed by this reference type. </summary>
        public virtual bool IsAssetValid => _asset != null;

        protected virtual string InvalidAssetMessage => $"{_asset.name} is not a valid asset!";

        void ISerializationCallbackReceiver.OnBeforeSerialize() => HandleBeforeSerialize();

        // AssetDatabase cannot be used during serialization, so recovery is deferred to the next editor update.
        void ISerializationCallbackReceiver.OnAfterDeserialize() => EditorApplication.update += HandleAfterDeserialize;

        protected T GetAsset() => string.IsNullOrEmpty(_path) ? null : AssetDatabase.LoadAssetAtPath<T>(_path);

        protected string GetAssetPath() => _asset == null ? string.Empty : AssetDatabase.GetAssetPath(_asset);

        protected virtual void HandleBeforeSerialize()
        {
            if (_asset != null && !IsAssetValid)
            {
                Debug.LogError(InvalidAssetMessage);

                // The stored path still points at the last valid asset, so the invalid assignment is reverted.
                _asset = GetAsset();
            }

            _path = GetAssetPath();
        }

        private void HandleAfterDeserialize()
        {
            EditorApplication.update -= HandleAfterDeserialize;

            if (IsAssetValid) { return; }

            // The asset reference can be lost while the path still resolves.
            _asset = GetAsset();
            _path = GetAssetPath();
        }
#endif
    }

    /// <summary> Serializes the path of any asset as a string. </summary>
    [Serializable]
    public class PathReference : PathReference<UnityEngine.Object> { }
}