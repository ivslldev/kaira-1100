using System.Collections.Generic;
using UnityEngine;
using R=UnityEngine.Random;
public partial class Midsummer {
 List<Vector3> verts=new List<Vector3>();
 List<Color32> cols=new List<Color32>();
 List<int> ids=new List<int>();
 Material forest;
 void Tri(Vector3 a,Vector3 b,Vector3 c,Color ca,Color cb,Color cc){
 int i=verts.Count;verts.Add(a);verts.Add(b);verts.Add(c);cols.Add(ca);cols.Add(cb);cols.Add(cc);ids.Add(i);ids.Add(i+1);ids.Add(i+2);}
 void Batch(string name,bool shadows=true){
 if(verts.Count==0)return;
 var obj=T(name,transform,Vector3.zero).gameObject;
 Mesh m=new Mesh();m.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;m.SetVertices(verts);m.SetColors(cols);m.SetTriangles(ids,0);m.RecalculateNormals();
 obj.AddComponent<MeshFilter>().sharedMesh=m;
 var mr=obj.AddComponent<MeshRenderer>();mr.sharedMaterial=forest;if(!shadows)mr.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
 verts.Clear();cols.Clear();ids.Clear();}
 Vector3 V(float r,float ang,float height){return new Vector3(Mathf.Cos(ang)*r,height,Mathf.Sin(ang)*r);}
 void Cone(Vector3 p,float radius,float h,int sides,Color color,float rough){
 float seed=R.value*7;
 Vector3 last=p+V(radius,seed,0);Vector3 tip=p+Vector3.up*h;
 for(int i=1;i<=sides;i++){
 Vector3 next=p+V(radius*(1+R.Range(-rough,rough)),seed+i*6.283185f/sides,R.Range(-rough,rough)*radius);
 if(i==sides)next=p+V(radius,seed,0);
 Tri(last,tip,next,color*.78f,color*1.26f,color*.78f);last=next;}}
 void Pine(float x,float z,float h,bool birch=false){
 Vector3 p=new Vector3(x,-.02f,z);
 Color green=(birch?C("869D36"):Color.Lerp(C("203C30"),C("4F642B"),R.value))*R.Range(.76f,1.14f);
 Cone(p,h*.015f,h*1.23f,7,birch?C("F4E8D5"):C("67503B"),0);
 if(birch){
 for(int k=0;k<14;k++){
 Vector3 branch=p+V(h*R.value*.14f,k*2.4f,h*R.Range(.39f,.84f));
 Cone(branch,h*R.Range(.066f,.142f),h*.188f,7,green*R.Range(.88f,1.36f),.52f);
 Cone(branch,h*.09f,-h*.117f,6,green*.75f,.29f);}
 for(int k=0;k<10;k++)Cone(p+Vector3.up*h*R.Range(.01f,.41f),h*.0154f,.132f,5,C("3A3433"),.33f);
 }else for(int k=0;k<8;k++){
 float size=h*(.149f-k*.012f);Vector3 crown=p+Vector3.up*h*(.197f+.092f*k);
 Cone(crown,size,h*(.31f-k*.014f),11,green*(.81f+k*.056f),.286f);
 if(z<85&&x<60)for(int j=0;j<8;j++){
 float a=j*.7854f+k;
 Vector3 q=crown+V(size*.85f,a,R.Range(-.4f,.3f));Cone(q,size*.37f,size*.86f,5,green,.39f);}
 }}
 void Landscape(){
 forest=new Material(Resources.Load<Shader>("Forest"));
 for(int i=0;i<1600;i++){
 float x=R.Range(-34,283f),z=R.Range(-109,368f);
 if(Mathf.Abs(x)<7||Mathf.Abs(x-178)<7||Mathf.Abs(z+52)<8||Mathf.Abs(z-248)<8|| (z>-12&&z<24&&x<24)||(x<34&&z>113&&z<151)||(x<0&&z<134&&z>0&&R.value<.8f))continue;
 Pine(x,z,R.Range(7,19f),i%9==0);
 if(verts.Count>60000)Batch("Kuusikko");}
 for(int i=0;i<288;i++){
 float x=R.Range(-278,-184f);float z=R.Range(-180,400f);
 Pine(x,z,R.Range(9,31f));}
 for(int i=0;i<36;i++)Cone(new Vector3(-241,-20,-200+i*19),83,R.Range(29,50f),14,C("445947"),.14f);
 for(int i=0;i<18;i++)Pine(R.Range(-34,-10f),R.Range(-11,36f),R.Range(6,15f),true);
 Batch("Koivut");
 for(int cell=0;cell<20;cell++){
 for(int i=0;i<4400;i++){
 float x=R.Range(-36,31f),z=R.Range(-49,252f);
 if(cell<7){x=R.Range(-28,22f);z=R.Range(-18,45f);}
 if(Mathf.Abs(x)<3.41f||(x>-7&&x<9&&z<11&&z>-6)||Mathf.Abs(z-248)<4||Mathf.Abs(z+52)<4||x>0&&z>118&&z<146)continue;
 var p=new Vector3(x,-.023f,z);
 Color top=Color.Lerp(C("79972D"),C("ECD36C"),Mathf.PerlinNoise(x*.24f,z*.24f)*1.24f)*R.Range(.74f,1.1f);
 float h=R.Range(.126f,.525f);if(Mathf.Abs(x)<4.4f)h*=.47f;
 for(int j=0;j<3;j++){
 Vector3 right=V(.064f,j*2.1f+i,0);
 Tri(p-right,p+V(.15f,j+i,h),p+right,top*.37f,top,top*.46f);}
 if(i%13==0)Cone(p+Vector3.up*h,.056f,.09f,4,i%2==0?C("AB8DE4"):C("FFF59D"),.3f);
 }Batch("Timotei",false);}
 for(int i=0;i<12000;i++){
 float x=R.Range(-3.67f,3.67f),z=R.Range(3.67f,210f);
 Vector3 p=new Vector3(x,.002f,z);
 float s=R.Range(.015f,.082f);Color col=Color.Lerp(C("8E735B"),C("DFC397"),R.value);
 Tri(p,p+new Vector3(0,.005f,s),p+new Vector3(s,0,s*.72f),col,col,col);}
 Batch("Sora",false);
 for(int j=-1;j<=8;j++){
 float z=j*31+10;
 D(transform,"644331",5,3.6f,z,.219f,7.2f);
 B(transform,Wood,5,6.89f,z,2.17f,.138f,.14f);
 for(int k=-1;k<=1;k++){
 float x=5+k*.86f;
 D(transform,Ink,x,7.04f,z,.124f,.25f);
 for(int m=0;m<8;m++){
 float a=m/8f,b=(m+1)/8f;
 float y0=7.16f-4.28f*a*(1-a),y1=7.16f-4.28f*b*(1-b);
 B(transform,Ink,x,(y0+y1)*.5f,z+(a+b)*15.5f,.027f,.029f,3.92f).localEulerAngles=new Vector3(-Mathf.Atan2(y1-y0,3.875f)*Mathf.Rad2Deg,0,0);
 }}}
 }
 void TextureFor(string id,float amount,float repeats,bool plank=false){
 var m=Mat(id);
 Texture2D tex=new Texture2D(256,256,TextureFormat.RGB24,true);var pixels=new Color32[65536];
 for(int i=0;i<pixels.Length;i++){float x=i%256,y=i/256;
 float n=Mathf.PerlinNoise(x*.053f,y*(plank?.003f:.053f))*.6f+Mathf.PerlinNoise(x*.023f,y*.023f)*.33f+R.value*.4f;
 if(plank)n+=Mathf.Sin(x*.8f+Mathf.PerlinNoise(x*.03f,y*.035f)*6)*.17f;
 pixels[i]=Color.white*(1-amount*n);}
 tex.SetPixels32(pixels);tex.Apply();tex.anisoLevel=8;m.mainTexture=tex;m.mainTextureScale=Vector2.one*repeats;}
 void Letter(Transform par,string value,float x,float y,float z,float rot,float size,string hex){
 var a=T("Kilpi",par,new Vector3(x,y,z));a.localEulerAngles=new Vector3(0,rot,0);
 TextMesh t=a.gameObject.AddComponent<TextMesh>();t.anchor=TextAnchor.MiddleCenter;t.alignment=TextAlignment.Center;t.fontSize=72;t.characterSize=size*.201f;t.text=value;t.color=C(hex);
 var mat=new Material(Resources.Load<Shader>("Print"));mat.mainTexture=t.font.material.mainTexture;t.GetComponent<Renderer>().sharedMaterial=mat;
 }
 void House(float x,float z,string color,bool shop=false){
 Wall(color,x,1.68f,z,9,3.4f,7);
 for(int j=0;j<2;j++){
 float s=j==0?-1:1;
 B(transform,"403534",x,4.1f,z+s*1.91f,9.72f,.246f,4.37f).localEulerAngles=new Vector3(22*s,0,0);
 B(transform,Cream,x,2.84f,z+s*3.54f,9.16f,.19f,.19f);
 B(transform,Cream,x+s*4.48f,1.65f,z,.26f,3.45f,7.21f);}
 B(transform,Ink,x+2,4.5f,z-.32f,.57f,2,.69f);
 for(int i=-1;i<=1;i++){
 float zz=z+i*2.25f;
 B(transform,Cream,x-4.6f,1.45f,zz,.14f,1.73f,1.67f);
 B(transform,i==0?Wood:"354B4F",x-4.69f,1.46f,zz,.08f,1.56f,1.48f);
 if(i!=0){B(transform,Cream,x-4.76f,1.42f,zz,.1f,.07f,1.54f);B(transform,Cream,x-4.76f,1.42f,zz,.1f,1.62f,.07f);}
 else{B(transform,Wood,x-4.69f,.32f,z,.08f,.75f,1.48f);B(transform,Cream,x-4.78f,1.09f,z+.48f,.12f,.11f,.23f);}}
 if(shop){B(transform,"166465",x-4.84f,3.15f,z,.26f,1.32f,7.66f);
 Letter(transform,"S A L O   •   KAUPPA",x-5,3.16f,z,90,.52f,Cream);}
 }

