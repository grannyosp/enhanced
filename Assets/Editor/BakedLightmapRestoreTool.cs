#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class BakedLightmapRestoreTool
{
    [Serializable]
    private class JsonRoot
    {
        public string sceneGuid = null;
        public string scenePath = null;
        public string sourceVersion = null;
        public int lightmapsMode = 0;
        public float[] ambientProbeSH = null;
        public JsonLightmap[] lightmaps = null;
        public JsonRenderer[] renderers = null;
    }

    [Serializable]
    private class JsonLightmap
    {
        public string colorGuid = null;
        public string colorPath = null;
        public string dirGuid = null;
        public string dirPath = null;
        public string shadowGuid = null;
        public string shadowPath = null;
    }

    [Serializable]
    private class JsonRenderer
    {
        public int index = 0;
        public int lightmapIndex = 0;
        public float[] lightmapST = null;
        public float[] localPos = null;
        public string targetObject = null;
        public string targetPrefab = null;
        public string hierarchyPath = null;
        public string rendererClass = null;
    }

    [MenuItem("Tools/G2E Restoration/Link 6000.3 LightingData to Scene.unity")]
    public static void LinkSceneLightingData()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        string prevScene = SceneManager.GetActiveScene().path;
        string[] scenes =
        {
            "Assets/Scenes/Menu.unity",
            "Assets/Scenes/Scene.unity",
            "Assets/Scenes/EndScene.unity"
        };

        foreach (string scenePath in scenes)
        {
            string sceneName = Path.GetFileNameWithoutExtension(scenePath);
            string ldPath = $"Assets/Scenes/{sceneName}/LightingData.asset";
            var ld = AssetDatabase.LoadAssetAtPath<LightingDataAsset>(ldPath);
            if (ld == null)
            {
                Debug.LogWarning($"[BakedLightmapRestoreTool] Missing LightingDataAsset at {ldPath}");
                continue;
            }

            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            if (!scene.IsValid()) continue;

            Lightmapping.lightingDataAsset = ld;
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log($"[BakedLightmapRestoreTool] Linked {ldPath} to {scenePath}.");
        }

        AssetDatabase.SaveAssets();
        if (!string.IsNullOrEmpty(prevScene))
            EditorSceneManager.OpenScene(prevScene, OpenSceneMode.Single);
        SceneView.RepaintAll();
    }

    [MenuItem("Tools/G2E Restoration/Build & Apply Restored 6000.6 Lighting")]
    public static void BuildAndApplyAll()
    {
        BuildProfile("Scene", "Assets/Resources/Lighting/Scene_LightingData.json", "Assets/Resources/Lighting/Scene_BakedLightmaps.asset");
        BuildProfile("EndScene", "Assets/Resources/Lighting/EndScene_LightingData.json", "Assets/Resources/Lighting/EndScene_BakedLightmaps.asset");
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        ApplyToActiveScene();
    }

    [MenuItem("Tools/G2E Restoration/Apply Restored Lighting to Active Scene")]
    public static void ApplyToActiveScene()
    {
        var scene = SceneManager.GetActiveScene();
        if (!scene.IsValid()) return;
        var data = Resources.Load<BakedLightmapData>($"Lighting/{scene.name}_BakedLightmaps");
        if (data == null)
        {
            Debug.LogWarning($"[BakedLightmapRestoreTool] No BakedLightmapData found for scene '{scene.name}'. Run 'Build & Apply Restored 6000.6 Lighting' first.");
            return;
        }
        int applied = BakedLightmapRestorer.Apply(data, scene);
        SceneView.RepaintAll();
        Debug.Log($"[BakedLightmapRestoreTool] Applied {data.lightmaps.Length} lightmap(s) onto {applied}/{data.renderers.Length} renderer(s) in '{scene.name}'.");
    }

    private static void BuildProfile(string sceneName, string jsonPath, string assetOutPath)
    {
        if (!File.Exists(jsonPath))
        {
            Debug.LogError($"[BakedLightmapRestoreTool] Missing JSON file: {jsonPath}");
            return;
        }

        string raw = File.ReadAllText(jsonPath);
        var root = JsonUtility.FromJson<JsonRoot>(raw);
        if (root == null || root.lightmaps == null || root.renderers == null)
        {
            Debug.LogError($"[BakedLightmapRestoreTool] Failed to parse JSON: {jsonPath}");
            return;
        }

        var profile = AssetDatabase.LoadAssetAtPath<BakedLightmapData>(assetOutPath);
        if (profile == null)
        {
            profile = ScriptableObject.CreateInstance<BakedLightmapData>();
            AssetDatabase.CreateAsset(profile, assetOutPath);
        }

        profile.sceneName = sceneName;
        profile.lightmapsMode = (LightmapsMode)root.lightmapsMode;
        profile.ambientProbeSH = root.ambientProbeSH;

        profile.lightmaps = new BakedLightmapData.LightmapEntry[root.lightmaps.Length];
        for (int i = 0; i < root.lightmaps.Length; i++)
        {
            var lm = root.lightmaps[i];
            profile.lightmaps[i] = new BakedLightmapData.LightmapEntry
            {
                color = LoadTex(lm.colorPath, lm.colorGuid),
                dir = LoadTex(lm.dirPath, lm.dirGuid),
                shadowMask = LoadTex(lm.shadowPath, lm.shadowGuid)
            };
        }

        var occCounter = new Dictionary<string, int>();
        profile.renderers = new BakedLightmapData.RendererEntry[root.renderers.Length];
        for (int i = 0; i < root.renderers.Length; i++)
        {
            var r = root.renderers[i];
            string path = r.hierarchyPath ?? string.Empty;
            occCounter.TryGetValue(path, out int occ);
            occCounter[path] = occ + 1;
            Vector4 st = (r.lightmapST != null && r.lightmapST.Length == 4)
                ? new Vector4(r.lightmapST[0], r.lightmapST[1], r.lightmapST[2], r.lightmapST[3])
                : new Vector4(1f, 1f, 0f, 0f);
            Vector3 lp = (r.localPos != null && r.localPos.Length == 3)
                ? new Vector3(r.localPos[0], r.localPos[1], r.localPos[2])
                : Vector3.zero;
            profile.renderers[i] = new BakedLightmapData.RendererEntry
            {
                hierarchyPath = path,
                localPos = lp,
                occurrenceIndex = occ,
                lightmapIndex = r.lightmapIndex,
                lightmapST = st
            };
        }

        EditorUtility.SetDirty(profile);
        Debug.Log($"[BakedLightmapRestoreTool] Built {assetOutPath}: {profile.lightmaps.Length} lightmaps, {profile.renderers.Length} renderers.");
    }

    private static Texture2D LoadTex(string path, string guid)
    {
        if (!string.IsNullOrEmpty(path))
        {
            var t = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (t != null) return t;
        }
        if (!string.IsNullOrEmpty(guid))
        {
            string p = AssetDatabase.GUIDToAssetPath(guid);
            if (!string.IsNullOrEmpty(p))
                return AssetDatabase.LoadAssetAtPath<Texture2D>(p);
        }
        return null;
    }
}
#endif
