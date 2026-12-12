Shader "OffsetLab/HullType"
{
    Properties { _MainTex ("Font", 2D) = "white" {} }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-10" "RenderType"="Transparent" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            ZTest LEqual
            Cull Back
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma editor_sync_compilation
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            struct V {float4 clip : SV_POSITION; float2 uv : TEXCOORD0; half4 tint : COLOR;};
            V Vert(float3 vertex : POSITION,float2 uv : TEXCOORD0,half4 color : COLOR)
            {
                V o;
                o.clip=TransformObjectToHClip(vertex);
                o.uv=uv; o.tint=color;
                return o;
            }
            half4 Frag(V i) : SV_Target
            {
                return half4(i.tint.rgb * 1.15h,i.tint.a*SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv).a);
            }
            ENDHLSL
        }
    }
}
