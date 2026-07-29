Shader "Custom/Outline"
{
    Properties
    {
        _OutlineColor ("Outline Color", Color) = (1,1,1,1)
        _OutlineWidth ("Outline Width", Range(0,0.05)) = 0.01
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline"="UniversalPipeline"
            "RenderType"="Opaque"
        }

        Pass
        {
            Name "Outline"

            Cull Front

            ZWrite Off

            ZTest LEqual

            Offset -1,-1

            HLSLPROGRAM

            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
            };

            CBUFFER_START(UnityPerMaterial)

            float4 _OutlineColor;
            float _OutlineWidth;

            CBUFFER_END

            Varyings Vert(Attributes IN)
            {
                Varyings OUT;

                float3 position =
                    IN.positionOS.xyz +
                    IN.normalOS * _OutlineWidth;

                OUT.positionHCS =
                    TransformObjectToHClip(position);

                return OUT;
            }

            half4 Frag(Varyings IN) : SV_Target
            {
                return _OutlineColor;
            }

            ENDHLSL
        }
    }
}