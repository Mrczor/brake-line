// Arabaların boyasında görünen gökyüzü, yol ve sokak lambası yansıması.
// Renkler DayNight.cs'den gelir, böylece yansıma da gündüzden geceye döner.
#ifndef WL_ENV
#define WL_ENV
fixed4 _WLSkyTop, _WLHorizon;
float _WLNight, _WLDistance;
float _WLStudio; // 1 = menüdeki stüdyo (MenuStudio.cs)

float SoftBox(float2 p, float2 halfSize, float soft)
{
    float2 e = smoothstep(halfSize + soft, halfSize - soft, abs(p));
    return e.x * e.y;
}

// Stüdyo: tepede büyük softbox, iki yanda uzun şerit ışık. Siyah boyada uzun parlak çizgiler bırakır.
float3 WLStudioLights(float3 p, float3 r)
{
    float3 col = lerp(float3(0.010, 0.011, 0.014), float3(0.035, 0.04, 0.05), saturate(r.y));
    // Duvarlardan gelen yumuşak ışık: yan panellerin hattını çizer
    float band = exp(-pow((r.y - 0.02) * 5.5, 2.0));
    col += band * float3(0.55, 0.62, 0.75) * (0.55 + 0.45 * saturate(-r.x)) * 1.5;
    if (r.y > 0.02)
    {
        float3 h = p + r * ((5.0 - p.y) / r.y);
        col += SoftBox(h.xz - float2(0.0, 0.3), float2(1.1, 3.4), 0.35) * float3(1.0, 0.98, 0.95) * 9.0;
    }
    float side = r.x > 0.0 ? 1.0 : -1.0;
    if (abs(r.x) > 0.02)
    {
        float3 h = p + r * ((side * 6.0 - p.x) / r.x);
        col += SoftBox(h.zy - float2(0.0, 2.3), float2(5.5, 0.28), 0.12) * (side < 0.0 ? float3(0.95, 0.98, 1.0) * 11.0 : float3(0.75, 0.85, 1.0) * 7.0);
    }
    if (r.z > 0.02)
    {
        float3 h = p + r * ((9.0 - p.z) / r.z);
        col += SoftBox(h.xy - float2(-1.0, 3.0), float2(3.2, 0.35), 0.15) * 6.0;
    }
    return col;
}

float3 WLEnvironment(float3 worldPos, float3 r)
{
    if (_WLStudio > 0.5) return WLStudioLights(worldPos, r);

    float3 sky = lerp(_WLHorizon.rgb, _WLSkyTop.rgb, pow(saturate(r.y * 1.6), 0.6));
    float3 ground = lerp(float3(0.07, 0.07, 0.08), _WLHorizon.rgb * 0.35, 0.35);
    float3 col = lerp(ground, sky, smoothstep(-0.06, 0.05, r.y));

    // Gece tepeden geçen sokak lambaları kaportada kayar
    if (r.y > 0.1)
    {
        float2 hit = worldPos.xz + r.xz / r.y * 7.0;
        float z = (frac((hit.y + _WLDistance) / 50.0) - 0.5) * 50.0;
        float spot = exp(-z * z * 0.12) * exp(-pow(abs(hit.x) - 4.0, 2.0) * 0.25);
        col += spot * _WLNight * float3(1.0, 0.75, 0.42) * 2.2;
    }
    return col;
}
#endif
