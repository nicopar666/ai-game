using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SceneRefactor
{
    /// <summary>
    /// Main hub for configuring and launching a scene refactor pass.
    /// </summary>
    public sealed class SceneRefactorLauncherWindow : EditorWindow
    {
        Vector2 scrollPosition;

        [MenuItem("Tools/Scene Refactor", false, 0)]
        public static void Open()
        {
            var window = GetWindow<SceneRefactorLauncherWindow>("Scene Refactor");
            window.minSize = new Vector2(460f, 560f);
            window.Show();
        }

        [MenuItem("Tools/Scene Refactor/Run Now", false, 1)]
        public static void RunNow()
        {
            var report = SceneRefactorRunner.RunActiveScene();
            if (report == null)
                return;

            SceneRefactorReportWindow.ShowReport(report);
        }

        [MenuItem("Tools/Scene Refactor/Run Now", true)]
        public static bool ValidateRunNow() => !EditorApplication.isPlayingOrWillChangePlaymode;

        void OnGUI()
        {
            SceneRefactorStyles.EnsureInitialized();
            DrawHeader();
            EditorGUILayout.Space(8f);
            DrawSceneSnapshot();
            EditorGUILayout.Space(8f);
            DrawProcessorToggles();
            EditorGUILayout.Space(12f);
            DrawActions();
        }

        void DrawHeader()
        {
            EditorGUILayout.LabelField("Scene Refactor", SceneRefactorStyles.HeroTitle);
            EditorGUILayout.LabelField(
                "Clean up, organize, and audit the open scene with one undo-friendly pass.",
                SceneRefactorStyles.Subtitle);
        }

        void DrawSceneSnapshot()
        {
            var scene = SceneManager.GetActiveScene();
            using (new EditorGUILayout.VerticalScope(SceneRefactorStyles.Banner))
            {
                EditorGUILayout.LabelField("Active Scene", EditorStyles.boldLabel);

                if (!scene.IsValid() || !scene.isLoaded)
                {
                    EditorGUILayout.HelpBox("No valid scene is loaded.", MessageType.Warning);
                    return;
                }

                EditorGUILayout.LabelField("Name", scene.name);
                EditorGUILayout.LabelField("Path", string.IsNullOrEmpty(scene.path) ? "(unsaved)" : scene.path);
                EditorGUILayout.LabelField("Objects", SceneRefactorUtility.CountSceneObjects(scene).ToString("N0"));
                EditorGUILayout.LabelField("Root Objects", scene.rootCount.ToString());
                EditorGUILayout.LabelField("Dirty", scene.isDirty ? "Yes" : "No");
            }
        }

        void DrawProcessorToggles()
        {
            EditorGUILayout.LabelField("Steps", SceneRefactorStyles.SectionTitle);

            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Enable All", SceneRefactorStyles.ToolbarButton))
                    SceneRefactorSettings.SetAll(SceneRefactorRunner.Processors, true);

                if (GUILayout.Button("Disable All", SceneRefactorStyles.ToolbarButton))
                    SceneRefactorSettings.SetAll(SceneRefactorRunner.Processors, false);
            }

            EditorGUILayout.Space(4f);
            scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition, GUILayout.MinHeight(260f));

            foreach (var processor in SceneRefactorRunner.Processors)
            {
                using (new EditorGUILayout.VerticalScope(GUI.skin.box))
                {
                    var enabled = SceneRefactorSettings.GetProcessorEnabled(processor.Key);
                    var newEnabled = EditorGUILayout.ToggleLeft(processor.Name, enabled, EditorStyles.boldLabel);
                    if (newEnabled != enabled)
                        SceneRefactorSettings.SetProcessorEnabled(processor.Key, newEnabled);

                    EditorGUILayout.LabelField(processor.Description, SceneRefactorStyles.EntryDetail);
                }

                EditorGUILayout.Space(4f);
            }

            EditorGUILayout.EndScrollView();
        }

        void DrawActions()
        {
            GUI.backgroundColor = new Color(0.45f, 0.75f, 1f);
            EditorGUI.BeginDisabledGroup(EditorApplication.isPlayingOrWillChangePlaymode);
            if (GUILayout.Button("Run Scene Refactor", GUILayout.Height(36f)))
            {
                var report = SceneRefactorRunner.RunActiveScene();
                if (report != null)
                {
                    EditorApplication.Beep();
                    SceneRefactorReportWindow.ShowReport(report);
                }
            }
            EditorGUI.EndDisabledGroup();
            GUI.backgroundColor = Color.white;

            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                EditorGUILayout.HelpBox("Exit Play Mode before running Scene Refactor.", MessageType.Info);
            }

            EditorGUILayout.Space(6f);

            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Open Last Report", SceneRefactorStyles.ToolbarButton))
                {
                    if (SceneRefactorRunner.LastReport != null)
                        SceneRefactorReportWindow.ShowReport(SceneRefactorRunner.LastReport);
                }

                if (GUILayout.Button("Close", SceneRefactorStyles.ToolbarButton))
                    Close();
            }
        }
    }
}
