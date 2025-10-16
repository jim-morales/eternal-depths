#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class ED_ProjectBootstrap
{
    [MenuItem("EternalDepths/Run Project Bootstrap")]
    public static void Run()
    {
        SetupLayers();
        SetupSortingLayers();
        Physics2D.queriesStartInColliders = false;
        QualitySettings.vSyncCount = 0; // en runtime fijaremos Application.targetFrameRate
        Debug.Log("[EternalDepths] Project bootstrap completed.");
    }

    // ---------- LAYERS ----------
    static void SetupLayers()
    {
        string[] layers = { "Player", "Enemy", "World", "Hazard", "Pickup", "NoCollision" };
        foreach (var l in layers) CreateLayerIfNotExists(l);
    }

    static void CreateLayerIfNotExists(string layerName)
    {
        var tagMgr = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        var layersProp = tagMgr.FindProperty("layers");

        // Ya existe
        for (int i = 0; i < layersProp.arraySize; i++)
        {
            var sp = layersProp.GetArrayElementAtIndex(i);
            if (!string.IsNullOrEmpty(sp.stringValue) && sp.stringValue == layerName) return;
        }

        // Busca slot libre (8..31)
        for (int i = 8; i < 32; i++)
        {
            var sp = layersProp.GetArrayElementAtIndex(i);
            if (sp != null && string.IsNullOrEmpty(sp.stringValue))
            {
                sp.stringValue = layerName;
                tagMgr.ApplyModifiedProperties();
                return;
            }
        }

        Debug.LogWarning($"[ED] No hay espacio libre para layer '{layerName}' (8..31).");
    }

    // ---------- SORTING LAYERS ----------
    static void SetupSortingLayers()
    {
        var tagMgr = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        var sorting = tagMgr.FindProperty("m_SortingLayers");
        string[] names = { "Background", "World", "Player", "FX", "UI" };

        foreach (var name in names)
        {
            bool exists = false;
            for (int i = 0; i < sorting.arraySize; i++)
            {
                var e = sorting.GetArrayElementAtIndex(i);
                if (e.FindPropertyRelative("name").stringValue == name) { exists = true; break; }
            }

            if (!exists)
            {
                sorting.InsertArrayElementAtIndex(sorting.arraySize);
                var e = sorting.GetArrayElementAtIndex(sorting.arraySize - 1);
                e.FindPropertyRelative("name").stringValue = name;
                e.FindPropertyRelative("uniqueID").intValue = GenerateUniqueSortingLayerID(sorting);
                e.FindPropertyRelative("locked").boolValue = false;
            }
        }

        tagMgr.ApplyModifiedProperties();
    }

    static int GenerateUniqueSortingLayerID(SerializedProperty sorting)
    {
        var used = new HashSet<int>();
        for (int i = 0; i < sorting.arraySize; i++)
        {
            var e = sorting.GetArrayElementAtIndex(i);
            used.Add(e.FindPropertyRelative("uniqueID").intValue);
        }

        var rnd = new System.Random();
        int id;
        do { id = rnd.Next(1, int.MaxValue); } while (used.Contains(id));
        return id;
    }
}
#endif
