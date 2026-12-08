using UnityEditor;
using UnityEditor.Build.Reporting;
public static class BuildFirstApk {
 [MenuItem("Scritchy/Build First APK")]
 public static void Run(){
  var opts=new BuildPlayerOptions{scenes=new[]{"Assets/MainMenu.unity"},locationPathName="Builds/ScritchyScratchyPrototype.apk",target=BuildTarget.Android,options=BuildOptions.None};
  var r=BuildPipeline.BuildPlayer(opts); UnityEngine.Debug.Log("BUILD_RESULT="+r.summary.result+" ERRORS="+r.summary.totalErrors);
 }
}
