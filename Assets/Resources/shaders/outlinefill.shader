Shader "Custom/Outline Fill"
{
	Properties
	{
		[Enum(UnityEngine.Rendering.CompareFunction)] _ZTest ("ZTest", Float) = 0
		_OutlineColor ("Outline Color", Color) = (1,1,1,1)
		_OutlineWidth ("Outline Width", Range(0, 10)) = 2
	}
	// URP QuickOutline fill: pushes the mesh out along its smoothed normals (UV3) and draws only outside the mask.
	SubShader
	{
		Tags
		{
			"Queue" = "Transparent+110"
			"RenderType" = "Transparent"
			"DisableBatching" = "True"
			"RenderPipeline" = "UniversalPipeline"
		}

		Pass
		{
			Name "Fill"
			Tags { "LightMode" = "SRPDefaultUnlit" }
			Cull Off
			ZTest [_ZTest]
			ZWrite Off
			Blend SrcAlpha OneMinusSrcAlpha
			ColorMask RGB
			Stencil
			{
				Ref 1
				Comp NotEqual
			}

			HLSLPROGRAM
			#pragma target 2.0
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile_instancing

			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

			CBUFFER_START(UnityPerMaterial)
				half4 _OutlineColor;
				float _OutlineWidth;
			CBUFFER_END

			struct Attributes
			{
				float4 positionOS : POSITION;
				float3 normalOS : NORMAL;
				float3 smoothNormal : TEXCOORD3;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};

			struct Varyings
			{
				float4 positionCS : SV_POSITION;
				half4 color : COLOR;
				UNITY_VERTEX_INPUT_INSTANCE_ID
				UNITY_VERTEX_OUTPUT_STEREO
			};

			Varyings vert(Attributes input)
			{
				Varyings output = (Varyings)0;
				UNITY_SETUP_INSTANCE_ID(input);
				UNITY_TRANSFER_INSTANCE_ID(input, output);
				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

				float3 normalOS = any(input.smoothNormal) ? input.smoothNormal : input.normalOS;
				float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
				float3 viewPosition = TransformWorldToView(positionWS);
				float3 worldNormal = TransformObjectToWorldNormal(normalOS);
				float3 viewNormal = TransformWorldToViewNormal(worldNormal, true);
				output.positionCS = TransformWViewToHClip(viewPosition + viewNormal * -viewPosition.z * _OutlineWidth / 1000.0);
				output.color = _OutlineColor;
				return output;
			}

			half4 frag(Varyings input) : SV_Target
			{
				UNITY_SETUP_INSTANCE_ID(input);
				UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
				return input.color;
			}
			ENDHLSL
		}
	}
}
