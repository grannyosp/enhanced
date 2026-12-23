#if UNITY_EDITOR
using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.AI;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

/// <summary>
/// Regenerates Unity 6000.3.29f1-compatible LightingData.asset and NavMeshData assets
/// to replace the 6000.6.0f1 assets that fail to load in Unity 6.3 LTS.
/// </summary>
public static class RebuildUnity63Assets
{
    private static readonly string[] AllScenes =
    {
        "Assets/Scenes/Menu.unity",
        "Assets/Scenes/Scene.unity",
        "Assets/Scenes/EndScene.unity"
    };

    // Hierarchy paths excluded from the Humanoid NavMesh so doorways stay open
    // and dynamic/interactive objects do not carve holes or block navigation.
    private static readonly string[] IgnoreHierarchyPaths =
    {
        "EntireHouse/Grandpa's House/OpenableInteractables/Doors",
        "EntireHouse/Grandpa's House/ImportantInteractables",
        "EntireHouse/Grandpa's House/HouseDesign/CellarPlace/IronMaiden/IronMaidenDoors",
        "EntireHouse/Grandpa's House/HouseDesign/Sewer/SewerGridClosed",
        "EntireHouse/Grandpa's House/HouseDesign/Sewer/ResetFloorBY",
        "EntireHouse/Grandpa's House/HouseDesign/Sewer/CollisionEndEscape",
        "EntireHouse/Grandpa's House/HouseDesign/Backyard/Backyard/ColliderPreventFallItem",
        "EntireHouse/Grandpa's House/HouseDesign/Backyard/Backyard/ColliderPreventFallWall",
        "EntireHouse/Grandpa's House/HouseDesign/Granny_OmGi-Stuff/Rails/Cart",
        "EntireHouse/Grandpa's House/HouseDesign/Granny_OmGi-Stuff/FrameEscape/BlackWallPassage",
        "EntireHouse/Grandpa's House/HouseDesign/Granny_OmGi-Stuff/BatHatch",
        "Entities",
        "Player",
        "Objects",
        "MovingObjects",
        "Difficulty Objects",
        "Details"
    };

    // Individual object names anywhere under HouseDesign that should be ignored from NavMesh baking.
    private static readonly HashSet<string> IgnoreNames = new HashSet<string>
    {
        "DirtRemovable",
        "CoverEyesightEnemy (1)",
        "CoverEyesightEnemy (2)",
        "CoverEyesightEnemy (3)",
        "CoverEyesightEnemy (4)",
        "CollisionAvoidDetection",
        "BlackCoverSky",
        "NavMesh"
    };

    [MenuItem("Tools/G2E Restoration/Rebake NavMesh in Scene (Unity 6.3)")]
    public static void RebakeSceneNavMesh()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        var scene = EditorSceneManager.OpenScene("Assets/Scenes/Scene.unity", OpenSceneMode.Single);
        if (!scene.IsValid())
        {
            Debug.LogError("[RebuildUnity63Assets] Failed to open Assets/Scenes/Scene.unity");
            return;
        }

        // Remove stale legacy NavMesh so it does not overlap the PhysicsColliders-based NavMeshSurface.
#pragma warning disable 618
        UnityEditor.AI.NavMeshBuilder.ClearAllNavMeshes();
#pragma warning restore 618

        // Ensure Humanoid build settings fit doorways and stairs while respecting walls.
        EnsureHumanoidAgentSettings();

        // Mark doors, entities, items, moving objects, and non-navigation helpers as ignored from build.
        int modifiersApplied = ApplyIgnoreModifiers();

        // Find or create the main Humanoid NavMeshSurface.
        NavMeshSurface mainSurface = FindOrCreateMainNavMeshSurface();
        mainSurface.agentTypeID = 0; // Humanoid
        mainSurface.collectObjects = CollectObjects.All;
        mainSurface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
        mainSurface.defaultArea = 0; // Walkable
        mainSurface.ignoreNavMeshAgent = true;
        mainSurface.ignoreNavMeshObstacle = true;
        mainSurface.overrideVoxelSize = true;
        mainSurface.voxelSize = 0.12f; // Fine voxelization so thin walls are respected and doorways stay open.
        mainSurface.overrideTileSize = false;
        mainSurface.minRegionArea = 1.5f; // Keep basement, bunker, sewer ledges, and boat area.
        mainSurface.buildHeightMesh = false;

        // Bake only structural/navigation layers (excludes Door, Item, Player, Enemies, Water, UI, Moving props, NosArea).
        int mask = 0;
        AddLayer(ref mask, "Default");
        AddLayer(ref mask, "Ground");
        AddLayer(ref mask, "Non-Ground");
        AddLayer(ref mask, "EnemyPass");
        AddLayer(ref mask, "StairColliders");
        mainSurface.layerMask = mask;

        EditorUtility.SetDirty(mainSurface);

