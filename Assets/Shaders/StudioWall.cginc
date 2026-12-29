// Menüdeki garaj: beton duvarlar, tavanda LED tüpler. Duvar (skybox) ve zemin yansıması aynı odayı kullanır.
float GHash(float2 p) { return frac(sin(dot(p, float2(12.9898, 78.233))) * 43758.5453); }

float GNoise(float2 p)
{
    float2 i = floor(p), f = frac(p);
    f = f * f * (3.0 - 2.0 * f);
    return lerp(lerp(GHash(i), GHash(i + float2(1, 0)), f.x), lerp(GHash(i + float2(0, 1)), GHash(i + float2(1, 1)), f.x), f.y);
}

float GFbm(float2 p)
{
    return GNoise(p) * 0.5 + GNoise(p * 2.1 + 7.3) * 0.27 + GNoise(p * 4.3 + 3.1) * 0.15 + GNoise(p * 9.1) * 0.08;
}

static const float3 RoomMin = float3(-8.0, 0.25, -10.5);
static const float3 RoomMax = float3(8.0, 5.0, 10.5);

// o noktasından d yönüne bakınca odada ne görünür. blur: zemin yansımasının yumuşaklığı
float3 Garage(float3 o, float3 d, float blur)
{
    o = clamp(o, RoomMin + 0.001, RoomMax - 0.001); // Tam duvar dibinde noktalanma olmasın
    float3 wall = d > 0.0 ? RoomMax : RoomMin;
    float3 t3 = abs(wall - o) / max(abs(d), 1e-4);
    float t = min(t3.x, min(t3.y, t3.z));
    float3 p = o + d * t;

    // Tüpler boydan boya, 3.2 metrede bir
    float lane = abs(frac(p.x / 3.2) - 0.5) * 3.2;

    if (t == t3.y)
    {
        if (d.y < 0.0) return 0.0;
        float ends = smoothstep(9.0, 8.8 - blur, abs(p.z)) * smoothstep(0.02, 0.06 + blur * 0.2, abs(frac(p.z / 4.5) - 0.5));
        float tube = smoothstep(0.09 + blur, 0.05, lane) * ends / (1.0 + blur * 6.0);
        float glow = exp(-lane * 1.8) * 0.10;
        float beam = 1.0 - 0.45 * smoothstep(0.24, 0.20, abs(frac(p.z / 3.5) - 0.5) * 3.5 * 0.5);
        float3 ceiling = float3(0.05, 0.052, 0.056) * (0.7 + 0.6 * GNoise(p.xz * 1.5)) * beam;
        return ceiling + float3(1.0, 0.95, 0.86) * (tube * 5.0 + glow);
    }

    // Beton duvar: lekeler, kalıp izleri, bağlantı delikleri
    bool side = t == t3.x;
    float2 q = side ? float2(p.z, p.y) : float2(p.x, p.y);
    float2 panel = float2(q.x / 2.6, (q.y - 0.25) / 2.4);
    float2 f = abs(frac(panel) - 0.5);
    float seam = max(smoothstep(0.492 - blur * 0.1, 0.499, f.x), smoothstep(0.490 - blur * 0.1, 0.499, f.y));
    float2 hole = (f - float2(0.36, 0.33)) * float2(2.6, 2.4);
    float holes = smoothstep(0.045 + blur, 0.03, length(hole));
    float stain = GFbm(q * float2(0.9, 0.7)) * 0.7 + GFbm(q * float2(5.0, 1.2) + 40.0) * 0.3;
    float tone = 0.62 + 0.75 * (stain - 0.35) + 0.12 * (GHash(floor(panel)) - 0.5);
    float3 concrete = float3(0.34, 0.335, 0.325) * tone * (1.0 - 0.55 * seam) * (1.0 - 0.7 * holes);

    // Işık yukarıdan gelir, köşeler ve dip karanlık kalır
    float h = (p.y - 0.25) / 4.75;
    float light = 0.10 + 0.75 * h * h + 0.18 * h;
    if (!side) light *= 0.72 + 0.5 * exp(-lane * lane * 1.6); // Tüplerin uçları duvarı aydınlatır
    float corner = side ? min(10.5 - abs(p.z), 3.0) / 3.0 : min(8.0 - abs(p.x), 3.0) / 3.0;
    light *= 0.45 + 0.55 * sqrt(saturate(corner));

    // Dipte kırmızı ışık şeridi: duvarın altından yukarı sızar
    float red = exp(-(p.y - 0.25) * 1.5);
    float3 col = concrete * (light * float3(1.0, 0.96, 0.9) + red * float3(0.85, 0.035, 0.03) * 0.55);
    col += smoothstep(0.10 + blur, 0.05, abs(p.y - 0.36)) * float3(1.6, 0.05, 0.04) / (1.0 + blur * 3.0);
    return col;
}

float GDither(float2 pixel) { return (GHash(pixel) - 0.5) * 0.004; } // Bantlaşmayı önler
