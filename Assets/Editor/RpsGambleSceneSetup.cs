#if UNITY_EDITOR
using RpsGamble;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class RpsGambleSceneSetup
{
    const string ScenePath = "Assets/Scenes/RpsGambleScene.unity";

    [MenuItem("GameObject/Games/Setup Vault Rush RPS Scene", false, 10)]
    public static void SetupFromMenu()
    {
        EnsureScene();
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("[Vault Rush] Scene ready. Press Play.");
    }

    [MenuItem("GameObject/Games/Open Vault Rush RPS Scene", false, 11)]
    public static void OpenScene()
    {
        if (!System.IO.File.Exists(ScenePath))
            CreateScene();
        else
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

        EnsureScene();
    }

    static void CreateScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        EnsureScene();
        EditorSceneManager.SaveScene(scene, ScenePath);
    }

    static void EnsureScene()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogWarning("[Vault Rush] Stop Play mode before running Setup.");
            return;
        }

        TMP_PackageResourceImporter.ImportResources(true, true, false);

        var oldCanvas = GameObject.Find("RpsCanvas");
        if (oldCanvas != null)
            Object.DestroyImmediate(oldCanvas);

        var go = GameObject.Find("VaultRushRPS");
        if (go == null)
            go = new GameObject("VaultRushRPS");

        if (go.GetComponent<RpsGambleJuice>() == null)
            go.AddComponent<RpsGambleJuice>();

        var game = go.GetComponent<RpsGambleGame>();
        if (game == null)
            game = go.AddComponent<RpsGambleGame>();

        var view = RpsGambleUIBuilder.Build(game);
        RpsGambleUIBuilder.BindEditor(game, view);

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Selection.activeGameObject = go;
    }
}
#endif
