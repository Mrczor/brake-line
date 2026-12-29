Shader "WrongLane/CarLight"
{
    // Gündüz sönük, gece parlak. _Brake = 1 iken fren lambası gibi yanar.
    Properties
    {
        _Color ("Renk", Color) = (1, 0, 0, 1)
        _DayLevel ("Gündüz parlaklığı", Float) = 0.35
        _NightLevel ("Gece parlaklığı", Float) = 1.3
        _Brake ("Fren", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float4 _Color; float _DayLevel, _NightLevel, _Brake, _WLNight;
            float4 vert(float4 v : POSITION) : SV_POSITION { return UnityObjectToClipPos(v); }
            float4 frag() : SV_Target
            {
                float level = lerp(_DayLevel, _NightLevel, _WLNight) + _Brake * 3.0;
                return float4(_Color.rgb * level, 1);
            }
            ENDCG
        }
    }
}
