using UnityEditor;
using UnityEngine;

namespace SceneRefactor
{
    /// <summary>
    /// Shared visual styles for Scene Refactor editor windows.
    /// </summary>
    public static class SceneRefactorStyles
    {
        public static GUIStyle HeroTitle { get; private set; }
        public static GUIStyle Subtitle { get; private set; }
        public static GUIStyle SectionTitle { get; private set; }
        public static GUIStyle StatCard { get; private set; }
        public static GUIStyle StatValue { get; private set; }
        public static GUIStyle StatLabel { get; private set; }
        public static GUIStyle EntryTitle { get; private set; }
        public static GUIStyle EntryDetail { get; private set; }
        public static GUIStyle ToolbarButton { get; private set; }
        public static GUIStyle Banner { get; private set; }

        static bool initialized;

        public static void EnsureInitialized()
        {
            if (initialized)
                return;

            HeroTitle = new GUIStyle(EditorStyles.boldLabel)
            {
                fontSize = 18,
                alignment = TextAnchor.MiddleLeft,
                richText = true
            };

            Subtitle = new GUIStyle(EditorStyles.label)
            {
                fontSize = 11,
                wordWrap = true,
                richText = true
            };

            SectionTitle = new GUIStyle(EditorStyles.boldLabel)
            {
                fontSize = 12,
                richText = true
            };

            StatCard = new GUIStyle(GUI.skin.box)
            {
                padding = new RectOffset(10, 10, 8, 8),
                alignment = TextAnchor.UpperLeft
            };

            StatValue = new GUIStyle(EditorStyles.boldLabel)
            {
                fontSize = 20,
                alignment = TextAnchor.MiddleLeft
            };

            StatLabel = new GUIStyle(EditorStyles.miniLabel)
            {
                alignment = TextAnchor.MiddleLeft
            };

            EntryTitle = new GUIStyle(EditorStyles.label)
            {
                wordWrap = true,
                richText = true
            };

            EntryDetail = new GUIStyle(EditorStyles.miniLabel)
            {
                wordWrap = true,
                richText = true
            };

            ToolbarButton = new GUIStyle(GUI.skin.button)
            {
                fontSize = 11,
                fixedHeight = 24f
            };

            Banner = new GUIStyle(GUI.skin.box)
            {
                padding = new RectOffset(12, 12, 10, 10),
                alignment = TextAnchor.UpperLeft
            };

            initialized = true;
        }

        public static Color GetSeverityColor(ReportSeverity severity)
        {
            return severity switch
            {
                ReportSeverity.Success => new Color(0.35f, 0.78f, 0.45f),
                ReportSeverity.Warning => new Color(0.95f, 0.72f, 0.25f),
                ReportSeverity.Error => new Color(0.92f, 0.35f, 0.35f),
                ReportSeverity.Suggestion => new Color(0.45f, 0.65f, 0.95f),
                _ => new Color(0.65f, 0.65f, 0.65f)
            };
        }

        public static string GetCategoryIconName(ReportCategory category)
        {
            return category switch
            {
                ReportCategory.Rename => "d_RenameTool",
                ReportCategory.Move => "d_Transform Icon",
                ReportCategory.Delete => "d_TreeEditor.Trash",
                ReportCategory.MissingScript => "d_console.erroricon",
                ReportCategory.DuplicateRemoved => "d_FilterByType",
                ReportCategory.Warning => "d_console.warnicon",
                ReportCategory.Suggestion => "d_UnityEditor.InspectorWindow",
                _ => "d_UnityLogo"
            };
        }

        public static Texture2D GetCategoryIcon(ReportCategory category)
        {
            return EditorGUIUtility.IconContent(GetCategoryIconName(category)).image as Texture2D;
        }
    }
}
