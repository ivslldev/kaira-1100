Shader "Lake/Print"{
Properties{_MainTex("Font",2D)="white"{}}
SubShader{
 Tags{"Queue"="Transparent" "RenderType"="Transparent"}
 Lighting Off ZWrite Off ZTest LEqual Blend SrcAlpha OneMinusSrcAlpha
 Pass{
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex;
 struct v{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float4 c:COLOR;};
 v vert(appdata_full i){v o;o.pos=UnityObjectToClipPos(i.vertex);o.uv=i.texcoord;o.c=i.color;return o;}
 float4 frag(v i):SV_Target{return float4(i.c.rgb,i.c.a*tex2D(_MainTex,i.uv).a);}
 ENDCG
 }
}
}
