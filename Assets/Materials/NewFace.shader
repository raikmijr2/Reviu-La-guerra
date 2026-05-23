Shader "Custom/NewFace"
{
    Properties {
        _Color ("Main Color", Color) = (1,1,1,1)
        _MainTex ("Base (RGB) Trans (A)", 2D) = "white" {}
        _BumpMap ("Normal Map", 2D) = "bump" {}
        _MetallicGlossMap("Metallic", 2D) = "white" {}
        _Glossiness ("Smoothness", Range(0,1)) = 0.5
        _Metallic ("Metallic", Range(0,1)) = 0.0
        _Cutoff ("Alpha Cutoff", Range(0,1)) = 0.5
    }

    SubShader {
        Tags {"Queue"="AlphaTest" "IgnoreProjector"="True" "RenderType"="TransparentCutout"}
        LOD 200
        
        // ESTA ES LA MAGIA:
        Cull Off 

        CGPROGRAM
        #pragma target 3.0
        #pragma surface surf Standard addshadow fullforwardshadows alphatest:_Cutoff

        sampler2D _MainTex;
        sampler2D _BumpMap;
        sampler2D _MetallicGlossMap;
        half _Glossiness;
        half _Metallic;
        fixed4 _Color;

        struct Input {
            float2 uv_MainTex;
            float2 uv_BumpMap;
        };

        void surf (Input IN, inout SurfaceOutputStandard o) {
            fixed4 c = tex2D(_MainTex, IN.uv_MainTex) * _Color;
            o.Albedo = c.rgb;
            
            // Mapas de metalicidad y suavidad
            fixed4 m = tex2D(_MetallicGlossMap, IN.uv_MainTex);
            o.Metallic = m.r * _Metallic;
            o.Smoothness = m.a * _Glossiness;
            
            // Mapa de normales
            o.Normal = UnpackNormal(tex2D(_BumpMap, IN.uv_BumpMap));
            
            o.Alpha = c.a;
        }
        ENDCG
    }
    Fallback "Diffuse"
}