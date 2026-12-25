using UnityEngine;
using System.Collections.Generic;
using R=UnityEngine.Random;
public partial class Midsummer{
 List<Rect> walls=new List<Rect>();
 void Wall(string c,float x,float y,float z,float w,float h,float l){
 B(transform,c,x,y,z,w,h,l);walls.Add(new Rect(x-w/2,z-l/2,w,l));}
 bool Free(Vector3 p,bool vehicle){
 float margin=vehicle?.96f:.18f;
 if(p.x<-36+margin||p.x>246||p.z<-94||p.z>325)return false;
 if(!vehicle){var v=car.InverseTransformPoint(p);if(Mathf.Abs(v.x)<1.05f&&Mathf.Abs(v.z)<2.1f)return false;}
 foreach(var a in walls)if(p.x>a.xMin-margin&&p.x<a.xMax+margin&&p.z>a.yMin-margin&&p.z<a.yMax+margin)return false;
 return true;}
 bool Road(Vector3 p){
 return Mathf.Abs(p.x)<4||Mathf.Abs(p.x-178)<4||Mathf.Abs(p.z-248)<4||Mathf.Abs(p.z+52)<4;}
 void World(){
 B(transform,"77843C",110,-.16f,105,294,.28f,470);
 B(transform,"487789",-217,-.23f,80,360,.31f,800);
 B(transform,"B79A72",0,-.031f,100,7.4f,.06f,307);
 B(transform,"B79A72",178,-.031f,100,7.4f,.06f,307);
 foreach(int z in new[]{-52,248})B(transform,"B79A72",89,-.032f,z,185,.06f,7.4f);
 B(transform,"B79A72",1,-.023f,5,16,.04f,12);
 B(transform,"8E8981",0,.002f,0,7,.027f,7);
 Wall(Rust,0,1.6f,-3.5f,7,3.2f,.18f);
 foreach(int s in new[]{-1,1}){
 Wall(Rust,s*3.5f,1.6f,0,.16f,3.2f,7);
 B(transform,Cream,s*3.43f,1.61f,3.5f,.2f,3.22f,.21f);
 B(transform,Wood,s*1.87f,3.76f,0,4.12f,.167f,7.65f).localEulerAngles=new Vector3(0,0,-s*17);
 }
 B(transform,Wood,0,3.19f,3.44f,7,.19f,.18f);
 Wall(Wood,-2.94f,.863f,1.52f,.91f,.12f,2.41f);
 foreach(float x in new[]{-3.28f,-2.59f})foreach(float z in new[]{.42f,2.62f})B(transform,Ink,x,.42f,z,.09f,.84f,.09f);
 Details();
 }
}
