Shader "Custom/EscapeRoom/UVRevealURP"
{
    Properties
    {
        _MainTex ("Mascara UV (B/N)", 2D) = "black" {}
        [HDR] _RevealColor ("Color UV (HDR)", Color) = (0.72, 0.22, 2.8, 1.0)
        _EmissionStrength ("Intensidad Emision", Range(0.2, 5.0)) = 2.0
        _ScanlineDensity ("Densidad Scanlines", Range(0.0, 200.0)) = 70.0
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Transparent"
            "Queue" = "Transparent+10"
            "IgnoreProjector" = "True"
        }

        Pass
        {
            Name "UVRevealForward"
            Blend SrcAlpha One
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                half4 _RevealColor;
                half _EmissionStrength;
                half _ScanlineDensity;
            CBUFFER_END

            // Uniforms globales actualizados desde EscanerUV.cs
            float4 _UVLightPos;
            float4 _UVLightDir;
            float _UVLightCosAngle;
            float _UVLightRange;
            float _UVLightActive;

            Varyings vert(Attributes input)
            {
                Varyings output;
                VertexPositionInputs posInputs = GetVertexPositionInputs(input.positionOS.xyz);
                output.positionCS = posInputs.positionCS;
                output.positionWS = posInputs.positionWS;
                output.uv = TRANSFORM_TEX(input.uv, _MainTex);
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                if (_UVLightActive < 0.5)
                    return half4(0.0, 0.0, 0.0, 0.0);

                float3 toFragment = input.positionWS - _UVLightPos.xyz;
                float dist = length(toFragment);
                float range = max(_UVLightRange, 0.001);
                if (dist > range)
                    return half4(0.0, 0.0, 0.0, 0.0);

                float3 dirToFrag = toFragment / max(dist, 0.0001);
                float cosAngle = dot(normalize(_UVLightDir.xyz), dirToFrag);

                float coneFactor = smoothstep(_UVLightCosAngle - 0.08, _UVLightCosAngle + 0.06, cosAngle);
                float distFactor = 1.0 - smoothstep(range * 0.25, range, dist);
                float uvMask = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv).r;

                float pulse = 0.88 + 0.12 * sin(_Time.y * 4.2 + input.uv.y * 6.0);
                float scanline = 0.90 + 0.10 * sin(input.uv.y * _ScanlineDensity + _Time.y * 6.0);

                float intensity = uvMask * coneFactor * distFactor * pulse * scanline * _UVLightActive;
                if (intensity <= 0.005)
                    return half4(0.0, 0.0, 0.0, 0.0);

                half3 color = _RevealColor.rgb * (_EmissionStrength * intensity);
                return half4(color, saturate(intensity * 1.15));
            }
            ENDHLSL
        }
    }
    FallBack Off
}
