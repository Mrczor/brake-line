Shader "WrongLane/CarPaint"
{
    // Yansımalı yüzey: boya, cam, krom, lastik. _Hue ile aynı araba başka renkte olur.
    Properties
    {
        _Color ("Renk", Color) = (1, 1, 1, 1)
        _MainTex ("Doku", 2D) = "white" {}
        _Hue ("Renk kaydırma (0-1)", Range(0, 1)) = 0
        _Reflect ("Yansıma", Range(0, 1)) = 0.12
        _Fresnel ("Kenar yansıması", Range(0, 1)) = 0.6
        _Shine ("Güneş parlaması", Range(0, 4)) = 1.5
        _Gloss ("Parlama keskinliği", Range(0.03, 1)) = 0.7
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        CGPROGRAM
        #pragma surface surf BlinnPhong addshadow
        #pragma target 3.0
        #include "WLEnv.cginc"
        sampler2D _MainTex;
        fixed4 _Color;
        float _Mirror; // Stüdyo zeminindeki ters kopya için
        half _Hue, _Reflect, _Fresnel, _Shine, _Gloss;
        struct Input { float2 uv_MainTex; float3 worldPos; float3 worldNormal; float3 worldRefl; float3 viewDir; };

        // Gri tonlara dokunmadan rengi döndür
        float3 HueShift(float3 c, float h)
        {
            float a = h * 6.2831853;
            float3 k = float3(0.57735, 0.57735, 0.57735);
            return saturate(c * cos(a) + cross(k, c) * sin(a) + k * dot(k, c) * (1.0 - cos(a)));
        }

        void surf(Input IN, inout SurfaceOutput o)
        {
            float3 c = HueShift(tex2D(_MainTex, IN.uv_MainTex).rgb, _Hue) * _Color.rgb;
            float fres = pow(1.0 - saturate(dot(normalize(IN.viewDir), o.Normal)), 4.0);
            float k = saturate(_Reflect + _Fresnel * fres);
            // Küçük ve kıvrımlı parçalarda yansıma nokta nokta parlamasın
            float bend = saturate(length(fwidth(IN.worldNormal)) * 1.3);
            k *= 1.0 - 0.9 * bend;
            o.Albedo = c * (1.0 - k);
            float3 r = normalize(IN.worldRefl);
            float3 p = IN.worldPos;
            if (_Mirror > 0.5) { r.y = -r.y; p.y = 0.5 - p.y; }
            o.Emission = WLEnvironment(p, r) * k;
            o.Specular = _Gloss;
            o.Gloss = _Shine * (1.0 - bend);
        }
        ENDCG
    }
    FallBack "Diffuse"
}
