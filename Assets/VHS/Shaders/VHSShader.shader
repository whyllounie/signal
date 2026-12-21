
Shader "Custom/VHS"
{
    Properties
    {
        _Noise ("Noise", Range(0, 0.1)) = 0.018
        _Scanlines ("Scanlines", Range(0, 0.2)) = 0.035
        _RGBShift ("RGB Shift", Range(0, 0.01)) = 0.0015
        _Tracking ("Tracking", Range(0, 0.1)) = 0.012
        _Vignette ("Vignette", Range(0, 1)) = 0.22
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            ZTest Always
            ZWrite Off
            Cull Off

            HLSLPROGRAM

            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float _Noise;
                float _Scanlines;
                float _RGBShift;
                float _Tracking;
                float _Vignette;
            CBUFFER_END

            float Hash(float2 p)
            {
                return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 uv = input.texcoord;

                // Subtle horizontal tracking distortion
                float row = floor(uv.y * 360.0);
                float glitch = step(
                    0.997,
                    Hash(float2(row, floor(_Time.y * 8.0)))
                );

                uv.x += glitch * _Tracking;

                // RGB channel separation
                float2 shift = float2(_RGBShift, 0);

                half4 color;
                color.r = SAMPLE_TEXTURE2D_X(
                    _BlitTexture, sampler_LinearClamp, uv + shift
                ).r;

                color.g = SAMPLE_TEXTURE2D_X(
                    _BlitTexture, sampler_LinearClamp, uv
                ).g;

                color.b = SAMPLE_TEXTURE2D_X(
                    _BlitTexture, sampler_LinearClamp, uv - shift
                ).b;

                color.a = 1;

                // Animated analog noise
                float2 pixel = floor(uv * float2(640, 360));
                float noise = Hash(
                    pixel + floor(_Time.y * 24.0)
                ) - 0.5;

                color.rgb += noise * _Noise;

                // Horizontal scanlines
                float scanline = sin(uv.y * 360.0 * 3.14159);
                color.rgb *= 1.0 - abs(scanline) * _Scanlines;

                // Soft vignette
                float2 centered = uv * 2.0 - 1.0;
                float vignette = dot(centered, centered);

                color.rgb *= 1.0 - vignette * _Vignette * 0.35;

                return color;
            }

            ENDHLSL
        }
    }
}
