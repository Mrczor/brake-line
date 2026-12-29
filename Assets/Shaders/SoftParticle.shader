Shader "WrongLane/SoftParticle"
{
    SubShader
    {
        Tags { "Queue"="Transparent+10" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float4 color : COLOR; };
            v2f vert(appdata_full v) { v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.texcoord.xy * 2 - 1; o.color = v.color; return o; }
            float4 frag(v2f i) : SV_Target
            {
                float a = saturate(1 - dot(i.uv, i.uv));
                return float4(i.color.rgb, i.color.a * a);
            }
            ENDCG
        }
    }
}
