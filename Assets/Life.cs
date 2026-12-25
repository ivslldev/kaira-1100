using UnityEngine;
using R=UnityEngine.Random;
public partial class Midsummer {
 Transform inner,roof,moose,needle,tach,sausage;
 Transform[] legs=new Transform[4];
 float money=35,hunger=20,walkTime,spill,clock,beep;
 int food;
 bool met,paid,delivered;
 AudioSource radio,horn;
 Vector3 till=new Vector3(7.65f,1.17f,132);
 Vector3 cabin=new Vector3(8.05f,1.1f,-2);
 void Life(){
 roof=Build("Roof",car,Vector3.zero);
 needle=T("kmh",car,new Vector3(-.476f,1.061f,.411f));
 tach=T("rpm",car,new Vector3(-.30f,1.061f,.411f));
 foreach(var n in new[]{needle,tach}){B(n,"FF5B23",0,.024f,0,.005f,.056f,.006f);B(n,Cream,0,0,0,.013f,.013f,.012f);}
  inner=T("Headliner",car,Vector3.zero);
 B(inner,"41372F",0,1.774f,-.271f,1.64f,.105f,1.705f);
 B(inner,Ink,0,1.724f,.549f,1.558f,.062f,.081f);
 for(int s=-1;s<=1;s+=2){
 B(inner,"DA5525",s*.72f,1.607f,.597f,.077f,.07f,.316f).localEulerAngles=new Vector3(58,0,0);
 B(inner,Ink,s*.739f,1.607f,-.48f,.056f,.296f,.08f);}
 B(inner,Ink,.012f,1.656f,.53f,.044f,.156f,.04f);
 B(inner,Ink,.012f,1.588f,.51f,.285f,.094f,.054f);
 B(inner,"709299",.012f,1.588f,.48f,.26f,.073f,.014f);
 
 Letter(car,"KAIRA",.372f,.97f,.512f,0,.038f,Cream);
 for(int j=0;j<4;j++)B(car,Ink,.392f,.995f+j*.014f,.499f,.161f,.006f,.018f);
 for(int i=-1;i<=1;i++)B(car,"F5DD8A",i*.014f,.989f,.468f,.004f,.027f,.005f);
 for(int i=0;i<2;i++){
 B(car,Ink,-.406f+i*.697f,1.083f,.925f,.552f,.014f,.02f).localEulerAngles=new Vector3(0,0,4);
 B(car,Ink,-.22f+i*.697f,1.061f,.939f,.24f,.016f,.02f).localEulerAngles=new Vector3(0,0,-8);}
 for(int j=0;j<2;j++){
 float z=12+112*j;
 D(transform,Wood,3.96f,1.16f,z,.14f,2.34f);
 B(transform,"155381",3.96f,1.988f,z,3.24f,.784f,.125f);
 Letter(transform,j==0?"SALO   120 m":"KAUPPA   >",3.96f,1.99f,z-.072f,0,.386f,Cream);}
 Wall(Wood,7.76f,.5f,132,1.13f,1,3);
 B(transform,"E7CE88",7.66f,1.012f,132,1.33f,.064f,3.1f);
 B(transform,"CC3723",7.81f,2.48f,132,2.7f,.168f,4.17f);
 for(int i=0;i<8;i++)B(transform,Cream,7.81f,2.49f,130.143f+i*.522f,2.72f,.183f,.257f);
 for(int i=0;i<6;i++){
 D(transform,"659146",7.57f,1.201f,130.74f+.197f*i,.109f,.314f);
 D(transform,Cream,7.57f,1.214f,130.74f+.197f*i,.117f,.106f);}
 for(int i=0;i<4;i++)B(transform,"B94521",7.57f,1.11f,132.35f+i*.23f,.427f,.123f,.134f);
 B(transform,"E5D6B9",7.04f,.606f,132,.082f,.577f,1.94f);
 Letter(transform,"MAKKARA   5 mk",6.98f,.608f,132,90,.153f,Ink);
 var seller=T("Aino",transform,new Vector3(8.58f,0,132));
 B(seller,"4D7767",0,1.14f,0,.367f,.781f,.582f);
 B(seller,"E5A573",0,1.763f,0,.357f,.43f,.346f);
 B(seller,"99522E",0,1.99f,0,.408f,.173f,.433f);
 B(seller,"CA784D",-.198f,1.746f,0,.114f,.078f,.074f);
 B(seller,Ink,-.19f,1.81f,0,.043f,.081f,.356f);
 for(int s=-1;s<=1;s+=2)B(seller,"EAB581",-.138f,1.28f,s*.38f,.457f,.166f,.158f);
 moose=T("Paavo",transform,new Vector3(-6,0,89));
 string fur="5C3725";
 B(moose,fur,0,1.31f,0,1.91f,.87f,.735f);
 B(moose,fur,.813f,1.88f,0,.51f,1.19f,.451f).localEulerAngles=new Vector3(0,0,-32);
 B(moose,fur,1.399f,2.21f,0,.907f,.463f,.468f);
 B(moose,Ink,1.813f,2.093f,0,.261f,.247f,.482f);
 for(int i=0;i<4;i++){
 int sign=i%2==0?1:-1;
 legs[i]=T("Hoof",moose,new Vector3(i<2?-.71f:.69f,1.12f,sign*.271f));
 B(legs[i],fur,0,-.551f,0,.14f,1.114f,.16f);
 B(legs[i],Ink,0,-1.048f,0,.174f,.162f,.193f);
 B(moose,Cream,1.12f,2.54f,.492f*sign,.111f,.135f,.92f).localEulerAngles=new Vector3(-sign*29,0,0);
 B(moose,Ink,1.395f,2.31f,sign*.229f,.085f,.076f,.053f);
 B(moose,Cream,1.12f,2.56f+i*.104f,.362f*sign+i*.15f*sign,.064f,.37f,.067f);}
 moose.localScale=Vector3.one*1.05f;
 sausage=T("Makkara",car,new Vector3(.166f,1.115f,.654f));
 B(sausage,"AE3B16",0,0,0,.351f,.098f,.096f,-21);
 B(sausage,Cream,0,0,0,.135f,.104f,.102f,-21);
 sausage.gameObject.SetActive(false);
 Soundscape();
 }
 bool Extra(bool use){
 if(Vector3.Distance(eye.transform.position,till)<3.16f){
 hint="E  купить колбасу за 5 мк     G  съесть";
 if(use){if(money<5){Say("Айно больше не даёт в долг");return true;}
 money-=5;food++;paid=true;sausage.gameObject.SetActive(true);Say("Айно просит отвезти одну колбасу домой к маме",4);Click(810,.21f);}
 return true;}
 if(Vector3.Distance(eye.transform.position,cabin)<2.71f){
 hint="E  постучать в дверь";
 if(use){if(food>0&&paid&&!delivered){delivered=true;money+=25;food--;Say("Мама забрала колбасу. Тебе 25 марок за доставку!",5);Click(940,.23f);}
 else Say("Записка на двери. Купи колбасу у Айно в лавке у озера.");}
 return true;}
 if(Vector3.Distance(feet,new Vector3(-35,0,49))<2.85f){
 hint="E  умыться в озере";if(use){spill=0;Say("Вода ледяная. Комаров стало вдвое больше.");Click(360,.4f);}return true;}
 return false;}
 void Tick(float dt){
 roof.gameObject.SetActive(!seated);inner.gameObject.SetActive(seated);
 eye.fieldOfView=Mathf.Lerp(eye.fieldOfView,seated?73+Mathf.Abs(speed)*.23f:66,dt*6);
 needle.localEulerAngles=new Vector3(0,0,132-Mathf.Abs(speed)*8.18f);
 tach.localEulerAngles=new Vector3(0,0,132-(running?engine.pitch*93:0));
 clock+=dt;hunger=Mathf.Min(100,hunger+dt*.294f);
 if(Input.GetKeyDown(KeyCode.G)&&food>0){food--;hunger=Mathf.Max(0,hunger-38);Click(270,.32f);Say("Колбаса с горчицей. На рубашке тоже.");}
 sausage.gameObject.SetActive(food>0);
 if(Input.GetKeyDown(KeyCode.R)&&seated)radio.mute=!radio.mute;
 horn.volume=seated&&Input.GetKey(KeyCode.H)?.28f:0;
 if(seated&&car.position.z>53&&!met&&Mathf.Abs(car.position.x)<8){
 met=true;Say("Лось на дороге! H  сигнал    ПРОБЕЛ  тормоз",3.5f);}
 if(met&&moose.position.x<15){
 float step=moose.position.x<-.5f?3.75f:walkTime>6?2.65f:0;
 if(horn.volume>0)walkTime=7;
 walkTime+=dt;moose.position+=Vector3.right*step*dt;
 for(int i=0;i<4;i++)legs[i].localEulerAngles=new Vector3(0,0,step>0?Mathf.Sin(clock*12)*(i==0||i==3?28:-28):0);
 if(Vector3.Distance(car.position,moose.position)<3.05f&&Mathf.Abs(speed)>1.25f&&spill<=0){
 speed=0;running=false;spill=5;walkTime=7;Click(48,.42f);Say("Заглохли. Лось цел. Кофе на коленях.  I  завести",4.5f);}
 }
 spill=Mathf.Max(0,spill-dt);
 if(Input.GetKeyDown(KeyCode.M))map=!map;
 if(!seated&&Input.GetAxisRaw("Vertical")!=0){beep-=dt;if(beep<0){Click(64,.094f);beep=Input.GetKey(KeyCode.LeftShift)?.298f:.441f;}}
 }
 bool map;
 void HUD(float w,float h){
 Label(w-448,18,420,32,"18:"+((int)(12+clock/45)%60).ToString("00")+"     /     "+money+" mk     /     M  карта",18,TextAnchor.MiddleRight,C("FFF3D9"));
 if(food>0)Label(w-448,51,420,24,"Колбаса × "+food+"     G  съесть",16,TextAnchor.MiddleRight,Color.white);
 if(!seated)Label(26,h-98,330,35,"Голод  "+(int)hunger+"%     /     F9  новая игра",16,TextAnchor.MiddleLeft,C("FFF3D9"));if(seated)Label(25,h-98,385,38,"H  сигнал     R  радио     I  зажигание",16,TextAnchor.MiddleLeft,C("FFCF89"));
 if(!map)return;
 float x=w*.5f-201,y=h*.5f-265;
 GUI.color=C("EFE4BF");GUI.DrawTexture(new Rect(x,y,402,530),Texture2D.whiteTexture);
 GUI.color=C("73ACBD");GUI.DrawTexture(new Rect(x,y,68,530),Texture2D.whiteTexture);
 GUI.color=C("AE7748");
 foreach(int a in new[]{0,224})GUI.DrawTexture(new Rect(x+96+a,y+86,6,382),Texture2D.whiteTexture);
 foreach(int a in new[]{0,376})GUI.DrawTexture(new Rect(x+96,y+86+a,228,6),Texture2D.whiteTexture);
 GUI.color=Color.white;
 void Mark(string s,float px,float py){GUI.color=C(Ink);GUI.Label(new Rect(x+px,y+py,290,32),"<b>"+s+"</b>");GUI.color=Color.white;}
 Mark("SALO   /   KESÄ 1994",92,21);Mark("МАГАЗИН   •   5 mk",110,224);Mark("ДОМ   /   ГАРАЖ",111,390);Mark("ПИРС",49,325);
 Vector3 p=seated?car.position:feet;
 GUI.color=C("B82313");GUI.DrawTexture(new Rect(x+93+p.x*1.26f,y+394-p.z*1.253f,13,13),Texture2D.whiteTexture);GUI.color=Color.white;
 Mark("M  закрыть    HOME  вернуться в гараж",80,484);}

