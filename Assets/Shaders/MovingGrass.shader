Shader "WrongLane/MovingGrass"
{
    // Zemin, gidilen yol kadar kayar (mesafeyi StreetLamps.cs veriyor).
    // Solda toprak kenar ve çim, sağda kaldırım.
    Properties
    {
        _MainTex ("Doku", 2D) = "white" {}
        _Color ("Renk", Color) = (1, 1, 1, 1)
        _TileSize ("Karo boyu", Float) = 20
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        CGPROGRAM
        #pragma surface surf Lambert
        #pragma target 3.0
        #include "WLNoise.cginc"
        sampler2D _MainTex;
        fixed4 _Color;
        float _TileSize, _WLDistance;
        struct Input { float3 worldPos; };

        float hash(float2 p) { return frac(sin(dot(p, float2(12.9898, 78.233))) * 43758.5453); }

        void surf(Input IN, inout SurfaceOutput o)
        {
            float2 p = float2(IN.worldPos.x, IN.worldPos.z + _WLDistance);
            float far = saturate(length(IN.worldPos.xz) / 160.0);

            // Mesafe 1000'de başa döner, desen de 1000 metreyi tam bölmeli (1, 6 ve 62 tekrar)
            float2 q = p / 1000.0;
            float big = tex2D(_WLNoise, q).r, mid = tex2D(_WLNoise, q * 6.0).r, small = tex2D(_WLNoise, q * 62.0).r;
            float3 tex = tex2D(_MainTex, p / _TileSize).rgb;
            float3 grass = lerp(float3(0.10, 0.20, 0.035), float3(0.27, 0.34, 0.07), big * 0.6 + mid * 0.4);
            grass *= lerp(0.75 + 0.5 * small, 1.0, far) * (0.7 + dot(tex, 0.6));
            float3 dirt = float3(0.30, 0.24, 0.17) * (0.75 + 0.5 * small);
            float edge = 6.0 + mid * 1.6;
            float3 left = lerp(dirt, grass, smoothstep(edge - 0.5, edge + 0.5, abs(p.x)));

            // Kaldırım: bordür taşı ve karolar
            float2 tile = frac(p / 1.25);
            float2 a = fwidth(p / 1.25) + 0.02;
            float2 line2 = smoothstep(0.0, a, tile) * smoothstep(0.0, a, 1.0 - tile);
            float joint = lerp(line2.x * line2.y, 0.9, saturate(max(a.x, a.y) * 2.0));
            float3 paving = float3(0.42, 0.41, 0.39) * lerp(0.7, 1.0, joint) * (0.9 + 0.2 * hash(floor(float2(p.x, fmod(p.y, 1000.0)) / 1.25)));
            float3 curb = float3(0.62, 0.61, 0.58);
            float3 right = lerp(curb, paving, step(5.45, p.x));
            right = lerp(right, grass, smoothstep(31.0, 32.0, p.x));

            o.Albedo = p.x > 0.0 ? right : left;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
