Shader "Lake/Grove"{
SubShader{
 Tags{"RenderType"="Opaque"}
 Cull Off
 CGPROGRAM
 #pragma surface surf Lambert vertex:vert addshadow
 struct Input{float4 color:COLOR;};
 void vert(inout appdata_full v){
 v.vertex.x+=.038*v.color.a*sin(_Time.y*1.76+v.vertex.z*.54+v.vertex.x*.3+v.vertex.y);
 }
 void surf(Input i,inout SurfaceOutput o){o.Albedo=i.color.rgb;o.Emission=i.color.rgb*.22; o.Alpha=1;}
 ENDCG
}
Fallback "Diffuse"}