 AudioSource Loop(string id,float[] a,float gain){
 var src=eye.gameObject.AddComponent<AudioSource>();src.clip=AudioClip.Create(id,a.Length,1,22050,false);src.clip.SetData(a,0);src.loop=true;src.volume=gain;src.Play();return src;}
 void Soundscape(){
 var a=new float[22050*12];float low=0;
 for(int i=0;i<a.Length;i++){float t=i/22050f;
 low=.967f*low+.033f*R.Range(-1f,1f);a[i]=low*(.37f+.18f*Mathf.Sin(1.57f*t));
 float f=Mathf.Repeat(t,3);float u=Mathf.Repeat(f,.247f);
 if(f<.74f)a[i]+=.051f*Mathf.Sin(u*(14500+3400*u+880*Mathf.Floor(t/3)))*Mathf.Pow(Mathf.Sin(u/.247f*Mathf.PI),4);
 }Loop("Järvi",a,.514f);
 var b=new float[22050];for(int i=0;i<b.Length;i++)b[i]=Mathf.Sin(i/22050f*6.283185f*385)*.46f+Mathf.Sin(i/22050f*6.283185f*482)*.27f;
 horn=Loop("Torvi",b,0);
 int[] melody={9,12,16,14,12,7,9,4,5,9,12,11,7,4,5,7,9,12,16,19,17,16,12,9,5,4,2,4,7,11,9,9};
 float[] tune=new float[22050*8];for(int i=0;i<tune.Length;i++){
 float t=i/22050f;int note=(int)(t*4);float phase=2*Mathf.PI*(t%.25f)*220*Mathf.Pow(2,melody[note]/12f);
 tune[i]=(.21f*Mathf.Sin(phase)+.083f*Mathf.Sin(phase*2)+.048f*Mathf.Sin(phase*3))*Mathf.Exp(-5*(t%.25f))+.15f*Mathf.Sin(phase*.25f)+.19f*R.Range(-1f,1f)*Mathf.Exp(-49*(t%.25f));}
 radio=Loop("Salo FM",tune,.37f);radio.mute=true;
 }
}

