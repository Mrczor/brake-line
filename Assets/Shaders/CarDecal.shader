Shader "WrongLane/CarDecal"
{
    // Araç üstündeki yazı ve şeritler
    Properties { _MainTex ("Doku", 2D) = "white" {} _Cutoff ("Kesme", Range(0, 1)) = 0.4 }
    SubShader
    {
        Tags { "RenderType"="TransparentCutout" "Queue"="AlphaTest" }
        Offset -1, -1
        CGPROGRAM
        #pragma surface surf Lambert alphatest:_Cutoff
        sampler2D _MainTex;
        struct Input { float2 uv_MainTex; };
        void surf(Input IN, inout SurfaceOutput o)
        {
            fixed4 c = tex2D(_MainTex, IN.uv_MainTex);
            o.Albedo = c.rgb;
            o.Alpha = c.a;
        }
        ENDCG
    }
}
