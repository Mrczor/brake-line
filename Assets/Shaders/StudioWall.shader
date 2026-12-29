Shader "WrongLane/StudioWall"
{
    // Menüdeki garajın duvarları ve tavanı (skybox olarak çizilir)
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"
            #include "StudioWall.cginc"
            struct v2f { float4 pos : SV_POSITION; float3 dir : TEXCOORD0; };
            v2f vert(float4 v : POSITION) { v2f o; o.pos = UnityObjectToClipPos(v); o.dir = v.xyz; return o; }
            float4 frag(v2f i) : SV_Target { return float4(Garage(_WorldSpaceCameraPos, normalize(i.dir), 0.0) + GDither(i.pos.xy), 1); }
            ENDCG
        }
    }
}
