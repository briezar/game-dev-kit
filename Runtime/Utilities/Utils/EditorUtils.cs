#if UNITY_EDITOR

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Pool;
using Debug = UnityEngine.Debug;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace GameDevKit.Editor
{
    public static class EditorUtils
    {
        [MenuItem("Tools/Editor/Test")]
        private static void Test()
        {

        }

        [MenuItem("Tools/Editor/ForceReserializeAssets")]
        public static void ForceReserializeAssets()
        {
            if (EditorUtility.DisplayDialog("Force Reserialize Assets", "Are you sure you want to force reserialize all assets?", "Yes", "No"))
            {
                AssetDatabase.ForceReserializeAssets();
            }
        }

        [MenuItem("Tools/Editor/PrintCachePaths")]
        public static void PrintCachePaths()
        {
            var cachePaths = new List<string>();
            Caching.GetAllCachePaths(cachePaths);
            Debug.Log(cachePaths.JoinToString());

            if (cachePaths.Count == 1)
            {
                EditorUtility.RevealInFinder(cachePaths[0]);
            }
        }

        [MenuItem("Tools/Editor/ClearCache")]
        public static void ClearCache()
        {
            if (Caching.ClearCache())
            {
                Debug.Log("ClearCache success");
            }
            else
            {
                Debug.Log("ClearCache failed");
            }
        }

        [MenuItem("Tools/Editor/OpenApplication_DataPath")]
        public static void OpenApplication_DataPath()
        {
            EditorUtility.RevealInFinder(Application.dataPath);
            Debug.Log($"Application.dataPath: {Application.dataPath}");
        }

        [MenuItem("Tools/Editor/OpenApplication_PersistentDataPath")]
        public static void OpenApplication_PersistentDataPath()
        {
            EditorUtility.RevealInFinder(Application.persistentDataPath);
            Debug.Log($"Application.persistentDataPath: {Application.persistentDataPath}");
        }

        [MenuItem("Tools/Editor/PrintApplicationPaths")]
        public static void PrintApplicationPaths()
        {
            Debug.Log($"Application.dataPath: {Application.dataPath}");
            Debug.Log($"Application.persistentDataPath: {Application.persistentDataPath}");
        }

        [MenuItem("Tools/Set Dirty")]
        private static void SetDirty()
        {
            foreach (var obj in Selection.objects) { SetDirty(obj); }
        }

        public static void SetDirty(Object target)
        {
            if (target == null) { return; }

            EditorUtility.SetDirty(target);

            var isAsset = EditorUtility.IsPersistent(target);
            if (isAsset) { return; }

            GameObject gameObject = target switch
            {
                GameObject go => go,
                Component component => component.gameObject,
                _ => null
            };

            var isSceneObject = gameObject != null && gameObject.scene.IsValid();
            if (!isSceneObject) { return; }
            if (Application.isPlaying) { return; }

            if (PrefabUtility.IsPartOfPrefabInstance(gameObject))
            {
                PrefabUtility.RecordPrefabInstancePropertyModifications(target);

                if (target is GameObject)
                {
                    using var _ = ListPool<Component>.Get(out var components);
                    gameObject.GetComponents(components);

                    foreach (var component in components)
                    {
                        if (component == null) { continue; }
                        PrefabUtility.RecordPrefabInstancePropertyModifications(component);
                    }
                }
            }

            EditorSceneManager.MarkSceneDirty(gameObject.scene);
        }

        public static string[] FindAssetGuids<T>(string filter, params string[] searchInFolders) => FindAssetGuids(typeof(T), filter, searchInFolders);
        public static string[] FindAssetGuids(Type assetType, string filter, params string[] searchInFolders) => FindAssetGuids($"{filter} t:{assetType.Name}", searchInFolders);
        public static string[] FindAssetGuids(string filter, params string[] searchInFolders)
        {
            var guids = AssetDatabase.FindAssets($"{filter} a:assets", searchInFolders?.Where(s => !s.IsNullOrEmpty()).ToArray());
            return guids;
        }

        public static string[] FindAssetPaths<T>(string filter, params string[] searchInFolders) => FindAssetPaths(filter + $" t:{typeof(T).Name}", searchInFolders);
        public static string[] FindAssetPaths(Type assetType, string filter, params string[] searchInFolders) => FindAssetPaths(filter + $" t:{assetType.Name}", searchInFolders);
        public static string[] FindAssetPaths(string filter, params string[] searchInFolders)
        {
            var guids = FindAssetGuids(filter, searchInFolders);
            var paths = guids.Select(guid => AssetDatabase.GUIDToAssetPath(guid)).ToArray();
            return paths;
        }

        public static Object[] FindAssets(string filter, params string[] searchInFolders)
        {
            var guids = FindAssetGuids(filter, searchInFolders);
            var assets = guids.Select(guid =>
            {
                var assetPath = AssetDatabase.GUIDToAssetPath(guid);
                var asset = AssetDatabase.LoadAssetAtPath<Object>(assetPath);
                return asset;
            });

            return assets.ToArray();
        }

        public static T[] FindAssets<T>(params string[] searchInFolders) where T : Object => FindAssetsWithFilter<T>(null, searchInFolders);
        public static T[] FindAssetsWithFilter<T>(string filter, params string[] searchInFolders) where T : Object
        {
            var searchType = typeof(T);
            var isComponent = searchType.Implements<MonoBehaviour>();
            if (isComponent)
            {
                searchType = typeof(GameObject);
            }

            var assets = FindAssets($"{filter} t:{searchType.Name}", searchInFolders);
            if (!isComponent)
            {
                return assets.OfType<T>().ToArray();
            }

            var components = assets.OfType<GameObject>()
                .Select(go => go.TryGetComponent<T>(out var component) ? component : null)
                .Where(c => c != null)
                .ToArray();

            return components;
        }

        public static bool CreateSortingLayer(string sortingLayerName, int? sortingLayerId = null)
        {
            var tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            var sortingLayers = tagManager.FindProperty("m_SortingLayers");

            // Check if the layer already exists
            for (int i = 0; i < sortingLayers.arraySize; i++)
            {
                var element = sortingLayers.GetArrayElementAtIndex(i);
                var nameProp = element.FindPropertyRelative("name");

                if (nameProp.stringValue == sortingLayerName)
                {
                    Debug.Log($"Layer '{sortingLayerName}' already exists.");
                    return false;
                }
            }

            // Add the new layer to the end of the array
            sortingLayers.InsertArrayElementAtIndex(sortingLayers.arraySize);
            var newLayer = sortingLayers.GetArrayElementAtIndex(sortingLayers.arraySize - 1);
            newLayer.FindPropertyRelative("name").stringValue = sortingLayerName;

            var uniqueId = sortingLayerId.GetValueOrDefault() != 0 ? sortingLayerId.Value : GetRandomUnityId(false);
            newLayer.FindPropertyRelative("uniqueID").intValue = uniqueId;

            // Apply changes permanently to the project
            tagManager.ApplyModifiedProperties();
            Debug.Log($"Successfully created Sorting Layer: {sortingLayerName} with ID: {uniqueId}");

            return true;
        }

        public static int GetRandomUnityId(bool allowNegative = true)
        {
            while (true)
            {
                var randomId = Random.Range(int.MinValue, int.MaxValue);
                if (randomId != 0)
                {
                    if (!allowNegative)
                    {
                        if (randomId == int.MinValue) { randomId++; } // prevent overflow
                        randomId *= -1;
                    }
                    return randomId;
                }
            }
        }

        [MenuItem("Tools/Enable Mesh Read-Write")]
        private static void EnableMeshReadWrite()
        {
            // Processes selected Hierarchy GameObjects and Project panel Mesh assets
            foreach (Object obj in Selection.objects)
            {
                if (obj is not Mesh)
                {
                    Debug.LogWarning($"{obj} is not a mesh asset.", obj);
                    continue;
                }

                var so = new SerializedObject(obj);
                var isReadableProp = so.FindProperty("m_IsReadable");

                if (isReadableProp != null)
                {
                    isReadableProp.boolValue = true;
                    so.ApplyModifiedProperties();
                }
                else
                {
                    Debug.LogWarning($"Property `m_IsReadable` is not found on asset.", obj);
                }
            }
            AssetDatabase.SaveAssets();
        }
    }
}

#endif