 void Details(){
 eye.gameObject.AddComponent<Film>();
 RenderSettings.skybox=new Material(Resources.Load<Shader>("Sky"));
 RenderSettings.sun.transform.eulerAngles=new Vector3(23,147,0);
 RenderSettings.sun.color=C("FFE0AE");RenderSettings.sun.intensity=1.21f;
 RenderSettings.fogColor=C("DACFB4");RenderSettings.fogDensity=.0053f;
 TextureFor("77843C",.56f,47);TextureFor("B79A72",.325f,8);TextureFor("8E8981",.46f,3);TextureFor(Wood,.48f,2,true);TextureFor(Rust,.37f,4,true);
 Landscape();
 House(13,-2,"DA9A46");House(14,132,"CA4C27",true);
 House(158,154,"E8BE63");House(197,56,Rust);House(28,221,"B6422A");
 B(transform,"B79A72",8,-.019f,132,14,.04f,21);
 for(int i=0;i<42;i++)B(transform,Wood,-34-i*.326f,.159f,49,.304f,.147f,2.64f);
 for(int i=0;i<12;i++)D(transform,Wood,-34-i/2*2.54f,.11f,49+(i%2==0?-1.27f:1.27f),.18f,1.12f);
 for(int i=0;i<41;i++){
 float x=-3.4f+.17f*i;
 B(transform,i%3==0?"963F23":"AA4627",x,2.01f-.143f*Mathf.Abs(x),-3.377f,.158f,4.62f-.29f*Mathf.Abs(x),.062f);
 foreach(int sign in new[]{-1,1})B(transform,i%3==0?"A64A27":"923D25",sign*3.4f,1.56f,x,.06f,3.12f,.156f);}
 for(int i=-3;i<=3;i+=2){
 B(transform,Wood,0,3.12f,i,6.85f,.186f,.155f);
 foreach(int s in new[]{-1,1})B(transform,Wood,s*3.283f,1.56f,i,.16f,3.17f,.19f);}
 B(transform,Wood,0,2.46f,-3.25f,6.92f,.137f,.119f);
 B(transform,"E4CF9C",0,1.88f,-3.201f,1.84f,.88f,.083f);
 Letter(transform,"KAIRA",0,1.996f,-3.141f,180,.36f,"A93316");
 Letter(transform,"SUOMI   •   1978",0,1.677f,-3.141f,180,.145f,Ink);
 Letter(car,"T V L - 9 4",0,.612f,1.967f,180,.064f,Ink);
 Letter(car,"T V L - 9 4",0,.612f,-1.967f,0,.064f,Ink);
 for(int k=0;k<3;k++){
 B(transform,Wood,2.814f,.55f+k*.809f,-1.61f,.724f,.083f,2.94f);
 for(int j=0;j<9;j++){
 string[] labels={"345D73","BD3118","D89524","E0D8AC"};
 float h=R.Range(.19f,.37f);float y=.598f+k*.809f+h*.5f;
 D(transform,labels[R.Range(0,4)],2.805f,y,-2.88f+j*.313f,.164f,h);
 D(transform,"A3A9AA",2.805f,y+h*.5f,-2.88f+j*.313f,.171f,.023f);
 D(transform,Cream,2.805f,y,-2.88f+j*.313f,.167f,.084f);}}
 for(int i=0;i<4;i++)D(transform,"17171A",2.482f,.124f+i*.245f,1.24f,.67f,.232f);
 for(int i=0;i<2;i++){
 D(transform,"1D5866",2.91f,.47f,2.22f+i*.695f,.61f,.94f);
 for(int j=0;j<3;j++)D(transform,"A3A9AA",2.91f,.072f+j*.411f,2.22f+i*.695f,.624f,.028f);}
 B(transform,"33383A",-3.308f,1.76f,1.45f,.076f,1.279f,2.67f);
 for(int i=0;i<11;i++){
 float z=.351f+.211f*i;
 B(transform,"A3A9AA",-3.242f,1.848f,z,.055f,.49f-i*.02f,.043f);
 B(transform,i<5?"BA3215":"47799A",-3.218f,1.67f,z,.071f,.191f,.079f);
 B(transform,"A3A9AA",-3.242f,2.1f-i*.01f,z,.059f,.058f,.136f);}
 B(transform,"A23821",-2.9f,1.037f,.534f,.452f,.23f,.481f);
 for(int i=0;i<7;i++)B(transform,"554A35",2.27f,.019f,-2.91f+i*.882f,.084f,.018f,.451f);
 var lamp=T("Loisteputki",transform,new Vector3(-.88f,2.66f,1.41f)).gameObject.AddComponent<Light>();
 lamp.type=LightType.Point;lamp.color=C("FFE6C5");lamp.intensity=1.53f;lamp.range=5.4f;
 B(transform,"FFFFF5",-.88f,2.865f,1.41f,2.4f,.076f,.156f);
 Mat("FFFFF5").EnableKeyword("_EMISSION");Mat("FFFFF5").SetColor("_EmissionColor",Color.white);
 Shade(car,0,.033f,0,2.98f,5.45f);
 Shade(transform,-2.49f,.031f,.48f,.76f,.87f);Shade(transform,-2.94f,.032f,1.5f,1.54f,3.27f);
 for(int i=0;i<16;i++){
 var stain=Shade(transform,R.Range(-2f,2.3f),.025f,R.Range(-3,3f),R.Range(.081f,.49f),R.Range(.128f,.54f));}
 Life();
 }
 Transform Shade(Transform t,float x,float y,float z,float w,float l){
 var tex=new Texture2D(64,64);
 for(int i=0;i<4096;i++){float a=(i%64-32)/32f,b=(i/64-32)/32f;tex.SetPixel(i%64,i/64,new Color(.034f,.019f,.006f,Mathf.Clamp01(1.36f-1.6f*(a*a+b*b))*.61f));}
 tex.Apply();var m=new Material(Shader.Find("Unlit/Transparent"));m.mainTexture=tex;
 var g=Shape(PrimitiveType.Quad,t,Ink,new Vector3(x,y,z),new Vector3(w,l,1));g.localEulerAngles=new Vector3(90,0,0);g.GetComponent<Renderer>().sharedMaterial=m;return g;}
}

