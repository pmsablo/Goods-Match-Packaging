Shader "Custom/VerticalFillFromBottomToTopShader"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _RevealAmount ("Reveal Amount", Range(0, 1)) = 0.0
        _BackgroundColor ("Background Color", Color) = (0.8, 0.8, 0.8, 1.0)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 200

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            float4 _MainTex_ST;
            float _RevealAmount;
            float4 _BackgroundColor;

            Varyings vert (Attributes v)
            {
                Varyings o;
                o.pos = TransformObjectToHClip(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }

            half4 frag (Varyings i) : SV_Target
            {
                half4 texColor = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv);
                float fill = step(_RevealAmount, 1.0 - i.uv.y); // Invert and step function to reverse fill
                return lerp(_BackgroundColor, texColor, fill);
            }
            ENDHLSL
        }
    }
    FallBack "Diffuse"
}
