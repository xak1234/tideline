Shader "OffsetLab/Through"
{
    Properties { _GateTex ("View", 2D) = "black" {} }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Geometry+20" "RenderType"="Opaque" }
        Pass
        {
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma editor_sync_compilation
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_GateTex);
            SAMPLER(sampler_GateTex);
            struct Output { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
            Output Vert(float3 vertex : POSITION, float2 uv : TEXCOORD0)
            {
                Output o;
                o.pos = TransformObjectToHClip(vertex);
                o.uv = uv;
                return o;
            }
            half4 Frag(Output i) : SV_Target
            {
                float2 uv = GetNormalizedScreenSpaceUV(i.pos);
                float2 edge = abs(i.uv-0.5)*2.0;
                float rim = smoothstep(0.89,1.0,max(edge.x,edge.y));
                half3 view = SAMPLE_TEXTURE2D(_GateTex, sampler_GateTex, uv).rgb;
                return half4(view * (1.0-0.28*rim) + rim * half3(0.06,0.15,0.15),1);
            }
            ENDHLSL
        }
    }
}
