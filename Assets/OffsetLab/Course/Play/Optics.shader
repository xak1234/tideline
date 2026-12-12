Shader "OffsetLab/Optics"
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
            struct Output { float4 pos : SV_POSITION; float3 local : TEXCOORD0; float3 view : TEXCOORD1; };
            Output Vert(float3 vertex : POSITION)
            {
                Output o;
                o.pos = TransformObjectToHClip(vertex);
                o.local = vertex * 1000.0;
                o.view = TransformWorldToObject(_WorldSpaceCameraPos) - vertex;
                return o;
            }
            float highlight(float x, float w) { return exp2(-x*x*w); }
            half4 Frag(Output i) : SV_Target
            {
                float3 v = normalize(i.view);
                float3 pos = i.local;
                if (pos.z > 100)
                {
                    float2 xy = float2(pos.x, abs(pos.y)-26.0) / 18.7;
                    float d = length(xy);
                    float r = length(xy-v.xy*0.19);
                    float3 tint = pos.y>0 ? float3(1,.19,.017) : float3(.009,.32,1);
                    float iris = .12+.52*highlight(r,.95)+1.55*highlight(r,7.2);
                    float rim = 1.85*highlight(d-.79,860)+.52*highlight(d-.63,1700);
                    float glint = highlight(length(xy+float2(.34,.4)-.25*v.xy),70);
                    float3 col = tint * (iris*(1-smoothstep(.64,.96,d)) + rim);
                    return half4(col+float3(.97,.91,.68)*highlight(r,16)*.69 + glint*.9,1);
                }
                float2 n = normalize(pos.xy);
                float facing = saturate(dot(n,normalize(v.xy+float2(0.0001,0))));
                float gleam = highlight(n.y-.46,180)*.8 + highlight(n.y+.58,410)*.28;
                float edge = .28 + .72*smoothstep(0,15,38-abs(pos.z));
                float run = .5+.5*cos(0.13*pos.z-_Time.y*2);
                float fine = .5+.5*sin(n.y*142.0);
                float3 c = lerp(float3(.005,.07,.16),float3(.008,.45,1.16),pow(facing,4));
                c += float3(.04,.57,.9)*(gleam+run*.35+fine*.075);
                c += float3(.29,.6,.75)*highlight(n.y-.46,1350);
                return half4(c*edge,1);
            }
            ENDHLSL
        }
    }
}
