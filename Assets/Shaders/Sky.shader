Shader "WrongLane/Sky"
{
    // Renkleri DayNight.cs global olarak veriyor
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            fixed4 _WLSkyTop, _WLHorizon;
            float _WLNight;

            struct v2f { float4 pos : SV_POSITION; float3 dir : TEXCOORD0; };
            v2f vert(appdata_base v) { v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.dir = v.vertex.xyz; return o; }

            float hash(float2 p) { return frac(sin(dot(p, float2(12.9898, 78.233))) * 43758.5453); }

            float noise(float2 p)
            {
                float2 i = floor(p), f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(hash(i), hash(i + float2(1, 0)), f.x), lerp(hash(i + float2(0, 1)), hash(i + float2(1, 1)), f.x), f.y);
            }

            float fbm(float2 p)
            {
                float v = 0.0, a = 0.5;
                for (int k = 0; k < 5; k++) { v += a * noise(p); p = p * 2.03 + 17.1; a *= 0.5; }
                return v;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float3 d = normalize(i.dir);
                float3 col = lerp(_WLHorizon.rgb, _WLSkyTop.rgb, pow(saturate(d.y * 4.0), 0.6));
                float angle = atan2(d.x, d.z);

                // Yıldızlar
                float2 sp = float2(angle, d.y) * 90.0;
                float s = hash(floor(sp));
                float star = step(0.985, s) * smoothstep(0.25, 0.0, length(frac(sp) - 0.5));
                col += star * _WLNight * saturate(d.y * 8.0) * 0.9;

                // Güneş / ay
                float disc = smoothstep(0.024, 0.0225, length(float2(angle - 0.07, d.y - 0.125)));
                col = lerp(col, lerp(float3(1.0, 0.9, 0.65), float3(0.85, 0.88, 1.0), _WLNight), disc * 0.95);

                // Güneşin çevresindeki parıltı
                float glow = exp(-length(float2(angle - 0.07, (d.y - 0.125) * 1.2)) * 7.0);
                col += glow * lerp(float3(1.0, 0.75, 0.45) * 0.45, float3(0.35, 0.45, 0.8) * 0.12, _WLNight);

                // Bulutlar: ufka doğru sıkışır, güneşe bakan yanı aydınlık
                if (d.y > 0.02)
                {
                    float2 cp = d.xz / (d.y + 0.12) * 1.3 + float2(_Time.y * 0.004, 0.0);
                    float density = fbm(cp);
                    float cloud = smoothstep(0.5, 0.78, density) * smoothstep(0.02, 0.12, d.y);
                    float shade = saturate((density - fbm(cp + float2(0.0, 0.12))) * 3.0 + 0.6);
                    float3 cloudCol = lerp(_WLHorizon.rgb * 0.75, _WLHorizon.rgb * 0.5 + lerp(0.55, 0.03, _WLNight), shade);
                    col = lerp(col, cloudCol, cloud * 0.85);
                }

                // Şehir silueti: iki sıra bina
                for (int k = 0; k < 2; k++)
                {
                    float w = k == 0 ? 62.0 : 40.0;
                    float x = angle * w;
                    float h = (k == 0 ? 0.020 : 0.010) + hash(float2(floor(x), k + 3.0)) * (k == 0 ? 0.035 : 0.022);
                    float b = step(d.y, h);
                    float3 body = lerp(_WLHorizon.rgb, _WLSkyTop.rgb * 0.45, k == 0 ? 0.45 : 0.8);
                    float2 wp = float2(x * 4.0, d.y * 230.0);
                    float2 wf = frac(wp);
                    float lit = step(0.72, hash(floor(wp) + k * 17.0)) * step(0.35, wf.x) * step(0.4, wf.y);
                    body += lit * _WLNight * float3(1.0, 0.72, 0.35) * (k == 0 ? 0.18 : 0.4);
                    col = lerp(col, body, b);
                }
                return fixed4(col, 1);
            }
            ENDCG
        }
    }
}
