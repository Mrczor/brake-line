// Hazır gürültü dokusu (DayNight.cs verir). Dört kanalda giderek sıklaşan dört katman var,
// bu yüzden bulut ve beton deseni tek okumayla çıkar. Doku 32 birimde bir tekrarlar.
#ifndef WL_NOISE
#define WL_NOISE
sampler2D _WLNoise;
static const float4 NoiseWeights = float4(0.52, 0.26, 0.14, 0.08);

float NoiseFbm(float2 p) { return dot(tex2D(_WLNoise, p / 32.0), NoiseWeights); }

// Köşelerde çizgi oluşmasın diye hep en ince seviyeyi okur
float4 NoiseSharp(float2 p) { return tex2Dlod(_WLNoise, float4(p / 32.0, 0.0, 0.0)); }
#endif
