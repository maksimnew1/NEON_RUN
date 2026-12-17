Shader "NeonRun/City"
{
    Properties { _Color("Color", Color)=(1,1,1,1) _Glow("Glow", Range(0,3))=0 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Name "NeonForward"
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _Color; float _Glow;
            CBUFFER_END
            struct Attributes { float4 positionOS:POSITION; float3 normalOS:NORMAL; };
            struct Varyings { float4 positionCS:SV_POSITION; float3 normalWS:TEXCOORD0; float fog:TEXCOORD1; };
            Varyings vert(Attributes v)
            {
                Varyings o; o.positionCS=TransformObjectToHClip(v.positionOS.xyz);
                o.normalWS=TransformObjectToWorldNormal(v.normalOS); o.fog=ComputeFogFactor(o.positionCS.z); return o;
            }
            half4 frag(Varyings i):SV_Target
            {
                half light=.48+.60*saturate(dot(normalize(i.normalWS),normalize(float3(-.4,.85,-.3))));
                half3 col=_Color.rgb*(light+_Glow);
                return half4(MixFog(col,i.fog),1);
            }
            ENDHLSL
        }
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "UnityCG.cginc"
            float4 _Color; float _Glow;
            struct Varyings { float4 pos:SV_POSITION; float3 norm:TEXCOORD0; UNITY_FOG_COORDS(1) };
            Varyings vert(appdata_base v){Varyings o;o.pos=UnityObjectToClipPos(v.vertex);o.norm=UnityObjectToWorldNormal(v.normal);UNITY_TRANSFER_FOG(o,o.pos);return o;}
            fixed4 frag(Varyings i):SV_Target
            {fixed4 c=fixed4(_Color.rgb*(.48+.60*saturate(dot(normalize(i.norm),normalize(float3(-.4,.85,-.3))))+_Glow),1);UNITY_APPLY_FOG(i.fogCoord,c);return c;}
            ENDCG
        }
    }
}
