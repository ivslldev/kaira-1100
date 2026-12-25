using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using U=UnityEngine.Object;
using R=UnityEngine.Random;

public partial class Midsummer:MonoBehaviour {
 [Serializable] public class Section{public string c; public float[] p;public int[] t;}
 [Serializable] public class Model{public Section[] parts;}
 public static Midsummer game;
 public Camera eye;
 public Transform car,wheel;
 Transform[] tires=new Transform[4], parts=new Transform[3];
 Vector3[] slots={new Vector3(-.782f,.316f,1.238f),new Vector3(-.481f,1.044f,1.286f),new Vector3(.048f,1.072f,1.39f)};
 string[] names={"переднее колесо","аккумулятор","воздушный фильтр"};
 public bool[] fitted=new bool[3];
 public int held=-1;
 public bool seated,running;
 float yaw,pitch,bob,speed,steering,crank,roll;
 Vector3 feet;
 string note="",hint="";
 float until;
 const string Ink="232226", Wood="89512E",Cream="F3E7C5",Rust="912D1B";
 Dictionary<string,Material> mats=new Dictionary<string,Material>();
 public Color C(string hex){ColorUtility.TryParseHtmlString("#"+hex,out Color value);return value;}
 Material Mat(string code){
 if(mats.TryGetValue(code,out Material m)) return m;
 m=new Material(Shader.Find("Standard"));m.color=C(code);m.SetFloat("_Glossiness",code=="DA5525"?.65f:.16f);
 if(code=="A3A9AA"){m.SetFloat("_Metallic",.58f);m.SetFloat("_Glossiness",.72f);}
 mats[code]=m;return m;}
 Transform T(string name,Transform parent,Vector3 p){
 Transform a=new GameObject(name).transform;a.SetParent(parent,false);a.localPosition=p;return a;}
 Transform Shape(PrimitiveType type,Transform parent,string color,Vector3 p,Vector3 scale){
 var g=GameObject.CreatePrimitive(type);Destroy(g.GetComponent<Collider>());
 g.GetComponent<Renderer>().sharedMaterial=Mat(color);
 var a=g.transform;a.SetParent(parent,false);a.localPosition=p;a.localScale=scale;return a;}
 Transform B(Transform t,string c,float x,float y,float z,float w,float h,float l,float angle=0){
 var a=Shape(PrimitiveType.Cube,t,c,new Vector3(x,y,z),new Vector3(w,h,l));
 if(angle!=0)a.localEulerAngles=new Vector3(0,angle,0);return a;}
 Transform D(Transform t,string c,float x,float y,float z,float diameter,float h){
 return Shape(PrimitiveType.Cylinder,t,c,new Vector3(x,y,z),new Vector3(diameter,h*.5f,diameter));}
 Transform Build(string id,Transform parent,Vector3 p){
 var a=T(id,parent,p);var json=Resources.Load<TextAsset>(id);
 foreach(var s in JsonUtility.FromJson<Model>(json.text).parts){
 var child=T(s.c,a,Vector3.zero);
 var mesh=new Mesh();var pts=new Vector3[s.t.Length];var tris=new int[pts.Length];
 for(int i=0;i<pts.Length;i++){int v=s.t[i]*3;pts[i]=new Vector3(s.p[v],s.p[v+1],s.p[v+2]);tris[i]=i;}
 mesh.indexFormat=IndexFormat.UInt32;mesh.vertices=pts;mesh.triangles=tris;mesh.RecalculateNormals();
 child.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
 child.gameObject.AddComponent<MeshRenderer>().sharedMaterial=Mat(s.c);
 }return a;}
 void Start(){
 game=this;R.InitState(1979);
 Application.runInBackground=true;Application.targetFrameRate=100;
 QualitySettings.shadows=ShadowQuality.All;QualitySettings.shadowDistance=100;QualitySettings.shadowResolution=ShadowResolution.VeryHigh;QualitySettings.shadowCascades=4;QualitySettings.antiAliasing=4;
 eye=T("Kuljettaja",transform,Vector3.zero).gameObject.AddComponent<Camera>();eye.tag="MainCamera";eye.nearClipPlane=.027f;eye.farClipPlane=800;eye.fieldOfView=66;
 eye.gameObject.AddComponent<AudioListener>();
 var sun=T("Kesä",transform,Vector3.zero).gameObject.AddComponent<Light>();sun.type=LightType.Directional;sun.color=C("FFE3B3");sun.intensity=1.19f;sun.transform.eulerAngles=new Vector3(27,-37,0);sun.shadows=LightShadows.Soft;sun.shadowStrength=.86f;sun.shadowBias=.022f;sun.shadowNormalBias=.21f;
 RenderSettings.sun=sun;RenderSettings.ambientMode=AmbientMode.Trilight;RenderSettings.ambientSkyColor=C("9FB7D2");RenderSettings.ambientEquatorColor=C("928B82");RenderSettings.ambientGroundColor=C("685343");
 RenderSettings.fog=true;RenderSettings.fogMode=FogMode.ExponentialSquared;RenderSettings.fogDensity=.0042f;RenderSettings.fogColor=C("D6DACC");
 car=Build("Auto",transform,Vector3.zero);
 wheel=Build("Steer",car,new Vector3(-.39f,1.034f,.22f));
 for(int i=1;i<4;i++)tires[i]=Build("Rim",car,new Vector3((i%2==0?-1:1)*.782f,.316f,i<2?1.238f:-1.238f));
 parts[0]=tires[0]=Build("Rim",transform,new Vector3(-2.47f,.313f,.49f));
 parts[1]=Build("Akku",transform,new Vector3(-2.86f,1.038f,1.25f));
 parts[2]=Build("Air",transform,new Vector3(-2.85f,1.002f,2.06f));
 World();Sounds();ResetPlayer();Lock(true);
 }
 void ResetPlayer(){feet=new Vector3(-2.19f,0,4.29f);yaw=155;pitch=17;seated=false;Look();}
 void Lock(bool active){Cursor.lockState=active?CursorLockMode.Locked:CursorLockMode.None;Cursor.visible=!active;}
 void Look(){
 var cam=eye.transform;
 if(seated){cam.position=car.TransformPoint(-.39f,1.37f,-.197f);cam.rotation=car.rotation*Quaternion.Euler(pitch+Mathf.Sin(Time.time*55)*(running?.056f:0),yaw,-steering*speed*.12f);}
 else {cam.position=feet+Vector3.up*(1.61f+Mathf.Sin(bob)*.026f);cam.rotation=Quaternion.Euler(pitch,yaw,0);}
 }
 public void Say(string text,float duration=2.7f){note=text;until=Time.time+duration;}
 bool Aim(Vector3 p,float radius,float distance=2.55f){
 Vector3 v=p-eye.transform.position;float d=Vector3.Dot(eye.transform.forward,v);
 return d>0&&v.magnitude<distance&&(v-eye.transform.forward*d).magnitude<radius;}
 Vector3 Slot(int i)=>car.TransformPoint(slots[i]);
 void Drop(){
 if(held<0)return;var a=parts[held];a.SetParent(transform,true);
 a.position=feet+Quaternion.Euler(0,yaw,0)*Vector3.forward*.72f+Vector3.up*(held==0?.314f:held==1?.11f:.08f);a.rotation=Quaternion.identity;held=-1;}
 public void Act(bool use,bool enter,bool ignition){
 hint="";
 if(seated){
 hint=running?"W S  газ / тормоз    A D  руль    ПРОБЕЛ  ручник    F  выйти":"I  зажигание      F  выйти";
 if(enter){if(Mathf.Abs(speed)>1){Say("Сначала остановись");return;}
 seated=false;feet=car.TransformPoint(-1.56f,0,0);yaw=car.eulerAngles.y+88;pitch=14;speed=0;Look();return;}
 if(ignition&&crank<=0){
 if(running){running=false;Click(72,.25f);return;}
 if(!fitted[1]){Say("Тишина. Нужен аккумулятор");Click(190,.07f);return;}
 crank=1.17f;Click(96,.54f);}
 return;}
 if(held>=0){
 bool close=Aim(Slot(held),held==0?.64f:.54f,2.68f);
 hint=close?"E  установить "+names[held]:"Неси "+names[held]+(held==0?" к пустой ступице":" к двигателю")+"     Q  положить";
 if(close&&use){var a=parts[held];a.SetParent(car,false);a.localPosition=slots[held];a.localRotation=Quaternion.identity;fitted[held]=true;held=-1;Click(560,.18f);Say("Закреплено",1.2f);}
 return;}
 int target=-1;float best=1f;
 for(int i=0;i<3;i++)if(!fitted[i]&&Aim(parts[i].position,i==0?.48f:.355f)){
 float dist=Vector3.Angle(eye.transform.forward,parts[i].position-eye.transform.position);
 if(target<0||dist<best){best=dist;target=i;}}
 if(target>=0){hint="E  взять "+names[target];if(use){held=target;var a=parts[held];a.SetParent(eye.transform,false);a.localPosition=new Vector3(.306f,-.244f,.655f);a.localEulerAngles=new Vector3(5,held==0?46:-15,0);Click(263,.105f);}return;}
 if(Extra(use))return;
 if(Vector3.Distance(feet,car.position)<2.84f){
 hint="F  за руль";if(enter){seated=true;yaw=0;pitch=8;Look();Click(102,.28f);}
 }else hint="WASD  идти     SHIFT  бег     Наведи точку на деталь и нажми E";
 }
 public void Move(Vector3 axes,float dt){
 if(crank>0){crank-=dt;if(crank<=0){running=fitted[2]&&fitted[1];if(!running)Say("Глохнет. Проверь воздушный фильтр");else Say("Работает! Магазин прямо по дороге",4);}}
 if(!seated){
 var walk=Quaternion.Euler(0,yaw,0)*Vector3.ClampMagnitude(axes,1)*(Input.GetKey(KeyCode.LeftShift)&&hunger<95?5.9f:3.34f)*dt;
 Vector3 np=feet+walk;
 if(Free(np,false))feet=np;
 else if(Free(feet+Vector3.right*walk.x,false))feet.x+=walk.x;
 else if(Free(feet+Vector3.forward*walk.z,false))feet.z+=walk.z;
 bob+=walk.magnitude*2.95f;
 }else{
 steering=Mathf.MoveTowards(steering,axes.x,dt*3.6f);
 float gas=axes.z;
 if(running&&gas!=0&&!fitted[0])Say("Переднее колесо ещё в гараже!");
 float limit=Road(car.position)?24:8;
 bool brake=Input.GetKey(KeyCode.Space);
 float desired=running&&fitted[0]&&!brake?(gas>=0?limit:-6)*Mathf.Abs(gas):0;
 speed=Mathf.MoveTowards(speed,desired,dt*(brake?15:gas==0?2.9f:gas*speed<0?10:5.4f));
 car.Rotate(0,steering*Mathf.Clamp(speed*10,-69,69)*dt,0);
 var np=car.position+car.forward*(speed*dt);
 if(Free(np,true))car.position=np;else{if(Mathf.Abs(speed)>3)Click(62,.21f);speed=0;}
 roll+=speed*dt*182;
 for(int i=0;i<4;i++)if(i!=0||fitted[0])tires[i].localRotation=Quaternion.Euler(roll,i<2?steering*26:0,0);
 wheel.localRotation=Quaternion.Euler(0,0,-steering*112);
 }
 AudioTick();Tick(dt);
 }
 void Update(){
 if(Input.GetKeyDown(KeyCode.Escape))Lock(false);
 if(Input.GetMouseButtonDown(0))Lock(true);
 if(Input.GetKeyDown(KeyCode.Home)){Drop();for(int k=0;k<3;k++)if(!fitted[k])parts[k].position=k==0?new Vector3(-2.47f,.313f,.49f):k==1?new Vector3(-2.86f,1.038f,1.25f):new Vector3(-2.85f,1.002f,2.06f);car.SetPositionAndRotation(Vector3.zero,Quaternion.identity);speed=0;ResetPlayer();}
 if(Input.GetKeyDown(KeyCode.F9))UnityEngine.SceneManagement.SceneManager.LoadScene(0);
 if(Cursor.lockState==CursorLockMode.Locked){
 yaw+=Input.GetAxisRaw("Mouse X")*2.26f;pitch=Mathf.Clamp(pitch-Input.GetAxisRaw("Mouse Y")*2.26f,-82,81);if(seated)yaw=Mathf.Clamp(yaw,-135,135);}
 if(Input.GetKeyDown(KeyCode.Q))Drop();
 Move(new Vector3(Input.GetAxisRaw("Horizontal"),0,Input.GetAxisRaw("Vertical")),Mathf.Min(.05f,Time.deltaTime));Look();
 Act(Input.GetKeyDown(KeyCode.E),Input.GetKeyDown(KeyCode.F),Input.GetKeyDown(KeyCode.I));
 }
 AudioSource engine,fx;
 void Sounds(){
 engine=car.gameObject.AddComponent<AudioSource>();fx=eye.gameObject.AddComponent<AudioSource>();
 float[] a=new float[44100];float lp=0;
 for(int i=0;i<a.Length;i++){float t=i/44100f*6.283185f;lp=.82f*lp+.18f*R.Range(-1f,1f);
 a[i]=.29f*Mathf.Sin(t*51+.4f*Mathf.Sin(t*13))+.16f*Mathf.Sin(t*102)+.08f*Mathf.Sin(t*153)+.048f*Mathf.Sin(t*217)+lp*.38f*(1+Mathf.Sin(t*51));}
 engine.clip=AudioClip.Create("KAIRA 1100",a.Length,1,44100,false);engine.clip.SetData(a,0);engine.loop=true;engine.volume=0;engine.Play();}
 void AudioTick(){engine.volume=running?(seated?.48f:.28f):crank>0?.52f:0;engine.pitch=running?.72f+Mathf.Repeat(Mathf.Abs(speed),8)*.195f:.42f+.1f*Mathf.Sin(Time.time*31);}
 void Click(float freq,float length){
 float[] a=new float[(int)(22050*length)];for(int i=0;i<a.Length;i++){float t=i/22050f;a[i]=(.43f*Mathf.Sin(t*6.28f*freq)+.3f*R.Range(-1f,1f))*Mathf.Exp(-4*t/length);}
 var clip=AudioClip.Create("tool",a.Length,1,22050,false);clip.SetData(a,0);fx.PlayOneShot(clip);Destroy(clip,length+.2f);}
 void Label(float x,float y,float w,float h,string s,int size,TextAnchor align,Color c){
 var st=new GUIStyle(GUI.skin.label);st.alignment=align;st.fontSize=size;st.normal.textColor=new Color(0,0,0,.84f);GUI.Label(new Rect(x+1,y+2,w,h),s,st);st.normal.textColor=c;GUI.Label(new Rect(x,y,w,h),s,st);}
 void OnGUI(){
 if(eye==null)return;
 float scale=Mathf.Min(Screen.height/720f,Screen.width/1100f);GUI.matrix=Matrix4x4.Scale(Vector3.one*scale);
 float w=Screen.width/scale,h=Screen.height/scale;
 Color gold=C("FFCC68");
 if(!seated){
 Label(29,18,600,32,"KAIRA    /    1100 S",21,TextAnchor.MiddleLeft,gold);
 for(int i=0;i<3;i++)Label(29,54+i*23,400,25,(fitted[i]?"+  ":"·  ")+names[i],17,TextAnchor.MiddleLeft,fitted[i]?C("ADE6AE"):Color.white);
 Label(w/2-20,h/2-22,40,40,"•",22,TextAnchor.MiddleCenter,Color.white);
 if(held>=0){var v=eye.WorldToScreenPoint(Slot(held));if(v.z>0){float tx=v.x/scale,ty=h-v.y/scale;GUI.color=gold;GUI.DrawTexture(new Rect(tx-13,ty-1,26,3),Texture2D.whiteTexture);GUI.DrawTexture(new Rect(tx-1,ty-13,3,26),Texture2D.whiteTexture);GUI.color=Color.white;}}
 }else Label(w-300,h-111,270,60,Mathf.RoundToInt(Mathf.Abs(speed)*3.6f)+" км/ч",32,TextAnchor.MiddleRight,Color.white);
 Label(0,h-61,w,41,hint,20,TextAnchor.MiddleCenter,Color.white);
 if(Time.time<until)Label(0,h-123,w,46,note,24,TextAnchor.MiddleCenter,gold);
 HUD(w,h);
 }
}


