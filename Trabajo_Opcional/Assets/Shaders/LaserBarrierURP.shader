Shader "Custom/EscapeRoom/LaserBarrierURP"
{
    Properties
    {
        [HDR] _LaserColor ("Color Laser (HDR)", Color) = (2.6, 0.22, 0.22, 0.82)
        [HDR] _EdgeColor ("Color Borde Disolucion (HDR)", Color) = (3.5, 1.4, 0.2, 1.0)
        _Dissolve ("Disolucion", Range(0.0, 1.0)) = 0.0
        _BeamFrequency ("Frecuencia Haces", Range(4.0, 40.0)) = 18.0
        _ScrollSpeed ("Velocidad Animacion", Range(0.0, 10.0)) = 2.8
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
        }

        Pass
        {
            Name "LaserBarrierForward"
            Blend SrcAlpha OneMinusSrcAlpha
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
            };

            CBUFFER_START(UnityPerMaterial)
                half4 _LaserColor;
                half4 _EdgeColor;
                half _Dissolve;
                half _BeamFrequency;
                half _ScrollSpeed;
            CBUFFER_END

            float hash21(float2 p)
            {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float2 uv = input.uv;

                // Ruido procedural sencillo para disolucion limpia de la barrera
                float2 gridUv = floor(uv * float2(16.0, 26.0));
                float n1 = hash21(gridUv);
                float n2 = hash21(floor(uv * float2(40.0, 60.0)));
                float noise = lerp(n1, n2, 0.35);

                float threshold = _Dissolve * 1.12;
                float mask = noise - threshold;
                clip(mask);

                float edge = 1.0 - smoothstep(0.0, 0.08, mask);
                edge *= step(0.001, _Dissolve);

                // Haces horizontales animados + rejilla energetica vertical
                float hBeam = pow(0.5 + 0.5 * sin(uv.y * _BeamFrequency * 6.28318 + _Time.y * _ScrollSpeed * 2.5), 10.0);
                float scanWave = smoothstep(0.82, 1.0, sin((uv.y - _Time.y * 0.45 * _ScrollSpeed) * 14.0));
                float vGrid = pow(0.5 + 0.5 * sin(uv.x * 24.0 * 6.28318), 16.0) * 0.4;
                float flicker = 0.88 + 0.12 * sin(_Time.y * 19.0 + uv.y * 9.0);

                // Marco lateral mas intenso
                float border = saturate(smoothstep(0.42, 0.5, abs(uv.x - 0.5)) + smoothstep(0.44, 0.5, abs(uv.y - 0.5)));

                float energy = saturate(0.18 + hBeam * 0.9 + scanWave * 0.55 + vGrid + border * 0.65) * flicker;
                half3 col = lerp(_LaserColor.rgb * energy, _EdgeColor.rgb, edge);
                half alpha = saturate((energy * _LaserColor.a) + edge);

                return half4(col, alpha);
            }
            ENDHLSL
        }
    }
    FallBack Off
}
