Shader "OffsetLab/Sunline"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+5" "RenderType"="Transparent" }
        Pass
        {
            Cull Off
            Blend One One
            ZWrite Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma editor_sync_compilation
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Output { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
            Output Vert(float3 vertex : POSITION,float2 uv : TEXCOORD0)
            {
                Output o;
                o.pos=TransformObjectToHClip(vertex);
                o.uv=uv;
                return o;
            }
            half4 Frag(Output i) : SV_Target
            {
                float d=abs(i.uv.y-0.5)*2.0;
                float wave=frac(3.0*i.uv.x-_Time.y*1.6)-0.5;
                float pulse=exp2(-110*wave*wave);
                float core=1-smoothstep(0.042,0.135+fwidth(d)*0.32,d);
                float halo=pow(saturate(1-d),3.7);
                return half4(half3(1.6,0.78,0.19)*core + half3(1.0,0.29,0.025)*halo*(0.94+1.75*pulse),1);
            }
            ENDHLSL
        }
    }
}
