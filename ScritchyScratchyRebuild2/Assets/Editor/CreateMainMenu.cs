using UnityEditor;
using UnityEngine;
using UnityEditor.SceneManagement;
public static class CreateMainMenu {
 [MenuItem("Scritchy/Create Main Menu")]
 public static void Run(){ var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single); var cam=new GameObject("Main Camera"); cam.AddComponent<Camera>().orthographic=true; cam.transform.position=new Vector3(0,0,-10); new GameObject("Main Menu").AddComponent<MainMenuBootstrap>(); EditorSceneManager.SaveScene(scene,"Assets/MainMenu.unity"); AssetDatabase.SaveAssets(); }
}
