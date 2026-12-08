using System;
using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.Android;

public static class ReconstructionBuild {
    public static void Validate(){
        var state=new GameState();
        if(!state.Buy(0)||state.data.coins!=0||state.Buy(0))throw new Exception("Purchase or overdraft invariant failed");
        var ticket=state.data.tickets[0];if(state.CashOut(ticket.id))throw new Exception("Unfinished ticket paid out");
        ticket.completed=true;var restored=GameState.Restore(state.Serialize());
        if(restored.data.tickets.Count!=1||!restored.data.tickets[0].completed)throw new Exception("Pending ticket did not survive save");
        if(!restored.CashOut(ticket.id)||restored.CashOut(ticket.id)||restored.data.coins!=2||restored.data.completed!=1)throw new Exception("Reward or duplicate cashout invariant failed");
        if(restored.Upgrade(0))throw new Exception("Unaffordable upgrade purchased");
        var recovery=GameState.Restore("broken json");if(recovery.data.coins!=1)throw new Exception("Corrupt save recovery failed");
        Debug.Log("RECONSTRUCTION_VALIDATION_PASS: purchases, overdraft, pending saves, reward, duplicate cashout, upgrades, corrupt save");
    }
    public static void Setup(){
        Validate();
        foreach(var guid in AssetDatabase.FindAssets("t:Texture2D",new[]{"Assets/Resources/GameArt"})){
            var importer=AssetImporter.GetAtPath(AssetDatabase.GUIDToAssetPath(guid)) as TextureImporter;
            if(importer==null)continue;
            if(importer.filterMode!=FilterMode.Point||importer.mipmapEnabled||importer.textureCompression!=TextureImporterCompression.Uncompressed){importer.filterMode=FilterMode.Point;importer.mipmapEnabled=false;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.alphaIsTransparency=true;importer.SaveAndReimport();}
        }
        foreach(var guid in AssetDatabase.FindAssets("t:AudioClip",new[]{"Assets/Resources/GameAudio"})){
            string path=AssetDatabase.GUIDToAssetPath(guid);var importer=AssetImporter.GetAtPath(path) as AudioImporter;if(importer==null)continue;
            var settings=importer.defaultSampleSettings;bool track=path.Contains("dayjob-");
            var load=track?AudioClipLoadType.Streaming:AudioClipLoadType.DecompressOnLoad;
            var compression=track?AudioCompressionFormat.Vorbis:AudioCompressionFormat.PCM;
            if(settings.loadType!=load||settings.compressionFormat!=compression){settings.loadType=load;settings.compressionFormat=compression;settings.quality=.7f;importer.defaultSampleSettings=settings;importer.SaveAndReimport();}
        }
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var camera=new GameObject("Main Camera").AddComponent<Camera>();camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.04f,.04f,.05f);camera.transform.position=new Vector3(0,0,-10);camera.gameObject.AddComponent<AudioListener>();
        new GameObject("Scratch Game").AddComponent<MainMenuBootstrap>();
        EditorSceneManager.SaveScene(scene,"Assets/MainMenu.unity");
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/MainMenu.unity",true)};
        PlayerSettings.companyName="Local Reconstruction";PlayerSettings.productName="Scritchy Recreation";PlayerSettings.defaultInterfaceOrientation=UIOrientation.LandscapeLeft;
        PlayerSettings.defaultScreenWidth=1280;PlayerSettings.defaultScreenHeight=720;PlayerSettings.fullScreenMode=FullScreenMode.Windowed;PlayerSettings.runInBackground=true;
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android,"local.reconstruction.scritchy");
        AssetDatabase.SaveAssets();Debug.Log("RECONSTRUCTION_SETUP_PASS");
    }
    static void Build(BuildTarget target,string path){
        Setup();Directory.CreateDirectory(Path.GetDirectoryName(path));
        if(target==BuildTarget.Android){
            string tools=Path.GetFullPath(Path.Combine(Application.dataPath,"../../rea-analysis/toolchain/android"));
            string[] java=Directory.Exists(tools)?Directory.GetFiles(Path.Combine(tools,"OpenJDK"),"java.exe",SearchOption.AllDirectories):new string[0];
            if(java.Length==0)throw new Exception("Portable JDK missing; run rea-analysis/bootstrap_android.py");
            AndroidExternalToolsSettings.jdkRootPath=Directory.GetParent(Path.GetDirectoryName(java[0])).FullName;
            AndroidExternalToolsSettings.sdkRootPath=Path.Combine(tools,"SDK");
            AndroidExternalToolsSettings.maxJvmHeapSize=1536;
            Debug.Log("ANDROID_TOOLCHAIN JDK="+AndroidExternalToolsSettings.jdkRootPath+" SDK="+AndroidExternalToolsSettings.sdkRootPath);
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android,ScriptingImplementation.Mono2x);
            PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARMv7;
            PlayerSettings.Android.minSdkVersion=AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.Android.targetSdkVersion=AndroidSdkVersions.AndroidApiLevelAuto;
            PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.Android,ManagedStrippingLevel.Disabled);
        }
        var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{"Assets/MainMenu.unity"},locationPathName=path,target=target,options=BuildOptions.None});
        Debug.Log("RECONSTRUCTION_BUILD="+report.summary.result+" PATH="+path+" ERRORS="+report.summary.totalErrors);
        if(report.summary.result!=BuildResult.Succeeded)throw new Exception("Build failed; inspect errors in log");
    }
    public static void Android(){Build(BuildTarget.Android,"Builds/ScritchyRecreation.apk");}
    public static void Windows(){Build(BuildTarget.StandaloneWindows64,"Builds/Windows/ScritchyRecreation.exe");}
    public static void Web(){PlayerSettings.WebGL.compressionFormat=WebGLCompressionFormat.Disabled;Build(BuildTarget.WebGL,"../preview/unity");}
}
