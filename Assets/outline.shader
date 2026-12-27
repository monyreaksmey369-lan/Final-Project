Shader "Custom/Outline"
{
    Properties
    {
        _Color ("Outline Color", Color) = (1, 0.9, 0.6, 0.5)
        _Thickness ("Thickness", Range(0.0, 0.05)) = 0.008
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }

        Cull Front                        // draw only the outer shell = the outline
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha   // lets the color's alpha make it faint

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            float4 _Color;
            float _Thickness;

            struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; };
            struct v2f     { float4 pos : SV_POSITION; };

            v2f vert(appdata v)
            {
                v2f o;
                float3 pos = v.vertex.xyz + v.normal * _Thickness;
                o.pos = UnityObjectToClipPos(float4(pos, 1.0));
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                return _Color;
            }
            ENDCG
        }
    }
}