using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

/// <summary>
/// Automatically applies restored Unity 6000.6.0f1 baked lightmaps (textures, mode, ambient SH probe,
/// and per-renderer lightmapIndex / lightmapScaleOffset) when Scene or EndScene loads in Unity 6.3.
/// Respects Flashlight mode (which intentionally disables baked lightmaps).
/// </summary>
public static class BakedLightmapRestorer
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Init()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        ApplyToScene(SceneManager.GetActiveScene());
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ApplyToScene(scene);
    }

    public static void ApplyToScene(Scene scene)
    {
        if (!scene.IsValid()) return;
        string sceneName = scene.name;
        if (sceneName != "Scene" && sceneName != "EndScene") return;

        // Flashlight mode intentionally clears baked lightmaps (see FlashLightManager.Ported.cs).
        if (sceneName == "Scene" && PlayerPrefs.GetInt("FlashLightIsOn", 0) == 1)
            return;

        // If a native Unity 6000.3 LightingData.asset is already linked and loaded for this scene,
        // keep it untouched instead of overriding it from the legacy JSON profile.
        if (LightmapSettings.lightmaps != null && LightmapSettings.lightmaps.Length > 0)
            return;

        var data = Resources.Load<BakedLightmapData>($"Lighting/{sceneName}_BakedLightmaps");
        if (data == null) return;

        int applied = Apply(data, scene);
        if (applied > 0)
            Debug.Log($"[BakedLightmapRestorer] Restored {data.lightmaps.Length} lightmap(s) onto {applied}/{data.renderers.Length} renderer(s) in '{sceneName}'.");
    }

    public static int Apply(BakedLightmapData data, Scene scene)
    {
        if (data == null || !scene.IsValid()) return 0;

        // 1. Apply LightmapSettings
        if (data.lightmaps != null && data.lightmaps.Length > 0)
        {
            var lmArray = new LightmapData[data.lightmaps.Length];
            for (int i = 0; i < data.lightmaps.Length; i++)
            {
                lmArray[i] = new LightmapData
                {
                    lightmapColor = data.lightmaps[i].color,
                    lightmapDir = data.lightmaps[i].dir,
                    shadowMask = data.lightmaps[i].shadowMask
                };
            }
            LightmapSettings.lightmapsMode = data.lightmapsMode;
            LightmapSettings.lightmaps = lmArray;
        }

        // 2. Apply baked linear ambient SH probe
        if (data.ambientProbeSH != null && data.ambientProbeSH.Length == 27)
        {
            SphericalHarmonicsL2 sh = default;
            for (int ch = 0; ch < 3; ch++)
                for (int coeff = 0; coeff < 9; coeff++)
                    sh[ch, coeff] = data.ambientProbeSH[ch * 9 + coeff];
            RenderSettings.ambientProbe = sh;
        }

        // 3. Build hierarchy path -> list of renderers lookup for this scene
        if (data.renderers == null || data.renderers.Length == 0) return 0;

        var lookup = new Dictionary<string, List<Renderer>>(data.renderers.Length);
        var roots = scene.GetRootGameObjects();
        for (int i = 0; i < roots.Length; i++)
        {
            var renderers = roots[i].GetComponentsInChildren<Renderer>(true);
            for (int j = 0; j < renderers.Length; j++)
            {
                var r = renderers[j];
                if (r == null) continue;
                if (!(r is MeshRenderer) && !(r is SkinnedMeshRenderer)) continue;
                string path = GetHierarchyPath(r.transform);
                if (!lookup.TryGetValue(path, out var list))
                {
                    list = new List<Renderer>(1);
                    lookup[path] = list;
                }
                list.Add(r);
            }
        }

        int applied = 0;
        var used = new HashSet<Renderer>();
        for (int i = 0; i < data.renderers.Length; i++)
        {
            var entry = data.renderers[i];
            if (string.IsNullOrEmpty(entry.hierarchyPath)) continue;
            if (!lookup.TryGetValue(entry.hierarchyPath, out var list) || list.Count == 0) continue;

            Renderer target = null;
            if (list.Count == 1)
            {
                target = list[0];
            }
            else
            {
                // Disambiguate duplicate sibling names (e.g., KitchenDoor, CabinetHouseDoor) by closest localPosition.
                float bestDistSqr = float.MaxValue;
                for (int k = 0; k < list.Count; k++)
                {
                    var cand = list[k];
                    if (cand == null || used.Contains(cand)) continue;
                    float d = (cand.transform.localPosition - entry.localPos).sqrMagnitude;
                    if (d < bestDistSqr)
                    {
                        bestDistSqr = d;
                        target = cand;
                    }
                }
                if (target == null)
                    target = list[Mathf.Clamp(entry.occurrenceIndex, 0, list.Count - 1)];
            }
            if (target == null) continue;
            used.Add(target);
            target.lightmapIndex = entry.lightmapIndex;
            target.lightmapScaleOffset = entry.lightmapST;
            applied++;
        }

        return applied;
    }

    public static string GetHierarchyPath(Transform t)
    {
        if (t == null) return string.Empty;
        var stack = new Stack<string>(8);
        Transform cur = t;
        while (cur != null)
        {
            stack.Push(cur.name);
            cur = cur.parent;
        }
        return string.Join("/", stack);
    }
}
