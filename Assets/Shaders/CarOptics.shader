Shader "WrongLane/CarOptics"
{
    // Trafik arabalarının far ve stop dokusu: gece kendi rengiyle yanar
    Properties
    {
        _MainTex ("Doku", 2D) = "white" {}
        _NightLevel ("Gece parlaklığı", Float) = 2.2
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        CGPROGRAM
        #pragma surface surf Lambert
        sampler2D _MainTex;
        float _NightLevel, _WLNight;
        struct Input { float2 uv_MainTex; };
        void surf(Input IN, inout SurfaceOutput o)
        {
            fixed3 c = tex2D(_MainTex, IN.uv_MainTex).rgb;
            o.Albedo = c;
            o.Emission = c * (0.12 + _NightLevel * _WLNight);
        }
        ENDCG
    }
    FallBack "Diffuse"
}
