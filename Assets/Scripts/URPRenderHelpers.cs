using System;
using System.Collections.Generic;
using System.Reflection;

using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public static class URPRenderHelpers
{
    private static bool _warnedSSAOReflection;

    private static UniversalRenderPipelineAsset _lightsAsset;
    private static int _originalAdditionalLightsCount;
    private static bool? _lastLightsEnabled;

    private static readonly Dictionary<Camera, bool> _originalCameraPostProcessing =
        new Dictionary<Camera, bool>();

///// SHADER - CREATED BY ASACTIONMODE

    public static Shader FindLitShader()
    {
        return Shader.Find("Universal Render Pipeline/Lit")
            ?? Shader.Find("Universal Render Pipeline/Simple Lit");
    }

    public static Shader FindSimpleLitShader()
    {
        return Shader.Find("Universal Render Pipeline/Simple Lit")
            ?? Shader.Find("Universal Render Pipeline/Lit");
    }

    public static void SwapShaderPreservingBase(Material mat, Shader targetShader)
    {
        if (mat == null || targetShader == null || mat.shader == targetShader)
            return;

        Texture mainTex = mat.HasProperty("_BaseMap")
            ? mat.GetTexture("_BaseMap")
            : (mat.HasProperty("_MainTex") ? mat.GetTexture("_MainTex") : null);

        Color baseColor = mat.HasProperty("_BaseColor")
            ? mat.GetColor("_BaseColor")
            : (mat.HasProperty("_Color") ? mat.GetColor("_Color") : Color.white);

        mat.shader = targetShader;

        if (mainTex != null && mat.HasProperty("_BaseMap"))
            mat.SetTexture("_BaseMap", mainTex);

        if (mat.HasProperty("_BaseColor"))
            mat.SetColor("_BaseColor", baseColor);
    }

    public static void SetSmoothness(Material mat, float value)
    {
        if (mat == null)
            return;

        if (mat.HasProperty("_Smoothness"))
            mat.SetFloat("_Smoothness", value);

        if (mat.HasProperty("_Glossiness"))
            mat.SetFloat("_Glossiness", value);
    }

    public static void SetMaterialCutout(Material mat, float cutoff = 0.5f)
    {
        if (mat == null)
            return;

        if (mat.HasProperty("_Surface"))
            mat.SetFloat("_Surface", 0f);

        if (mat.HasProperty("_AlphaClip"))
            mat.SetFloat("_AlphaClip", 1f);

        if (mat.HasProperty("_Cutoff"))
            mat.SetFloat("_Cutoff", cutoff);

        mat.EnableKeyword("_ALPHATEST_ON");
        mat.DisableKeyword("_SURFACE_TYPE_TRANSPARENT");

        mat.SetOverrideTag("RenderType", "TransparentCutout");
        mat.renderQueue = (int)RenderQueue.AlphaTest;
    }

    public static void MakeMaterialTransparent(Material mat)
    {
        if (mat == null)
            return;

        Shader simpleLit = FindSimpleLitShader();

        if (simpleLit != null)
            SwapShaderPreservingBase(mat, simpleLit);

        if (mat.HasProperty("_Surface"))
            mat.SetFloat("_Surface", 1f);

        if (mat.HasProperty("_Blend"))
            mat.SetFloat("_Blend", 0f);

        if (mat.HasProperty("_SrcBlend"))
            mat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);

        if (mat.HasProperty("_DstBlend"))
            mat.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);

        if (mat.HasProperty("_SrcBlendAlpha"))
            mat.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);

        if (mat.HasProperty("_DstBlendAlpha"))
            mat.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha);

        if (mat.HasProperty("_ZWrite"))
            mat.SetFloat("_ZWrite", 0f);

        mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        mat.DisableKeyword("_ALPHAMODULATE_ON");

        mat.SetOverrideTag("RenderType", "Transparent");
        mat.renderQueue = (int)RenderQueue.Transparent;
    }

    private static void SetReflectedField(
        object target,
        string fieldName,
        object value)
    {
        if (target == null)
            return;

        FieldInfo field = target.GetType().GetField(
            fieldName,
            BindingFlags.Instance |
            BindingFlags.Public |
            BindingFlags.NonPublic
        );

        if (field == null)
            return;

        if (field.FieldType.IsEnum && value is string enumName)
        {
            field.SetValue(
                target,
                Enum.Parse(field.FieldType, enumName, true)
            );

            return;
        }

        if (value != null)
        {
            if (field.FieldType.IsAssignableFrom(value.GetType()))
            {
                field.SetValue(target, value);
                return;
            }

            try
            {
                field.SetValue(
                    target,
                    Convert.ChangeType(value, field.FieldType)
                );
            }
            catch
            {
                return;
            }
        }
    }

    private static void ConfigureSSAO(ScreenSpaceAmbientOcclusion ssao)
    {
        if (ssao == null)
            return;

        FieldInfo settingsField = ssao.GetType().GetField(
            "m_Settings",
            BindingFlags.Instance | BindingFlags.NonPublic
        );

        if (settingsField == null)
        {
            if (!_warnedSSAOReflection)
            {
                Debug.LogWarning(
                    "[URPRenderHelpers] Could not locate URP SSAO settings. " +
                    "Configure SSAO manually in the Renderer Data Inspector."
                );

                _warnedSSAOReflection = true;
            }

            return;
        }

        object settings = settingsField.GetValue(ssao);

        if (settings == null)
            return;

        SetReflectedField(settings, "Intensity", 3f);
        SetReflectedField(settings, "Radius", 0.025f);
        SetReflectedField(settings, "Falloff", 35f);
        SetReflectedField(settings, "DirectLightingStrength", 0.25f);

        SetReflectedField(settings, "AOMethod", "InterleavedGradient");
        SetReflectedField(settings, "Source", "DepthNormals");

        SetReflectedField(settings, "Samples", "Low");
        SetReflectedField(settings, "BlurQuality", "Medium");

        SetReflectedField(settings, "Downsample", true);
        SetReflectedField(settings, "AfterOpaque", false);
    }

    public static void SetSSAOEnabled(bool enabled)
    {
        var urpAsset =
            GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;

        if (urpAsset == null)
            return;

        var rendererDataList = urpAsset.rendererDataList;

        for (int i = 0; i < rendererDataList.Length; i++)
        {
            ScriptableRendererData data = rendererDataList[i];

            if (data == null)
                continue;

            foreach (ScriptableRendererFeature feature in data.rendererFeatures)
            {
                if (feature is ScreenSpaceAmbientOcclusion ssao)
                {
                    if (enabled)
                        ConfigureSSAO(ssao);

                    if (ssao.isActive != enabled)
                        ssao.SetActive(enabled);
                }
            }
        }
    }

    public static void ApplyRealtimeLights(bool enabled)
    {
        var urpAsset =
            GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;

        if (urpAsset == null)
            return;

        if (_lightsAsset != urpAsset)
        {
            _lightsAsset = urpAsset;
            _originalAdditionalLightsCount = urpAsset.maxAdditionalLightsCount;
            _lastLightsEnabled = null;
        }

        if (_lastLightsEnabled.HasValue &&
            _lastLightsEnabled.Value == enabled)
            return;

        urpAsset.maxAdditionalLightsCount = enabled
            ? Mathf.Max(_originalAdditionalLightsCount, 8)
            : _originalAdditionalLightsCount;

        _lastLightsEnabled = enabled;
    }

    public static void PrepareProfile(VolumeProfile profile)
    {
        if (profile == null)
            return;

        for (int i = profile.components.Count - 1; i >= 0; i--)
        {
            if (profile.components[i] == null)
                profile.components.RemoveAt(i);
        }

        if (!profile.TryGet(out Bloom _))
            profile.Add<Bloom>(true);

        if (!profile.TryGet(out MotionBlur _))
            profile.Add<MotionBlur>(true);

        if (!profile.TryGet(out DepthOfField _))
            profile.Add<DepthOfField>(true);

        if (!profile.TryGet(out ColorAdjustments _))
            profile.Add<ColorAdjustments>(true);

        if (!profile.TryGet(out Tonemapping _))
            profile.Add<Tonemapping>(true);

        if (!profile.TryGet(out ChromaticAberration _))
            profile.Add<ChromaticAberration>(true);

        if (!profile.TryGet(out Vignette _))
            profile.Add<Vignette>(true);
    }    

    public static void ApplyImageEffects(
        VolumeProfile profile,
        bool resetChaseIntensity = false,
        float normalSaturation = 15f,
        float normalContrast = -15f,
        float grittySaturation = -35f,
        float grittyContrast = -30f)
    {
        if (profile == null)
            return; 

        PrepareProfile(profile);
        bool gritty = GameSettingsKeys.GetBool(
            GameSettingsKeys.EffectColorGrading, false);

        bool master = GameSettingsKeys.GetBool(
            GameSettingsKeys.EffectImageEffects, true);

        bool bloomOn = master && GameSettingsKeys.GetBool(
            GameSettingsKeys.EffectBloom, false);

        bool mbOn = master && GameSettingsKeys.GetBool(
            GameSettingsKeys.EffectMotionBlur, false);

        bool dofOn = master && GameSettingsKeys.GetBool(
            GameSettingsKeys.EffectDepthOfField, false);

        bool chaseOn = master && GameSettingsKeys.GetBool(
            GameSettingsKeys.EffectChase, false);

        bool gradingOn = master && GameSettingsKeys.GetBool(
            GameSettingsKeys.EffectColorGrading, false);

        if (profile.TryGet(out Bloom bloom))
        {
            bloom.active = bloomOn;

            bloom.intensity.overrideState = true;
            bloom.intensity.value = bloomOn ? 0.85f : 0f;

            bloom.threshold.overrideState = true;
            bloom.threshold.value = 0.8f;

            bloom.scatter.overrideState = true;
            bloom.scatter.value = 0.7f;

            bloom.tint.overrideState = true;
            bloom.tint.value = Color.white;
        }

        if (profile.TryGet(out MotionBlur mb))
        {
            mb.active = mbOn;

            mb.intensity.overrideState = true;
            mb.intensity.value = mbOn ? 0.45f : 0f;

            mb.quality.overrideState = true;
            mb.quality.value = MotionBlurQuality.Medium;
        }

        if (profile.TryGet(out DepthOfField dof))
        {
            dof.active = dofOn;

            dof.mode.overrideState = true;
            dof.mode.value = DepthOfFieldMode.Gaussian;

            dof.gaussianStart.overrideState = true;
            dof.gaussianStart.value = 3f;

            dof.gaussianEnd.overrideState = true;
            dof.gaussianEnd.value = 12f;

            dof.gaussianMaxRadius.overrideState = true;
            dof.gaussianMaxRadius.value = 1f;
        }

        if (profile.TryGet(out Tonemapping tone))
        {
            tone.active = master;
            tone.mode.overrideState = true;
            tone.mode.value = TonemappingMode.ACES;
        }

        if (profile.TryGet(out ColorAdjustments cg))
        {
            cg.active = master;

            cg.postExposure.overrideState = true;
            cg.postExposure.value = 1.5f;

            cg.saturation.overrideState = true;
            cg.saturation.value = gritty
                ? grittySaturation
                : normalSaturation;

            cg.contrast.overrideState = true;
            cg.contrast.value = gritty
                ? grittyContrast
                : normalContrast;
        }

        if (profile.TryGet(out ChromaticAberration ca))
        {
            bool active = chaseOn && !resetChaseIntensity;
            ca.active = active;

            ca.intensity.overrideState = true;
            if (!active)
                ca.intensity.value = 0f;
        }

        // I have left ts incase we later add Vignette toggle.
        // -ASActionMode
        if (profile.TryGet(out Vignette v))
        {
            v.active = master;
        }
    }

    private static bool AreAnyPostEffectsEnabled()
    {
        return GameSettingsKeys.GetBool(
            GameSettingsKeys.EffectImageEffects, true);
    }

    public static void ApplyCameraPostProcessingState()
    {
        bool enabled = AreAnyPostEffectsEnabled();

        List<Camera> deadCameras = null;
        foreach (var kvp in _originalCameraPostProcessing)
        {
            if (kvp.Key == null)
            {
                if (deadCameras == null) deadCameras = new List<Camera>();
                deadCameras.Add(kvp.Key);
            }
        }
        if (deadCameras != null)
        {
            for (int i = 0; i < deadCameras.Count; i++)
                _originalCameraPostProcessing.Remove(deadCameras[i]);
        }

        Camera[] cameras = UnityEngine.Object.FindObjectsByType<Camera>(
            FindObjectsInactive.Include,
            FindObjectsSortMode.None
        );

        foreach (Camera cam in cameras)
        {
            if (cam == null)
                continue;

            if (!cam.TryGetComponent<UniversalAdditionalCameraData>(
                out var cameraData))
                continue;

            if (!_originalCameraPostProcessing.TryGetValue(
                cam, out bool originalState))
            {
                originalState = cameraData.renderPostProcessing;
                _originalCameraPostProcessing.Add(cam, originalState);
            }

            cameraData.renderPostProcessing = originalState && enabled;
        }
    }

    public static void ApplyAllSavedRenderSettings(
        bool resetChaseIntensity = false)
    {
        bool master = GameSettingsKeys.GetBool(
            GameSettingsKeys.EffectImageEffects, true);

        bool aoOn = master && GameSettingsKeys.GetBool(
            GameSettingsKeys.EffectAmbientOcclusion, false);

        SetSSAOEnabled(aoOn);

        ApplyRealtimeLights(
            GameSettingsKeys.GetBool(
                GameSettingsKeys.EffectRealtimeLights, true)
        );

        var volumes = UnityEngine.Object.FindObjectsByType<Volume>(
            FindObjectsInactive.Include,
            FindObjectsSortMode.None
        );

        for (int i = 0; i < volumes.Length; i++)
        {
            if (volumes[i] != null &&
                volumes[i].sharedProfile != null)
            {
                ApplyImageEffects(
                    volumes[i].sharedProfile,
                    resetChaseIntensity
                );
            }
        }

        ApplyCameraPostProcessingState();
        EnsureSingleAudioListener();
    }

    public static void EnsureSingleAudioListener()
    {
        var listeners = UnityEngine.Object.FindObjectsByType<AudioListener>(
            FindObjectsInactive.Exclude,
            FindObjectsSortMode.None
        );
        if (listeners == null || listeners.Length <= 1)
            return;

        AudioListener keep = null;
        var mainCam = Camera.main;
        for (int i = 0; i < listeners.Length; i++)
        {
            if (listeners[i] != null && listeners[i].enabled && mainCam != null && listeners[i].gameObject == mainCam.gameObject)
            {
                keep = listeners[i];
                break;
            }
        }
        if (keep == null)
        {
            for (int i = 0; i < listeners.Length; i++)
            {
                if (listeners[i] != null && listeners[i].enabled)
                {
                    keep = listeners[i];
                    break;
                }
            }
        }
        for (int i = 0; i < listeners.Length; i++)
        {
            if (listeners[i] != null && listeners[i] != keep && listeners[i].enabled)
                listeners[i].enabled = false;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void ApplySavedRenderSettings()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;

        Scene active = SceneManager.GetActiveScene();

        ApplyAllSavedRenderSettings(
            active.name == "Menu" || active.name == "EndScene"
        );
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ApplyAllSavedRenderSettings(
            scene.name == "Menu" || scene.name == "EndScene"
        );
    }
}