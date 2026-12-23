Shader "FX/Glass/Stained BumpDistort"
{
	Properties
	{
		_BumpAmt ("Distortion", Range(0, 128)) = 10
		_MainTex ("Tint Color (RGB)", 2D) = "white" {}
		_BumpMap ("Normalmap", 2D) = "bump" {}
	}
	// URP replacement for Standard Assets FX/Glass/Stained BumpDistort: samples _CameraOpaqueTexture
	// (requires Opaque Texture enabled on the URP Asset), shifts UVs by the normal map, and tints with _MainTex.
	SubShader
	{
		Tags
		{
			"Queue" = "Transparent"
			"RenderType" = "Transparent"
			"RenderPipeline" = "UniversalPipeline"
			"IgnoreProjector" = "True"
		}

		Pass
		{
			Name "ForwardLit"
			Tags { "LightMode" = "UniversalForward" }
			ZWrite Off

			HLSLPROGRAM
			#pragma target 2.0
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile_fog
			#pragma multi_compile_instancing

			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"

			TEXTURE2D(_MainTex);
			SAMPLER(sampler_MainTex);
			TEXTURE2D(_BumpMap);
			SAMPLER(sampler_BumpMap);

			CBUFFER_START(UnityPerMaterial)
				float _BumpAmt;
				float4 _BumpMap_ST;
				float4 _MainTex_ST;
			CBUFFER_END

			struct Attributes
			{
				float4 positionOS : POSITION;
				float2 uv : TEXCOORD0;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};

			struct Varyings
			{
				float4 positionCS : SV_POSITION;
				float2 uvbump : TEXCOORD0;
				float2 uvmain : TEXCOORD1;
				half fogFactor : TEXCOORD2;
				UNITY_VERTEX_INPUT_INSTANCE_ID
				UNITY_VERTEX_OUTPUT_STEREO
			};

			Varyings vert(Attributes v)
			{
				Varyings o = (Varyings)0;
				UNITY_SETUP_INSTANCE_ID(v);
				UNITY_TRANSFER_INSTANCE_ID(v, o);
				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);

				VertexPositionInputs vertexInput = GetVertexPositionInputs(v.positionOS.xyz);
				o.positionCS = vertexInput.positionCS;
				o.uvbump = TRANSFORM_TEX(v.uv, _BumpMap);
				o.uvmain = TRANSFORM_TEX(v.uv, _MainTex);
				o.fogFactor = ComputeFogFactor(vertexInput.positionCS.z);
				return o;
			}

			half4 frag(Varyings i) : SV_Target
			{
				UNITY_SETUP_INSTANCE_ID(i);
				UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);

				half2 bump = UnpackNormal(SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, i.uvbump)).rg;
				float2 screenUV = GetNormalizedScreenSpaceUV(i.positionCS);
				float2 offset = bump * _BumpAmt * _CameraOpaqueTexture_TexelSize.xy;
				float2 distortedUV = saturate(screenUV + offset);

				half3 sceneCol = SampleSceneColor(distortedUV);
				half4 tint = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uvmain);
				half4 col = half4(sceneCol * tint.rgb, 1.0h);
				col.rgb = MixFog(col.rgb, i.fogFactor);
				return col;
			}
			ENDHLSL
		}
	}
}
