using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.PackageManager;
using UnityEditor.Rendering;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public static class URPUpgradeTool
{
	private const string UrpSettingsDir = "Assets/Settings/URP";
	private const string UrpPackagePath = "Packages/com.unity.render-pipelines.universal";

	[MenuItem("Tools/G2E URP/Run Full URP Migration")]
	public static void RunFullMigration()
	{
		Debug.Log("[URPUpgradeTool] Starting full URP migration...");

		EnsureFolder(UrpSettingsDir);
		UniversalRendererData rendererData = CreateOrLoadRendererData();
		CreateAndAssignPipelineAssets(rendererData);

		UpgradeAllMaterials();

		Dictionary<string, VolumeProfile> profileMap = CreateVolumeProfiles();
		MigratePrefabs(profileMap);
		MigrateScenes(profileMap);

		AssetDatabase.SaveAssets();
		AssetDatabase.Refresh();

		AuditProject();
		RemovePostProcessingPackage();

		Debug.Log("[URPUpgradeTool] Full URP migration completed.");
		if (Application.isBatchMode) EditorApplication.Exit(0);
	}

	[MenuItem("Tools/G2E URP/Audit Project")]
	public static void AuditProjectMenu()
	{
		AuditProject();
	}

	private static void EnsureFolder(string folderPath)
	{
		string[] parts = folderPath.Split('/');
		string current = parts[0];
		for (int i = 1; i < parts.Length; i++)
		{
			string next = current + "/" + parts[i];
			if (!AssetDatabase.IsValidFolder(next))
			{
				AssetDatabase.CreateFolder(current, parts[i]);
			}
			current = next;
		}
	}

	private static UniversalRendererData CreateOrLoadRendererData()
	{
		string rendererPath = $"{UrpSettingsDir}/URP_Renderer.asset";
		var rendererData = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(rendererPath);
		if (rendererData == null)
		{
			rendererData = ScriptableObject.CreateInstance<UniversalRendererData>();
			AssetDatabase.CreateAsset(rendererData, rendererPath);
		}

		rendererData.renderingMode = RenderingMode.ForwardPlus;
		rendererData.shadowTransparentReceive = true;
		if (rendererData.postProcessData == null)
			rendererData.postProcessData = AssetDatabase.LoadAssetAtPath<PostProcessData>($"{UrpPackagePath}/Runtime/Data/PostProcessData.asset");
		ResourceReloader.ReloadAllNullIn(rendererData, UrpPackagePath);

		EnsureSSAOFeature(rendererData);

		EditorUtility.SetDirty(rendererData);
		AssetDatabase.SaveAssets();
		return rendererData;
	}

	private static void EnsureSSAOFeature(UniversalRendererData rendererData)
	{
		foreach (ScriptableRendererFeature f in rendererData.rendererFeatures)
		{
			if (f is ScreenSpaceAmbientOcclusion existing)
			{
				ResourceReloader.ReloadAllNullIn(existing, UrpPackagePath);
				return;
			}
		}

		var ssao = ScriptableObject.CreateInstance<ScreenSpaceAmbientOcclusion>();
		ssao.name = nameof(ScreenSpaceAmbientOcclusion);
		ssao.SetActive(false); // Controlled at runtime by EFFECT_AMB PlayerPref
		AssetDatabase.AddObjectToAsset(ssao, rendererData);
		ResourceReloader.ReloadAllNullIn(ssao, UrpPackagePath);

		if (AssetDatabase.TryGetGUIDAndLocalFileIdentifier(ssao, out _, out long localId))
		{
			var so = new SerializedObject(rendererData);
			SerializedProperty featuresProp = so.FindProperty("m_RendererFeatures");
			SerializedProperty mapProp = so.FindProperty("m_RendererFeatureMap");
			if (featuresProp != null && mapProp != null)
			{
				int idx = featuresProp.arraySize;
				featuresProp.arraySize++;
				featuresProp.GetArrayElementAtIndex(idx).objectReferenceValue = ssao;
				mapProp.arraySize++;
				mapProp.GetArrayElementAtIndex(idx).longValue = localId;
				so.ApplyModifiedPropertiesWithoutUndo();
			}
		}
	}

	private static void CreateAndAssignPipelineAssets(UniversalRendererData rendererData)
	{
		// Match the 4 quality levels in ProjectSettings/QualitySettings.asset: Very Low, Low, Medium, High
		var configs = new[]
		{
			new { Name = "URP_VeryLow", MainShadows = false, MainRes = 512,  AddShadows = false, AddRes = 512,  Cascades = 1, Dist = 40f, Msaa = 1, Soft = false },
			new { Name = "URP_Low",     MainShadows = true,  MainRes = 1024, AddShadows = true,  AddRes = 512,  Cascades = 1, Dist = 20f, Msaa = 1, Soft = false },
			new { Name = "URP_Medium",  MainShadows = true,  MainRes = 1024, AddShadows = true,  AddRes = 1024, Cascades = 1, Dist = 30f, Msaa = 1, Soft = true  },
			new { Name = "URP_High",    MainShadows = true,  MainRes = 2048, AddShadows = true,  AddRes = 2048, Cascades = 2, Dist = 40f, Msaa = 2, Soft = true  },
		};

		var assets = new UniversalRenderPipelineAsset[configs.Length];
		for (int i = 0; i < configs.Length; i++)
		{
			var cfg = configs[i];
			string assetPath = $"{UrpSettingsDir}/{cfg.Name}.asset";
			var asset = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(assetPath);
			if (asset == null)
			{
				asset = UniversalRenderPipelineAsset.Create(rendererData);
				AssetDatabase.CreateAsset(asset, assetPath);
			}

			var so = new SerializedObject(asset);
			SerializedProperty listProp = so.FindProperty("m_RendererDataList");
			if (listProp != null)
			{
				listProp.arraySize = 1;
				listProp.GetArrayElementAtIndex(0).objectReferenceValue = rendererData;
			}
			SetInt(so, "m_DefaultRendererIndex", 0);
			SetBool(so, "m_RequireDepthTexture", true);
			SetBool(so, "m_RequireOpaqueTexture", true);
			SetInt(so, "m_OpaqueDownsampling", 0);
			SetBool(so, "m_SupportsHDR", true);
			SetInt(so, "m_MSAA", cfg.Msaa);
			SetInt(so, "m_MainLightRenderingMode", 1); // PerPixel
			SetBool(so, "m_MainLightShadowsSupported", cfg.MainShadows);
			SetInt(so, "m_MainLightShadowmapResolution", cfg.MainRes);
			SetInt(so, "m_AdditionalLightsRenderingMode", 1); // PerPixel
			SetInt(so, "m_AdditionalLightsPerObjectLimit", 8);
			SetBool(so, "m_AdditionalLightShadowsSupported", cfg.AddShadows);
			SetInt(so, "m_AdditionalLightsShadowmapResolution", cfg.AddRes);
			SetBool(so, "m_ReflectionProbeBlending", true);
			SetBool(so, "m_ReflectionProbeBoxProjection", true);
			SetFloat(so, "m_ShadowDistance", cfg.Dist);
			SetInt(so, "m_ShadowCascadeCount", cfg.Cascades);
			SetBool(so, "m_SoftShadowsSupported", cfg.Soft);
			SetInt(so, "m_ColorGradingMode", 1); // HighDynamicRange
			SetInt(so, "m_ColorGradingLutSize", 32);
			SetBool(so, "m_UseSRPBatcher", true);
			so.ApplyModifiedPropertiesWithoutUndo();

			ResourceReloader.ReloadAllNullIn(asset, UrpPackagePath);
			EditorUtility.SetDirty(asset);
			assets[i] = asset;
		}

		GraphicsSettings.defaultRenderPipeline = assets[assets.Length - 1];

		int savedQuality = QualitySettings.GetQualityLevel();
		int count = QualitySettings.names.Length;
		for (int i = 0; i < count; i++)
		{
			QualitySettings.SetQualityLevel(i, false);
			QualitySettings.renderPipeline = assets[Mathf.Clamp(i, 0, assets.Length - 1)];
		}
		QualitySettings.SetQualityLevel(Mathf.Clamp(savedQuality, 0, count - 1), false);
		AssetDatabase.SaveAssets();
	}

	private static void UpgradeAllMaterials()
	{
		List<MaterialUpgrader> upgraders = MaterialUpgrader.FetchAllUpgradersForPipeline(typeof(UniversalRenderPipelineAsset));
		string[] guids = AssetDatabase.FindAssets("t:Material", new[] { "Assets" });
		int upgradedByUnity = 0;
		int upgradedCustom = 0;

		foreach (string guid in guids)
		{
			string path = AssetDatabase.GUIDToAssetPath(guid);
			Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
			if (mat == null || mat.shader == null) continue;

			string shaderName = mat.shader.name;
			string msg = string.Empty;
			MaterialUpgrader.Upgrade(mat, upgraders, MaterialUpgrader.UpgradeFlags.None, ref msg);
			if (mat.shader != null && mat.shader.name != shaderName)
			{
				EditorUtility.SetDirty(mat);
				upgradedByUnity++;
				continue;
			}

			if (TryUpgradeRemainingMaterial(mat, shaderName))
			{
				EditorUtility.SetDirty(mat);
				upgradedCustom++;
			}
		}

		AssetDatabase.SaveAssets();
		Debug.Log($"[URPUpgradeTool] Materials upgraded: {upgradedByUnity} via URP MaterialUpgrader, {upgradedCustom} via fallback rules.");
	}

	private static bool TryUpgradeRemainingMaterial(Material mat, string shaderName)
	{
		if (shaderName.StartsWith("Universal Render Pipeline/", StringComparison.Ordinal))
			return false;

		if (shaderName.Contains("Particles/Additive"))
			return ConvertToUrpParticlesUnlit(mat, additive: true);

		if (shaderName.Contains("Particles/Alpha Blended"))
			return ConvertToUrpParticlesUnlit(mat, additive: false);

		if (shaderName.Contains("Particles/Multiply"))
			return ConvertToUrpParticlesUnlit(mat, additive: false, multiply: true);

		if (shaderName == "Mobile/Diffuse")
		{
			Shader simpleLit = URPRenderHelpers.FindSimpleLitShader();
			if (simpleLit == null) return false;
			Texture tex = mat.HasProperty("_MainTex") ? mat.GetTexture("_MainTex") : null;
			Vector2 scale = mat.HasProperty("_MainTex") ? mat.GetTextureScale("_MainTex") : Vector2.one;
			Vector2 offset = mat.HasProperty("_MainTex") ? mat.GetTextureOffset("_MainTex") : Vector2.zero;
			mat.shader = simpleLit;
			mat.SetTexture("_BaseMap", tex);
			mat.SetTextureScale("_BaseMap", scale);
			mat.SetTextureOffset("_BaseMap", offset);
			mat.SetColor("_BaseColor", Color.white);
			mat.SetFloat("_Surface", 0f);
			mat.SetFloat("_Smoothness", 0f);
			return true;
		}

		if (shaderName == "Unlit/Texture" || shaderName == "Unlit/Color")
		{
			Shader unlit = Shader.Find("Universal Render Pipeline/Unlit");
			if (unlit == null) return false;
			Texture tex = mat.HasProperty("_MainTex") ? mat.GetTexture("_MainTex") : null;
			Vector2 scale = mat.HasProperty("_MainTex") ? mat.GetTextureScale("_MainTex") : Vector2.one;
			Vector2 offset = mat.HasProperty("_MainTex") ? mat.GetTextureOffset("_MainTex") : Vector2.zero;
			Color col = mat.HasProperty("_Color") ? mat.GetColor("_Color") : Color.white;
			mat.shader = unlit;
			mat.SetTexture("_BaseMap", tex);
			mat.SetTextureScale("_BaseMap", scale);
			mat.SetTextureOffset("_BaseMap", offset);
			mat.SetColor("_BaseColor", col);
			mat.SetFloat("_Surface", 0f);
			return true;
		}

		if (shaderName == "Unlit/Transparent" || shaderName == "Unlit/Transparent Cutout")
		{
			Shader unlit = Shader.Find("Universal Render Pipeline/Unlit");
			if (unlit == null) return false;
			bool cutout = shaderName.Contains("Cutout");
			Texture tex = mat.HasProperty("_MainTex") ? mat.GetTexture("_MainTex") : null;
			Color col = mat.HasProperty("_Color") ? mat.GetColor("_Color") : Color.white;
			float cutoff = mat.HasProperty("_Cutoff") ? mat.GetFloat("_Cutoff") : 0.5f;
			mat.shader = unlit;
			mat.SetTexture("_BaseMap", tex);
			mat.SetColor("_BaseColor", col);
			if (cutout)
			{
				URPRenderHelpers.SetMaterialCutout(mat, cutoff);
			}
			else
			{
				mat.SetFloat("_Surface", 1f);
				mat.SetFloat("_Blend", 0f);
				mat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
				mat.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
				mat.SetFloat("_ZWrite", 0f);
				mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
				mat.SetOverrideTag("RenderType", "Transparent");
				mat.renderQueue = (int)RenderQueue.Transparent;
			}
			return true;
		}

		if (shaderName == "TextMeshPro/Distance Field (Surface)")
		{
			Shader s = Shader.Find("TextMeshPro/Distance Field");
			if (s != null) { mat.shader = s; return true; }
		}
		else if (shaderName == "TextMeshPro/Mobile/Distance Field (Surface)")
		{
			Shader s = Shader.Find("TextMeshPro/Mobile/Distance Field");
			if (s != null) { mat.shader = s; return true; }
		}

		return false;
	}

	private static bool ConvertToUrpParticlesUnlit(Material mat, bool additive, bool multiply = false)
	{
		Shader particleUnlit = Shader.Find("Universal Render Pipeline/Particles/Unlit");
		if (particleUnlit == null) return false;

		Texture tex = mat.HasProperty("_MainTex") ? mat.GetTexture("_MainTex") : null;
		Vector2 scale = mat.HasProperty("_MainTex") ? mat.GetTextureScale("_MainTex") : Vector2.one;
		Vector2 offset = mat.HasProperty("_MainTex") ? mat.GetTextureOffset("_MainTex") : Vector2.zero;
		Color tint = mat.HasProperty("_TintColor") ? mat.GetColor("_TintColor")
			: (mat.HasProperty("_Color") ? mat.GetColor("_Color") : Color.white);
		float invFade = mat.HasProperty("_InvFade") ? mat.GetFloat("_InvFade") : 1f;

		mat.shader = particleUnlit;
		mat.SetTexture("_BaseMap", tex);
		mat.SetTextureScale("_BaseMap", scale);
		mat.SetTextureOffset("_BaseMap", offset);
		mat.SetColor("_BaseColor", tint);
		mat.SetFloat("_Surface", 1f);
		mat.SetFloat("_ColorMode", 0f); // Multiply
		mat.SetFloat("_ZWrite", 0f);
		mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
		mat.SetOverrideTag("RenderType", "Transparent");
		mat.renderQueue = (int)RenderQueue.Transparent;

		if (additive)
		{
			mat.SetFloat("_Blend", 2f); // Additive
			mat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
			mat.SetFloat("_DstBlend", (float)BlendMode.One);
		}
		else if (multiply)
		{
			mat.SetFloat("_Blend", 3f); // Multiply
			mat.SetFloat("_SrcBlend", (float)BlendMode.DstColor);
			mat.SetFloat("_DstBlend", (float)BlendMode.Zero);
		}
		else
		{
			mat.SetFloat("_Blend", 0f); // Alpha
			mat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
			mat.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
		}

		if (invFade > 0.01f && mat.HasProperty("_SoftParticlesEnabled"))
		{
			mat.SetFloat("_SoftParticlesEnabled", 1f);
			mat.SetFloat("_SoftParticlesNearFadeDistance", 0f);
			mat.SetFloat("_SoftParticlesFarFadeDistance", 1f / invFade);
			mat.EnableKeyword("_SOFTPARTICLES_ON");
		}
		return true;
	}

	private static Dictionary<string, VolumeProfile> CreateVolumeProfiles()
	{
		var map = new Dictionary<string, VolumeProfile>(StringComparer.OrdinalIgnoreCase);

		string mainOld = "Assets/MonoBehaviour/MainProfile.asset";
		string camDepthOld = "Assets/MonoBehaviour/CamDepth Profile.asset";
		string gambleOld = "Assets/MonoBehaviour/GambleCamera Profile.asset";

		VolumeProfile mainUrp = CreateOrUpdateProfile("Assets/MonoBehaviour/MainProfile_URP.asset", profile =>
		{
			var tm = GetOrAdd<Tonemapping>(profile);
			tm.active = true;
			tm.mode.Override(TonemappingMode.ACES);

			var ca = GetOrAdd<ColorAdjustments>(profile);
			ca.active = true;
			ca.postExposure.Override(1.5f);
			ca.contrast.Override(-15f);
			ca.saturation.Override(15f);
			ca.colorFilter.Override(Color.white);
			ca.hueShift.Override(0f);

			var chr = GetOrAdd<ChromaticAberration>(profile);
			chr.active = true;
			chr.intensity.Override(0f);

			var mb = GetOrAdd<MotionBlur>(profile);
			mb.active = false;
			mb.mode.Override(MotionBlurMode.CameraOnly);
			mb.quality.Override(MotionBlurQuality.Low);
			mb.intensity.Override(0.5f);
			mb.clamp.Override(0.05f);

			var vig = GetOrAdd<Vignette>(profile);
			vig.active = false;
			vig.color.Override(Color.black);
			vig.center.Override(new Vector2(0.5f, 0.5f));
			vig.intensity.Override(0f);
			vig.smoothness.Override(0.426f);
			vig.rounded.Override(false);

			var dof = GetOrAdd<DepthOfField>(profile);
			dof.active = false;
			dof.mode.Override(DepthOfFieldMode.Bokeh);
			dof.focusDistance.Override(13.81f);
			dof.aperture.Override(15.5f);
			dof.focalLength.Override(281f);

			var bloom = GetOrAdd<Bloom>(profile);
			bloom.active = false;
			bloom.threshold.Override(1f);
			bloom.intensity.Override(0f);
			bloom.scatter.Override(0.35f);
			bloom.clamp.Override(65472f);
		});

		VolumeProfile camDepthUrp = CreateOrUpdateProfile("Assets/MonoBehaviour/CamDepth Profile_URP.asset", profile =>
		{
			var tm = GetOrAdd<Tonemapping>(profile);
			tm.active = true;
			tm.mode.Override(TonemappingMode.ACES);

			var ca = GetOrAdd<ColorAdjustments>(profile);
			ca.active = true;
			ca.postExposure.Override(1.5f);
			ca.contrast.Override(-15f);
			ca.saturation.Override(15f);
			ca.colorFilter.Override(Color.white);
			ca.hueShift.Override(0f);

			var dof = GetOrAdd<DepthOfField>(profile);
			dof.active = true;
			dof.mode.Override(DepthOfFieldMode.Bokeh);
			dof.focusDistance.Override(0.1f);
			dof.aperture.Override(10.6f);
			dof.focalLength.Override(111f);
		});

		VolumeProfile gambleUrp = CreateOrUpdateProfile("Assets/MonoBehaviour/GambleCamera Profile_URP.asset", profile =>
		{
			var tm = GetOrAdd<Tonemapping>(profile);
			tm.active = true;
			tm.mode.Override(TonemappingMode.ACES);

			var ca = GetOrAdd<ColorAdjustments>(profile);
			ca.active = true;
			ca.postExposure.Override(1.5f);
			ca.contrast.Override(-15f);
			ca.saturation.Override(15f);
			ca.colorFilter.Override(Color.white);
			ca.hueShift.Override(0f);

			var dof = GetOrAdd<DepthOfField>(profile);
			dof.active = true;
			dof.mode.Override(DepthOfFieldMode.Bokeh);
			dof.focusDistance.Override(1.8f);
			dof.aperture.Override(8.8f);
			dof.focalLength.Override(101f);

			var bloom = GetOrAdd<Bloom>(profile);
			bloom.active = true;
			bloom.threshold.Override(1f);
			bloom.intensity.Override(11.22f);
			bloom.scatter.Override(0.5f); // PPv2 diffusion 10 * 0.05 = 0.5
			bloom.clamp.Override(65473.47f);
			bloom.highQualityFiltering.Override(true);
		});

		string mainGuid = AssetDatabase.AssetPathToGUID(mainOld);
		string camDepthGuid = AssetDatabase.AssetPathToGUID(camDepthOld);
		string gambleGuid = AssetDatabase.AssetPathToGUID(gambleOld);
		if (!string.IsNullOrEmpty(mainGuid)) map[mainGuid] = mainUrp;
		if (!string.IsNullOrEmpty(camDepthGuid)) map[camDepthGuid] = camDepthUrp;
		if (!string.IsNullOrEmpty(gambleGuid)) map[gambleGuid] = gambleUrp;
		map["default"] = mainUrp;

		return map;
	}

	private static VolumeProfile CreateOrUpdateProfile(string path, Action<VolumeProfile> configure)
	{
		var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
		if (profile == null)
		{
			profile = ScriptableObject.CreateInstance<VolumeProfile>();
			AssetDatabase.CreateAsset(profile, path);
		}
		configure(profile);
		EditorUtility.SetDirty(profile);
		return profile;
	}

	private static T GetOrAdd<T>(VolumeProfile profile) where T : VolumeComponent
	{
		if (profile.TryGet(out T existing)) return existing;
		return profile.Add<T>(true);
	}

	private static void MigratePrefabs(Dictionary<string, VolumeProfile> profileMap)
	{
		foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets" }))
		{
			string path = AssetDatabase.GUIDToAssetPath(guid);
			if (string.IsNullOrEmpty(path) || !File.Exists(path)) continue;
			GameObject root = PrefabUtility.LoadPrefabContents(path);
			bool changed = MigrateHierarchy(root, profileMap);
			if (changed)
			{
				PrefabUtility.SaveAsPrefabAsset(root, path);
				Debug.Log($"[URPUpgradeTool] Migrated prefab: {path}");
			}
			PrefabUtility.UnloadPrefabContents(root);
		}
	}

	private static void MigrateScenes(Dictionary<string, VolumeProfile> profileMap)
	{
		foreach (string guid in AssetDatabase.FindAssets("t:Scene", new[] { "Assets" }))
		{
			string path = AssetDatabase.GUIDToAssetPath(guid);
			if (string.IsNullOrEmpty(path) || !File.Exists(path)) continue;
			Scene scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
			bool changed = false;
			foreach (GameObject root in scene.GetRootGameObjects())
			{
				if (MigrateHierarchy(root, profileMap)) changed = true;
			}
			if (changed)
			{
				EditorSceneManager.MarkSceneDirty(scene);
				EditorSceneManager.SaveScene(scene);
				Debug.Log($"[URPUpgradeTool] Migrated scene: {path}");
			}
		}
	}

	private static bool MigrateHierarchy(GameObject root, Dictionary<string, VolumeProfile> profileMap)
	{
		bool changed = false;

		Type ppLayerType = Type.GetType("UnityEngine.Rendering.PostProcessing.PostProcessLayer, Unity.Postprocessing.Runtime");
		Type ppVolumeType = Type.GetType("UnityEngine.Rendering.PostProcessing.PostProcessVolume, Unity.Postprocessing.Runtime");

		// 1. Ensure UniversalAdditionalCameraData on all Cameras and convert PostProcessLayer
		foreach (Camera cam in root.GetComponentsInChildren<Camera>(true))
		{
			var camData = cam.GetComponent<UniversalAdditionalCameraData>();
			if (camData == null)
			{
				camData = cam.gameObject.AddComponent<UniversalAdditionalCameraData>();
				changed = true;
			}

			if (ppLayerType != null)
			{
				Component oldLayer = cam.GetComponent(ppLayerType);
				if (oldLayer != null)
				{
					var so = new SerializedObject(oldLayer);
					camData.renderPostProcessing = true;
					SerializedProperty vlProp = so.FindProperty("volumeLayer");
					if (vlProp != null) camData.volumeLayerMask = vlProp.intValue;
					SerializedProperty vtProp = so.FindProperty("volumeTrigger");
					if (vtProp != null) camData.volumeTrigger = vtProp.objectReferenceValue as Transform;
					SerializedProperty nanProp = so.FindProperty("stopNaNPropagation");
					if (nanProp != null) camData.stopNaN = nanProp.boolValue;
					SerializedProperty aaProp = so.FindProperty("antialiasingMode");
					if (aaProp != null)
					{
						camData.antialiasing = aaProp.intValue switch
						{
							1 => AntialiasingMode.FastApproximateAntialiasing,
							2 => AntialiasingMode.SubpixelMorphologicalAntiAliasing,
							_ => AntialiasingMode.None,
						};
					}

					UnityEngine.Object.DestroyImmediate(oldLayer, true);
					EditorUtility.SetDirty(cam.gameObject);
					changed = true;
				}
			}
		}

		// 2. Convert PostProcessVolume -> Volume
		if (ppVolumeType != null)
		{
			foreach (Component oldVol in root.GetComponentsInChildren(ppVolumeType, true))
			{
				if (oldVol == null) continue;
				GameObject go = oldVol.gameObject;
				var so = new SerializedObject(oldVol);
				var newVol = go.GetComponent<Volume>() ?? go.AddComponent<Volume>();

				var mb = oldVol as Behaviour;
				if (mb != null) newVol.enabled = mb.enabled;
				SerializedProperty isGlobalProp = so.FindProperty("isGlobal");
				if (isGlobalProp != null) newVol.isGlobal = isGlobalProp.boolValue;
				SerializedProperty blendProp = so.FindProperty("blendDistance");
				if (blendProp != null) newVol.blendDistance = blendProp.floatValue;
				SerializedProperty weightProp = so.FindProperty("weight");
				if (weightProp != null) newVol.weight = weightProp.floatValue;
				SerializedProperty prioProp = so.FindProperty("priority");
				if (prioProp != null) newVol.priority = prioProp.floatValue;

				SerializedProperty profProp = so.FindProperty("sharedProfile");
				if (profProp != null && profProp.objectReferenceValue != null)
				{
					string oldGuid = AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(profProp.objectReferenceValue));
					if (profileMap.TryGetValue(oldGuid, out VolumeProfile mapped))
						newVol.sharedProfile = mapped;
				}
				if (newVol.sharedProfile == null) newVol.sharedProfile = profileMap["default"];

				UnityEngine.Object.DestroyImmediate(oldVol, true);
				EditorUtility.SetDirty(go);
				changed = true;
			}
		}

		// 3. Wire script VolumeProfile references on MainMenu, ScreenEffects, DoorEnd
		VolumeProfile mainProfile = profileMap["default"];
		VolumeProfile camDepthProfile = AssetDatabase.LoadAssetAtPath<VolumeProfile>("Assets/MonoBehaviour/CamDepth Profile_URP.asset");
		VolumeProfile gambleProfile = AssetDatabase.LoadAssetAtPath<VolumeProfile>("Assets/MonoBehaviour/GambleCamera Profile_URP.asset");

		foreach (MainMenu menu in root.GetComponentsInChildren<MainMenu>(true))
		{
			if (menu.Profile != mainProfile) { menu.Profile = mainProfile; changed = true; }
			if (menu.Profile2 != camDepthProfile) { menu.Profile2 = camDepthProfile; changed = true; }
			if (menu.Profile3 != gambleProfile) { menu.Profile3 = gambleProfile; changed = true; }
			if (changed) EditorUtility.SetDirty(menu);
		}
		foreach (Volume vol in root.GetComponentsInChildren<Volume>(true))
		{
			VolumeProfile target = vol.gameObject.name == "CamDepth" ? camDepthProfile
				: (vol.gameObject.name == "GambleCamera" ? gambleProfile : mainProfile);
			if (target != null && vol.sharedProfile != target)
			{
				vol.sharedProfile = target;
				EditorUtility.SetDirty(vol);
				changed = true;
			}
		}
		foreach (ScreenEffects se in root.GetComponentsInChildren<ScreenEffects>(true))
		{
			if (se.Profile != mainProfile) { se.Profile = mainProfile; EditorUtility.SetDirty(se); changed = true; }
		}
		foreach (DoorEnd de in root.GetComponentsInChildren<DoorEnd>(true))
		{
			if (de.P != mainProfile) { de.P = mainProfile; EditorUtility.SetDirty(de); changed = true; }
		}

		return changed;
	}

	private static void RemovePostProcessingPackage()
	{
		string manifestPath = Path.GetFullPath("Packages/manifest.json");
		if (!File.Exists(manifestPath)) return;

		string text = File.ReadAllText(manifestPath);
		string updated = Regex.Replace(text, "\\s*\"com\\.unity\\.postprocessing\"\\s*:\\s*\"[^\"]+\"\\s*,?", "");
		if (updated != text)
		{
			File.WriteAllText(manifestPath, updated);
			Debug.Log("[URPUpgradeTool] Removed com.unity.postprocessing from Packages/manifest.json.");
			Client.Resolve();
		}
	}

	private static void AuditProject()
	{
		int errorShaders = 0;
		int builtinMaterials = 0;
		foreach (string guid in AssetDatabase.FindAssets("t:Material", new[] { "Assets" }))
		{
			string path = AssetDatabase.GUIDToAssetPath(guid);
			Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
			if (mat == null || mat.shader == null || mat.shader.name == "Hidden/InternalErrorShader")
			{
				Debug.LogWarning($"[URPUpgradeTool][Audit] Material has missing/error shader: {path}");
				errorShaders++;
				continue;
			}
			string s = mat.shader.name;
			if (s == "Standard" || s.StartsWith("Legacy Shaders/") || s.StartsWith("Particles/") || s.StartsWith("Mobile/"))
			{
				Debug.LogWarning($"[URPUpgradeTool][Audit] Material still uses Built-in shader '{s}': {path}");
				builtinMaterials++;
			}
		}

		Debug.Log($"[URPUpgradeTool][Audit] Material check complete: errorShaders={errorShaders}, remainingBuiltin={builtinMaterials}");

		string[] checkScenes =
		{
			"Assets/Scenes/Menu.unity",
			"Assets/Scenes/Scene.unity",
			"Assets/Scenes/EndScene.unity",
		};
		foreach (string scenePath in checkScenes)
		{
			if (!File.Exists(scenePath)) continue;
			Scene scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
			int missingScripts = 0;
			int camsWithoutData = 0;
			int volumesWithoutProfile = 0;
			foreach (GameObject root in scene.GetRootGameObjects())
			{
				foreach (Component c in root.GetComponentsInChildren<Component>(true))
				{
					if (c == null) missingScripts++;
				}
				foreach (Camera cam in root.GetComponentsInChildren<Camera>(true))
				{
					if (cam.GetComponent<UniversalAdditionalCameraData>() == null) camsWithoutData++;
				}
				foreach (Volume v in root.GetComponentsInChildren<Volume>(true))
				{
					if (v.sharedProfile == null) volumesWithoutProfile++;
				}
			}
			Debug.Log($"[URPUpgradeTool][Audit] Scene '{scenePath}': missingScripts={missingScripts}, camsWithoutData={camsWithoutData}, volumesWithoutProfile={volumesWithoutProfile}");
		}
	}

	private static void SetBool(SerializedObject so, string name, bool v) { var p = so.FindProperty(name); if (p != null) p.boolValue = v; }
	private static void SetInt(SerializedObject so, string name, int v) { var p = so.FindProperty(name); if (p != null) p.intValue = v; }
	private static void SetFloat(SerializedObject so, string name, float v) { var p = so.FindProperty(name); if (p != null) p.floatValue = v; }
}
