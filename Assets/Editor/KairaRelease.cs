using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using System.IO;

public static class KairaRelease
{
    // Preserve the shaders that the procedural scene looks up by name in the player.
    static void Keep(string shaderName,string asset,bool emissive=false)
    {
        string path="Assets/Resources/"+asset+".mat";
        if (AssetDatabase.LoadAssetAtPath<Material>(path)) return;
        var shader=Shader.Find(shaderName);
        if(!shader) throw new System.Exception("Missing shader "+shaderName);
        var m=new Material(shader);
        if(emissive) {m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",Color.white);}
        AssetDatabase.CreateAsset(m,path);
    }

    [MenuItem("Kaira/Build Windows x64")]
    public static void BuildWindows() { Debug.Log(Windows()); }
    public static string Windows()
    {
        if (EditorApplication.isPlaying) return "Exit play mode before building.";
        Keep("Standard","Enamel");
        Keep("Standard","Fluorescent",true);
        Keep("Unlit/Transparent","GroundShadow");
        PlayerSettings.productName="Kaira 1100";
        PlayerSettings.companyName="Kaira";
        PlayerSettings.SplashScreen.show=false;
        PlayerSettings.resizableWindow=true;
        AssetDatabase.SaveAssets();
        var dir=Path.GetFullPath(Path.Combine(Application.dataPath,"../Builds/Kaira-Windows"));
        Directory.CreateDirectory(dir);
        var result=BuildPipeline.BuildPlayer(new BuildPlayerOptions{
            scenes=new[]{"Assets/Juhannus.unity"},
            locationPathName=Path.Combine(dir,"Kaira.exe"),
            target=BuildTarget.StandaloneWindows64,
            options=BuildOptions.CompressWithLz4
        }).summary;
        return $"{result.result} {result.totalSize} bytes, errors {result.totalErrors}, warnings {result.totalWarnings}, time {result.totalTime}";
    }
}