        // Rebuild all NavMeshSurface components (MainNavMeshSurface + Nosferatu NavigationCaves).
        var surfaces = Object.FindObjectsByType<NavMeshSurface>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        int rebuilt = 0;
        foreach (var surface in surfaces)
        {
            if (surface == null) continue;
            surface.RemoveData();
            surface.BuildNavMesh();
            EditorUtility.SetDirty(surface);
            rebuilt++;
            Debug.Log($"[RebuildUnity63Assets] Rebuilt NavMeshSurface '{surface.name}' (agentTypeID={surface.agentTypeID}, geometry={surface.useGeometry}, voxel={surface.voxelSize}, minRegion={surface.minRegionArea}).");
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log($"[RebuildUnity63Assets] Cleared legacy NavMesh, applied {modifiersApplied} ignore modifier(s), and rebuilt {rebuilt} NavMeshSurface(s) for Unity 6.3.");
    }

    private static void AddLayer(ref int mask, string layerName)
    {
        int layer = LayerMask.NameToLayer(layerName);
        if (layer >= 0) mask |= (1 << layer);
    }

    private static void EnsureHumanoidAgentSettings()
    {
        var settings = NavMesh.GetSettingsByID(0);
        if (settings.agentTypeID == -1) return;

        bool changed = false;
        if (!Mathf.Approximately(settings.agentRadius, 0.35f)) { settings.agentRadius = 0.35f; changed = true; }
        if (!Mathf.Approximately(settings.agentHeight, 1.75f)) { settings.agentHeight = 1.75f; changed = true; }
        if (!Mathf.Approximately(settings.agentSlope, 45f)) { settings.agentSlope = 45f; changed = true; }
        if (!Mathf.Approximately(settings.agentClimb, 0.43f)) { settings.agentClimb = 0.43f; changed = true; }
        if (settings.minRegionArea > 2f) { settings.minRegionArea = 2f; changed = true; }

        if (!changed) return;

        var assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/NavMeshAreas.asset");
        if (assets == null || assets.Length == 0) return;

        var so = new SerializedObject(assets[0]);
        var arr = so.FindProperty("m_Settings");
        if (arr == null || arr.arraySize == 0) return;

        var s0 = arr.GetArrayElementAtIndex(0);
        s0.FindPropertyRelative("agentRadius").floatValue = 0.35f;
        s0.FindPropertyRelative("agentHeight").floatValue = 1.75f;
        s0.FindPropertyRelative("agentSlope").floatValue = 45f;
        s0.FindPropertyRelative("agentClimb").floatValue = 0.43f;
        s0.FindPropertyRelative("minRegionArea").floatValue = 2f;
        so.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(assets[0]);
    }

    private static NavMeshSurface FindOrCreateMainNavMeshSurface()
    {
        var surfaces = Object.FindObjectsByType<NavMeshSurface>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (var s in surfaces)
        {
            if (s != null && s.agentTypeID == 0)
                return s;
        }

        GameObject navParts = GameObject.Find("EntireHouse/NavigationParts");
        GameObject host = new GameObject("MainNavMeshSurface");
        if (navParts != null)
            host.transform.SetParent(navParts.transform, false);
        Undo.RegisterCreatedObjectUndo(host, "Create MainNavMeshSurface");
        return host.AddComponent<NavMeshSurface>();
    }

    private static int ApplyIgnoreModifiers()
    {
        int count = 0;
        var allTransforms = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        var pathSet = new HashSet<string>(IgnoreHierarchyPaths);

        foreach (var tr in allTransforms)
        {
            if (tr == null) continue;
            string path = GetHierarchyPath(tr);
            bool shouldIgnore = pathSet.Contains(path)
                || (IgnoreNames.Contains(tr.name) && (path.StartsWith("EntireHouse/Grandpa's House/HouseDesign") || path.StartsWith("EntireHouse/NavigationParts")));

            if (!shouldIgnore) continue;

            var mod = tr.GetComponent<NavMeshModifier>();
            if (mod == null)
            {
                mod = Undo.AddComponent<NavMeshModifier>(tr.gameObject);
                count++;
            }
            mod.ignoreFromBuild = true;
            mod.applyToChildren = true;
            mod.overrideArea = false;
            EditorUtility.SetDirty(mod);
        }

        return count;
    }

    private static string GetHierarchyPath(Transform t)
    {
        var parts = new List<string>();
        while (t != null)
        {
            parts.Add(t.name);
            t = t.parent;
        }
        parts.Reverse();
        return string.Join("/", parts);
    }

    [MenuItem("Tools/G2E Restoration/Rebake LightingData for Menu & Scene (Unity 6.3)")]
    public static void RebakeLightingData()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        string prevScene = SceneManager.GetActiveScene().path;
        foreach (string scenePath in AllScenes)
        {
            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            if (!scene.IsValid()) continue;

            Lightmapping.ClearLightingDataAsset();
            Lightmapping.Clear();
            Debug.Log($"[RebuildUnity63Assets] Baking lighting for {scenePath}...");
            if (Lightmapping.Bake())
            {
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                Debug.Log($"[RebuildUnity63Assets] Baked fresh Unity 6.3 LightingData.asset for {scenePath}.");
            }
            else
            {
                Debug.LogWarning($"[RebuildUnity63Assets] Lightmapping.Bake() did not complete for {scenePath}.");
            }
        }

        AssetDatabase.SaveAssets();
        if (!string.IsNullOrEmpty(prevScene))
            EditorSceneManager.OpenScene(prevScene, OpenSceneMode.Single);
    }
}
#endif
