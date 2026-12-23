using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Shared runtime helpers for URP shaders, material blend/clipping modes, and SSAO renderer feature toggling.
/// </summary>
public static class URPRenderHelpers
{
	public static Shader FindLitShader()
	{
		return Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Universal Render Pipeline/Simple Lit");
	}

	public static Shader FindSimpleLitShader()
	{
		return Shader.Find("Universal Render Pipeline/Simple Lit") ?? Shader.Find("Universal Render Pipeline/Lit");
	}

	public static void SwapShaderPreservingBase(Material mat, Shader targetShader)
	{
		if (mat == null || targetShader == null || mat.shader == targetShader) return;
		Texture mainTex = mat.HasProperty("_BaseMap") ? mat.GetTexture("_BaseMap") : (mat.HasProperty("_MainTex") ? mat.GetTexture("_MainTex") : null);
		Color baseColor = mat.HasProperty("_BaseColor") ? mat.GetColor("_BaseColor") : (mat.HasProperty("_Color") ? mat.GetColor("_Color") : Color.white);
		mat.shader = targetShader;
		if (mainTex != null && mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", mainTex);
		if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", baseColor);
	}

	public static void SetSmoothness(Material mat, float value)
	{
		if (mat == null) return;
		if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", value);
		if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", value);
	}

	public static void SetMaterialCutout(Material mat, float cutoff = 0.5f)
	{
		if (mat == null) return;
		if (mat.HasProperty("_Surface")) mat.SetFloat("_Surface", 0f);
		if (mat.HasProperty("_AlphaClip")) mat.SetFloat("_AlphaClip", 1f);
		if (mat.HasProperty("_Cutoff")) mat.SetFloat("_Cutoff", cutoff);
		mat.EnableKeyword("_ALPHATEST_ON");
		mat.DisableKeyword("_SURFACE_TYPE_TRANSPARENT");
		mat.SetOverrideTag("RenderType", "TransparentCutout");
		mat.renderQueue = (int)RenderQueue.AlphaTest;
	}

	public static void MakeMaterialTransparent(Material mat)
	{
		if (mat == null) return;
		Shader simpleLit = FindSimpleLitShader();
		if (simpleLit != null) SwapShaderPreservingBase(mat, simpleLit);

		if (mat.HasProperty("_Surface")) mat.SetFloat("_Surface", 1f);
		if (mat.HasProperty("_Blend")) mat.SetFloat("_Blend", 0f);
		if (mat.HasProperty("_SrcBlend")) mat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
		if (mat.HasProperty("_DstBlend")) mat.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
		if (mat.HasProperty("_SrcBlendAlpha")) mat.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
		if (mat.HasProperty("_DstBlendAlpha")) mat.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha);
		if (mat.HasProperty("_ZWrite")) mat.SetFloat("_ZWrite", 0f);

		mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
		mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
		mat.DisableKeyword("_ALPHAMODULATE_ON");
		mat.SetOverrideTag("RenderType", "Transparent");
		mat.renderQueue = (int)RenderQueue.Transparent;
	}

	public static void SetSSAOEnabled(bool enabled)
	{
		var urpAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
		if (urpAsset == null) return;

		var rendererDataList = urpAsset.rendererDataList;
		for (int i = 0; i < rendererDataList.Length; i++)
		{
			ScriptableRendererData data = rendererDataList[i];
			if (data == null) continue;
			foreach (ScriptableRendererFeature feature in data.rendererFeatures)
			{
				if (feature is ScreenSpaceAmbientOcclusion ssao && ssao.isActive != enabled)
				{
					ssao.SetActive(enabled);
				}
			}
		}
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void ApplySavedRenderSettings()
	{
		SetSSAOEnabled(PlayerPrefs.GetInt("EFFECT_AMB") == 1);
	}
}
