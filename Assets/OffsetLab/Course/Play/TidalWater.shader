Shader "OffsetLab/TidalWater"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma editor_sync_compilation
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Output { float4 pos : SV_POSITION; float3 world : TEXCOORD0; };
            Output Vert(float3 vertex : POSITION)
            {
                Output o;
                o.world = TransformObjectToWorld(vertex);
                o.pos = TransformWorldToHClip(o.world);
                return o;
            }
            half4 Frag(Output i) : SV_Target
            {
                float2 p = i.world.xz;
                float time = _Time.y;
                float swell = sin(p.x*1.7 + p.y*3.5 + time*1.55);
                float ripple = sin(p.x*1.3 - p.y*6.5 + time*1.1 + swell);
                float cap = sin(p.y*14.0 + p.x*2.0 + time*2.3 + ripple*1.55);
                float3 n = normalize(float3(0.04*swell + 0.03*ripple,1,0.06*ripple + 0.023*cap));
                float3 view = normalize(_WorldSpaceCameraPos-i.world);
                float fresnel = pow(1-saturate(dot(n,view)),3.3);
                float3 col = lerp(float3(0.012,0.102,0.136),float3(0.28,0.54,0.62),fresnel);
                col += float3(0.01,0.025,0.03)*(cap + ripple);
                float glint = pow(saturate(dot(reflect(-view,n),normalize(float3(.84,.29,.37)))),140);
                return half4(col+float3(1.55,1.15,.68)*glint,1);
            }
            ENDHLSL
        }
    }
}
