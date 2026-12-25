Shader "Lake/Film"{
Properties{_MainTex("Image",2D)="white"{}}
SubShader{ Cull Off ZWrite Off ZTest Always Pass{
CGPROGRAM
#pragma vertex vert_img
#pragma fragment frag
#include "UnityCG.cginc"
sampler2D _MainTex;
float4 _Sun;
float4 frag(v2f_img i):SV_Target{
 float2 uv=i.uv;float3 col=tex2D(_MainTex,uv).rgb;
 float2 offset=uv-.5;
 float3 glow=0;
 for(int k=0;k<10;k++){
  float2 s=float2(sin(k*2.4),cos(k*2.4))*(k+.5)*float2(.0018,.003);
  glow+=max(0,tex2D(_MainTex,uv+s).rgb-.7);
 }
 col+=.043*glow;
 float2 coord=uv;
 #if UNITY_UV_STARTS_AT_TOP
 if(_ProjectionParams.x<0)coord.y=1-coord.y;
 #endif
 float2 diff=(coord-_Sun.xy)*float2(1.8,1);
 col+=float3(1,.64,.26)*.095*_Sun.z/(.52+dot(diff,diff)*4);
 col=(col-.38)*1.12+.38;
 col=lerp(dot(col,float3(.3,.58,.12)),col,1.08);
 col=col*float3(1.034,1.006,.967)+float3(.008,.014,.033);
 col*=1-.46*dot(offset,offset);
 col+=(frac(52.982*frac(dot(i.pos.xy,float2(.06711,.005837))))-.5)*.019;
 return float4(col,1);}
ENDCG
}}}
