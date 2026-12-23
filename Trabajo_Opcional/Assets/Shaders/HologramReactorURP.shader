Shader "Custom/EscapeRoom/HologramReactorURP"
{
    Properties
    {
        [HDR] _HoloColor ("Color Holograma Inestable (HDR)", Color) = (0.20, 0.88, 2.4, 0.72)
        [HDR] _StableColor ("Color Holograma Estable (HDR)", Color) = (0.35, 2.6, 1.35, 0.88)
        _Stabilized ("Estabilizado", Range(0.0, 1.0)) = 0.0
        _FresnelPower ("Potencia Fresnel", Range(0.5, 6.0)) = 2.4
        _ScanlineFreq ("Frecuencia Scanlines", Range(10.0, 140.0)) = 52.0
        _PulseSpeed ("Velocidad Pulso", Range(0.5, 10.0)) = 3.2
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Transparent"
            "Queue" = "Transparent+5"
            "IgnoreProjector" = "True"
        }

        Pass
        {
            Name "HologramReactorForward"
            Blend SrcAlpha One
            ZWrite Off
            Cull Back

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
            };

            CBUFFER_START(UnityPerMaterial)
                half4 _HoloColor;
                half4 _StableColor;
                half _Stabilized;
                half _FresnelPower;
                half _ScanlineFreq;
                half _PulseSpeed;
            CBUFFER_END

            Varyings vert(Attributes input)
            {
                Varyings output;
                VertexPositionInputs posInputs = GetVertexPositionInputs(input.positionOS.xyz);
                VertexNormalInputs normInputs = GetVertexNormalInputs(input.normalOS);
                output.positionCS = posInputs.positionCS;
                output.positionWS = posInputs.positionWS;
                output.normalWS = normInputs.normalWS;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float3 n = normalize(input.normalWS);
                float3 v = normalize(GetCameraPositionWS() - input.positionWS);
                float fresnel = pow(1.0 - saturate(dot(n, v)), _FresnelPower);

                float scan = 0.72 + 0.28 * sin(input.positionWS.y * _ScanlineFreq - _Time.y * _PulseSpeed * 2.2);
                float flickerFreq = lerp(18.0, 4.0, _Stabilized);
                float flickerAmp = lerp(0.18, 0.04, _Stabilized);
                float flicker = (1.0 - flickerAmp) + flickerAmp * sin(_Time.y * flickerFreq);
                float pulse = 0.85 + 0.15 * sin(_Time.y * _PulseSpeed);

                half4 baseCol = lerp(_HoloColor, _StableColor, _Stabilized);
                float energy = saturate(0.22 + fresnel * 1.15) * scan * flicker * pulse;

                return half4(baseCol.rgb * energy, saturate(baseCol.a * (0.28 + fresnel * 0.95)));
            }
            ENDHLSL
        }
    }
    FallBack Off
}
