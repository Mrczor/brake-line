Shader "WrongLane/StudioFloor"
{
    // Garajın cilalı beton zemini. Odayı yansıtır, altındaki ters araba da arabanın yansıması gibi görünür.
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"
            #include "StudioWall.cginc"
            struct v2f { float4 pos : SV_POSITION; float3 world : TEXCOORD0; };
            v2f vert(float4 v : POSITION) { v2f o; o.pos = UnityObjectToClipPos(v); o.world = mul(unity_ObjectToWorld, v).xyz; return o; }

            float4 frag(v2f i) : SV_Target
            {
                float2 p = i.world.xz;
                clip(min(8.0 - abs(p.x), 10.5 - abs(p.y))); // Odanın dışına taşmasın
                float3 view = normalize(i.world - _WorldSpaceCameraPos);

                // Hafif dalgalı cila
                float n1 = NoiseFbm(p * 1.3), n2 = NoiseFbm(p * 1.3 + 13.7);
                float3 r = normalize(float3(view.x + (n1 - 0.5) * 0.035, -view.y, view.z + (n2 - 0.5) * 0.035));
                float fres = 0.10 + 0.75 * pow(1.0 - saturate(-view.y), 4.0);
                float3 room = Garage(i.world + float3(0.0, 0.002, 0.0), r, 0.16) * fres;

                // Lastiklerin altındaki gölge
                float2 q = max(abs(p) - float2(0.55, 1.9), 0.0);
                float shadow = 1.0 - 0.94 * exp(-dot(q, q) * 4.0);
                float3 base = float3(0.060, 0.060, 0.062) * (0.55 + 0.9 * n1) * shadow;
                float2 joint = abs(frac(p / 4.0 + 0.5) - 0.5) * 4.0;
                base *= 1.0 - 0.5 * smoothstep(0.02, 0.008, min(joint.x, joint.y));

                // Arabanın ters kopyası bu kadar görünsün
                float mirror = 0.34 * smoothstep(7.0, 3.5, length(p));
                return float4(base / (1.0 - mirror) + room * lerp(0.35, 1.0, shadow) / (1.0 - mirror) + GDither(i.pos.xy), 1.0 - mirror);
            }
            ENDCG
        }
    }
}
