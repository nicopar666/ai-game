#if UNITY_EDITOR
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class NpcChatSceneSetup
{
    const string ScenePath = "Assets/Scenes/SampleScene.unity";

    [MenuItem("GameObject/NPC Chat/Setup Chat UI", false, 10)]
    public static void SetupFromMenu()
    {
        var npcChat = Object.FindAnyObjectByType<NpcChat>();
        if (npcChat == null)
        {
            var npcChatGo = new GameObject("NpcChat");
            Undo.RegisterCreatedObjectUndo(npcChatGo, "Create NpcChat");
            npcChat = npcChatGo.AddComponent<NpcChat>();
        }

        NpcChatUIBuilder.BuildIfMissing(npcChat);
        Selection.activeGameObject = npcChat.gameObject;
        EditorSceneManager.MarkSceneDirty(npcChat.gameObject.scene);
    }

    public static void BatchSetup()
    {
        TMP_PackageResourceImporter.ImportResources(true, true, false);
        AssetDatabase.Refresh();

        var scene = EditorSceneManager.OpenScene(ScenePath);
        var existingCanvas = GameObject.Find("ChatCanvas");
        if (existingCanvas != null)
            Object.DestroyImmediate(existingCanvas);

        var npcChat = Object.FindAnyObjectByType<NpcChat>();
        if (npcChat == null)
        {
            var npcChatGo = new GameObject("NpcChat");
            npcChat = npcChatGo.AddComponent<NpcChat>();
        }

        NpcChatUIBuilder.BuildIfMissing(npcChat);
        EditorSceneManager.SaveScene(scene);
        EditorApplication.Exit(0);
    }
}
#endif
