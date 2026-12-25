Shader "Lake/Summer" {
SubShader { Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
Cull Off ZWrite Off
Pass {
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
struct v2f { float4 pos:SV_POSITION; float3 ray:TEXCOORD0; };
v2f vert(float4 p:POSITION){v2f o;o.pos=UnityObjectToClipPos(p);o.ray=p.xyz;return o;}
float hash(float2 p){float3 p3=frac(p.xyx*.1031);p3+=dot(p3,p3.yzx+33.33);return frac((p3.x+p3.y)*p3.z);}
float noise(float2 p){float2 k=floor(p),u=frac(p);u=u*u*(3-2*u);return lerp(lerp(hash(k),hash(k+float2(1,0)),u.x),lerp(hash(k+float2(0,1)),hash(k+1),u.x),u.y);}
float4 frag(v2f i):SV_Target{
 float3 d=normalize(i.ray);
 float sun=saturate(dot(d,normalize(float3(-.50,.39,.78))));
 float3 col=lerp(float3(1,.883,.706),float3(.169,.484,.763),pow(saturate(d.y*1.36),.53));
 float2 p=d.xz/(max(0,d.y)+.06)*1.9+_Time.y*.006;
 float n=noise(p)*.5+noise(p*2.19)*.24+noise(p*4.34)*.14+noise(p*8.9)*.08+noise(p*17.7)*.04;
 col=lerp(col,lerp(float3(1,.966,.889),float3(.731,.767,.81),saturate((n-.59)*5)),smoothstep(.502,.676,n)*smoothstep(.01,.17,d.y)*.88);
 col+=float3(1,.726,.35)*(.26*pow(sun,6)+.33*pow(sun,85)+.72*pow(sun,620)+1.8*smoothstep(.99977,.99987,sun));
 return float4(col,1);}
ENDCG
}
}
}
