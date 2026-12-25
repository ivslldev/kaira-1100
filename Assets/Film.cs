using UnityEngine;
public class Film:MonoBehaviour{
 Material film;
 void OnRenderImage(RenderTexture source,RenderTexture dest){
 if(!film)film=new Material(Resources.Load<Shader>("Grade"));
 var p=GetComponent<Camera>().WorldToViewportPoint(transform.position-RenderSettings.sun.transform.forward*200);
 film.SetVector("_Sun",new Vector4(p.x,p.y,Mathf.Clamp01(p.z/180),0));
 Graphics.Blit(source,dest,film);}
}
