Shader "WrongLane/Foliage"
{
    // Yaprak kümeleri: köşe rengi iç gölgeyi, _Color mevsimi verir
    Properties
    {
        _Color ("Renk", Color) = (0.4, 0.6, 0.2, 1)
        _MainTex ("Yaprak dokusu", 2D) = "white" {}
        _Cutoff ("Kesme", Range(0, 1)) = 0.4
    }
    SubShader
    {
        Tags { "RenderType"="TransparentCutout" "Queue"="AlphaTest" }
        Cull Off
        CGPROGRAM
        #pragma surface surf Wrap alphatest:_Cutoff addshadow vertex:vert
        #pragma multi_compile_instancing
        sampler2D _MainTex;
        fixed4 _Color;
        struct Input { float2 uv_MainTex; float4 color : COLOR; float tint; };

        void vert(inout appdata_full v, out Input o)
        {
            UNITY_INITIALIZE_OUTPUT(Input, o);
            o.tint = frac(length(unity_ObjectToWorld._m01_m11_m21) * 17.3); // Her ağaç biraz farklı
            float3 p = mul(unity_ObjectToWorld, v.vertex).xyz;
            v.vertex.xyz += v.color.a * 0.03 * sin(_Time.y * 1.7 + v.vertex.y * 2.0 + v.vertex.x * 3.0);
        }

        // Yapraklarda ışık yumuşak dağılır
        half4 LightingWrap(SurfaceOutput s, half3 lightDir, half atten)
        {
            half d = saturate(dot(s.Normal, lightDir) * 0.6 + 0.4);
            #ifdef USING_DIRECTIONAL_LIGHT
            atten = lerp(0.55, 1.0, atten); // Kendi gölgesi yaprakları karartmasın
            #endif
            return half4(s.Albedo * _LightColor0.rgb * d * atten, s.Alpha);
        }

        void surf(Input IN, inout SurfaceOutput o)
        {
            fixed4 t = tex2D(_MainTex, IN.uv_MainTex);
            float3 c = _Color.rgb * lerp(float3(0.85, 0.95, 0.9), float3(1.25, 1.08, 0.75), IN.tint);
            o.Albedo = c * t.rgb * IN.color.rgb;
            o.Alpha = t.a;
        }
        ENDCG
    }
    FallBack "Transparent/Cutout/Diffuse"
}
