Shader "WrongLane/GroundGlow"
{
    // Yola vuran yumuşak ışık lekesi
    Properties
    {
        _Color ("Renk", Color) = (1, 0, 0, 1)
        _Strength ("Güç", Float) = 1
        _Brake ("Fren", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Blend One One ZWrite Off Cull Off Offset -1, -1
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float4 _Color; float _Strength, _Brake, _WLNight;
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
            v2f vert(appdata_base v) { v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.texcoord.xy * 2 - 1; return o; }
            float4 frag(v2f i) : SV_Target
            {
                float r2 = dot(i.uv, i.uv);
                float a = exp(-4.5 * r2) * saturate(1 - r2);
                return float4(_Color.rgb * a * _Strength * (_WLNight + _Brake * (0.6 + 0.7 * _WLNight)), 1);
            }
            ENDCG
        }
    }
}
