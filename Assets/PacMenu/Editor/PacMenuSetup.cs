using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;
public static class PacMenuSetup {
 [MenuItem("Pac-Man UI/Install in Current Scene")]
 static void Install(){var existing=Object.FindFirstObjectByType<PacMenu>();if(existing!=null){Selection.activeGameObject=existing.gameObject;return;} var panel=AssetDatabase.LoadAssetAtPath<PanelSettings>("Assets/PacMenu/Panel.asset");if(panel==null){panel=ScriptableObject.CreateInstance<PanelSettings>();panel.scaleMode=PanelScaleMode.ScaleWithScreenSize;panel.referenceResolution=new Vector2Int(1280,720);var themes=AssetDatabase.FindAssets("t:ThemeStyleSheet");if(themes.Length>0)panel.themeStyleSheet=AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>(AssetDatabase.GUIDToAssetPath(themes[0]));AssetDatabase.CreateAsset(panel,"Assets/PacMenu/Panel.asset");}var go=new GameObject("Pac-Man Menu");Undo.RegisterCreatedObjectUndo(go,"Install Pac-Man Menu");var doc=go.AddComponent<UIDocument>();doc.panelSettings=panel;doc.sortingOrder=100;go.AddComponent<PacMenu>();Selection.activeGameObject=go;EditorSceneManager.MarkSceneDirty(go.scene);Debug.Log("Pac-Man menu installed. Save scene and press Play.");}
}
