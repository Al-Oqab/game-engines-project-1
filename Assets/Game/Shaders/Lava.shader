// Animated lava for the rising lava sprite. Three sine waves over the world
// position and time are mixed into a value between 0 and 1, which blends
// between a dark and a bright lava color.
Shader "Custom/Lava"
{
    Properties
    {
        // SpriteRenderer always sets _MainTex; the lava ignores the sprite's pixels.
        [MainTexture] _MainTex ("Sprite", 2D) = "white" {}
        _ColorDark ("Dark Color", Color) = (0.55, 0.05, 0.0, 1)
        _ColorBright ("Bright Color", Color) = (1.0, 0.6, 0.0, 1)
        _WaveScale ("Wave Scale", Float) = 0.5
        _WaveSpeed ("Wave Speed", Float) = 1.5
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Transparent" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            // Like other sprites, don't write depth, so effects at the same depth (particles) still draw on top.
            ZWrite Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
            };

            CBUFFER_START(UnityPerMaterial)
                float4 _ColorDark;
                float4 _ColorBright;
                float _WaveScale;
                float _WaveSpeed;
            CBUFFER_END

            Varyings vert(Attributes input)
            {
                Varyings output;
                // World position, so the pattern doesn't stretch when the sprite is scaled.
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionHCS = TransformWorldToHClip(output.positionWS);
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float2 p = input.positionWS.xy * _WaveScale;
                float t = _Time.y * _WaveSpeed;

                // Each sin is between -1 and 1, so the sum is between -3 and 3.
                float waves = sin(p.x * 3.0 + t) + sin(p.y * 2.0 - t * 1.3) + sin((p.x + p.y) * 1.7 + t * 0.7);
                float glow = saturate(waves / 6.0 + 0.5);

                return lerp(_ColorDark, _ColorBright, glow);
            }
            ENDHLSL
        }
    }
}
