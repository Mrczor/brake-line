Shader "WrongLane/Building"
{
    // Ölçüsüne göre kendi pencerelerini çizen bina. Gece pencereler ve dükkânlar yanar.
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        CGPROGRAM
        #pragma surface surf Lambert vertex:vert addshadow
        #pragma target 3.0
        #include "WLEnv.cginc"
        struct Input { float3 meters; float3 face; float3 worldPos; float3 viewDir; float3 worldNormal; };

        float hash(float2 p) { return frac(sin(dot(p, float2(12.9898, 78.233))) * 43758.5453); }

        void vert(inout appdata_full v, out Input o)
        {
            UNITY_INITIALIZE_OUTPUT(Input, o);
            float3 size = float3(length(unity_ObjectToWorld._m00_m10_m20), length(unity_ObjectToWorld._m01_m11_m21), length(unity_ObjectToWorld._m02_m12_m22));
            o.meters = (v.vertex.xyz + 0.5) * size;
            o.face = v.normal;
        }

        void surf(Input IN, inout SurfaceOutput o)
        {
            float3 size = float3(length(unity_ObjectToWorld._m00_m10_m20), length(unity_ObjectToWorld._m01_m11_m21), length(unity_ObjectToWorld._m02_m12_m22));
            float s = floor(frac(size.x * 7.31 + size.y * 3.17 + size.z * 5.77) * 64.0) / 64.0; // Bina numarası
            float3 wall = s < 0.2 ? float3(0.50, 0.24, 0.17) : s < 0.4 ? float3(0.72, 0.62, 0.47) : s < 0.6 ? float3(0.55, 0.57, 0.6) : s < 0.8 ? float3(0.80, 0.76, 0.68) : float3(0.33, 0.38, 0.44);
            float3 n = abs(IN.face);
            o.Albedo = wall * 0.55;
            if (n.y > 0.5) { o.Albedo = float3(0.23, 0.23, 0.25); return; }

            float along = n.x > 0.5 ? IN.meters.z : IN.meters.x;
            float up = IN.meters.y;
            float shop = step(up, 4.0);
            float2 cell = shop > 0.5 ? float2(4.4, 4.0) : float2(lerp(2.2, 3.2, frac(s * 13.0)), 3.2);
            float2 g = shop > 0.5 ? float2(along, up) / cell : float2(along, up - 4.0) / cell;
            float2 id = floor(g) + s * 91.0;
            float2 f = frac(g);
            float2 aa = fwidth(g) * 0.75 + 0.005;
            float2 lo = shop > 0.5 ? float2(0.06, 0.06) : float2(0.2, 0.22);
            float2 hi = shop > 0.5 ? float2(0.94, 0.72) : float2(0.8, 0.84);
            float2 w2 = smoothstep(lo - aa, lo + aa, f) * (1.0 - smoothstep(hi - aa, hi + aa, f));
            float window = w2.x * w2.y;
            // Uzakta titremesin
            window = lerp(window, 0.4, saturate(max(aa.x, aa.y) * 1.6 - 0.4));

            // Kat çizgileri ve dükkân tabelası
            float ledge = step(0.94, f.y) * (1.0 - shop);
            float sign = shop * step(0.76, f.y) * step(f.y, 0.95);
            float h = hash(id);
            float3 signColor = h < 0.25 ? float3(0.8, 0.12, 0.1) : h < 0.5 ? float3(0.05, 0.4, 0.35) : h < 0.75 ? float3(0.9, 0.55, 0.05) : float3(0.08, 0.2, 0.5);

            float3 refl = reflect(-normalize(IN.viewDir), normalize(IN.worldNormal));
            float3 glass = WLEnvironment(IN.worldPos, refl) * 0.35;
            float lit = shop > 0.5 ? step(0.25, h) : step(0.6, h);
            float3 warm = lerp(float3(1.0, 0.72, 0.38), float3(0.75, 0.88, 1.0), step(0.85, hash(id + 5.0)));

            float grime = 0.88 + 0.12 * saturate(up / 6.0);
            float3 facade = lerp(wall * grime, wall * 1.18, ledge);
            facade = lerp(facade, signColor, sign);
            o.Albedo = lerp(facade, float3(0.03, 0.035, 0.045), window);
            o.Emission = window * (glass * (1.0 - lit * _WLNight) + warm * lit * _WLNight * (shop > 0.5 ? 1.0 : 0.6)) + signColor * sign * _WLNight * 0.8;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
