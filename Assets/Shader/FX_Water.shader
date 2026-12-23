Shader "FX/Water"
{
	Properties
	{
		_WaveScale ("Wave scale", Range(0.02, 0.15)) = 0.063
		_ReflDistort ("Reflection distort", Range(0, 1.5)) = 0.44
		_RefrDistort ("Refraction distort", Range(0, 1.5)) = 0.4
		_RefrColor ("Refraction color", Color) = (0.34,0.85,0.92,1)
		[NoScaleOffset] _Fresnel ("Fresnel (A) ", 2D) = "gray" {}
		[NoScaleOffset] _BumpMap ("Normalmap ", 2D) = "bump" {}
		WaveSpeed ("Wave speed (map1 x,y; map2 x,y)", Vector) = (19,9,-16,-7)
		[NoScaleOffset] _ReflectiveColor ("Reflective color (RGB) fresnel (A) ", 2D) = "" {}
		_HorizonColor ("Simple water horizon color", Color) = (0.172,0.463,0.435,1)
		[HideInInspector] _ReflectionTex ("Internal Reflection", 2D) = "" {}
		[HideInInspector] _RefractionTex ("Internal Refraction", 2D) = "" {}
	}
	// URP upgrade of FX/Water preserving the refractive/fresnel ripple look with SRP Batcher & URP fog support.
	SubShader
	{
		Tags
		{
			"RenderType" = "Opaque"
			"RenderPipeline" = "UniversalPipeline"
		}

		Pass
		{
			Name "ForwardLit"
			Tags { "LightMode" = "UniversalForward" }

			HLSLPROGRAM
			#pragma target 2.0
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile_fog
			#pragma multi_compile_instancing

			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

			TEXTURE2D(_BumpMap);
			SAMPLER(sampler_BumpMap);
			TEXTURE2D(_Fresnel);
			SAMPLER(sampler_Fresnel);

			CBUFFER_START(UnityPerMaterial)
				half4 _RefrColor;
				half4 _HorizonColor;
				float4 WaveSpeed;
				float _WaveScale;
				float _ReflDistort;
				float _RefrDistort;
			CBUFFER_END

			struct Attributes
			{
				float4 positionOS : POSITION;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};

			struct Varyings
			{
				float4 positionCS : SV_POSITION;
				float2 bump0 : TEXCOORD0;
				float2 bump1 : TEXCOORD1;
				float3 viewDir : TEXCOORD2;
				half fogFactor : TEXCOORD3;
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

				float4 scale4 = float4(_WaveScale, _WaveScale, _WaveScale * 0.4, _WaveScale * 0.45);
				float4 offset = frac(WaveSpeed * scale4 * _Time.y / 20.0);
				float4 temp = vertexInput.positionWS.xzxz * scale4 + offset;
				o.bump0 = temp.xy;
				o.bump1 = temp.wz;
				o.viewDir = normalize(GetWorldSpaceViewDir(vertexInput.positionWS)).xzy;
				o.fogFactor = ComputeFogFactor(vertexInput.positionCS.z);
				return o;
			}

			half4 frag(Varyings i) : SV_Target
			{
				UNITY_SETUP_INSTANCE_ID(i);
				UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);

				half3 b1 = UnpackNormal(SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, i.bump0)).rgb;
				half3 b2 = UnpackNormal(SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, i.bump1)).rgb;
				half3 bump = (b1 + b2) * 0.5h;
				half fres = dot(normalize(i.viewDir), bump);
				half fresnel = SAMPLE_TEXTURE2D(_Fresnel, sampler_Fresnel, float2(fres, fres)).a;

				half refrShade = 0.5h + bump.x * (half)_RefrDistort * 0.35h;
				half reflShade = 0.5h + bump.y * (half)_ReflDistort * 0.35h;
				half3 refr = refrShade * _RefrColor.rgb;
				half3 refl = reflShade.xxx;
				half4 col = half4(lerp(refr, refl, fresnel), 1.0h);
				col.rgb = MixFog(col.rgb, i.fogFactor);
				return col;
			}
			ENDHLSL
		}

		Pass
		{
			Name "DepthOnly"
			Tags { "LightMode" = "DepthOnly" }
			ZWrite On
			ColorMask R

			HLSLPROGRAM
			#pragma target 2.0
			#pragma vertex DepthVert
			#pragma fragment DepthFrag
			#pragma multi_compile_instancing

			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

			struct Attributes
			{
				float4 positionOS : POSITION;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};

			struct Varyings
			{
				float4 positionCS : SV_POSITION;
				UNITY_VERTEX_INPUT_INSTANCE_ID
				UNITY_VERTEX_OUTPUT_STEREO
			};

			Varyings DepthVert(Attributes input)
			{
				Varyings output = (Varyings)0;
				UNITY_SETUP_INSTANCE_ID(input);
				UNITY_TRANSFER_INSTANCE_ID(input, output);
				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
				output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
				return output;
			}

			half DepthFrag(Varyings input) : SV_Target
			{
				return input.positionCS.z;
			}
			ENDHLSL
		}
	}
}
