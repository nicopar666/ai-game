using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace SceneRefactor
{
    /// <summary>
    /// Rich, searchable report UI with stat cards and object ping support.
    /// </summary>
    public sealed class SceneRefactorReportWindow : EditorWindow
    {
        SceneRefactorReport report;
        Vector2 scrollPosition;
        string searchText = string.Empty;
        readonly Dictionary<ReportCategory, bool> foldouts = new Dictionary<ReportCategory, bool>();

        public static void ShowReport(SceneRefactorReport reportData)
        {
            var window = GetWindow<SceneRefactorReportWindow>("Scene Refactor Report");
            window.report = reportData;
            window.searchText = string.Empty;
            window.minSize = new Vector2(720f, 540f);
            window.Show();
            window.Repaint();
        }

        void OnGUI()
        {
            SceneRefactorStyles.EnsureInitialized();

            if (report == null)
            {
                EditorGUILayout.HelpBox("No refactor report is available.", MessageType.Info);
                return;
            }

            DrawBanner();
            EditorGUILayout.Space(6f);
            DrawStatCards();
            EditorGUILayout.Space(8f);
            DrawToolbar();
            EditorGUILayout.Space(6f);

            scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);
            DrawSection(ReportCategory.Rename, "Renamed Objects");
            DrawSection(ReportCategory.Move, "Moved Objects");
            DrawSection(ReportCategory.Delete, "Deleted Objects");
            DrawSection(ReportCategory.MissingScript, "Missing Scripts");
            DrawSection(ReportCategory.DuplicateRemoved, "Duplicate Components Removed");
            DrawSection(ReportCategory.Warning, "Warnings");
            DrawSection(ReportCategory.Suggestion, "Suggestions");
            EditorGUILayout.EndScrollView();

            EditorGUILayout.Space(8f);
            DrawFooter();
        }

        void DrawBanner()
        {
            using (new EditorGUILayout.VerticalScope(SceneRefactorStyles.Banner))
            {
                EditorGUILayout.LabelField("Scene Refactor Report", SceneRefactorStyles.HeroTitle);
                EditorGUILayout.LabelField(
                    $"<b>{report.SceneName}</b>  •  {report.DurationSeconds:0.00}s  •  {report.ProcessorsRun.Count} step(s) run",
                    SceneRefactorStyles.Subtitle);

                if (!string.IsNullOrEmpty(report.ScenePath))
                    EditorGUILayout.LabelField(report.ScenePath, EditorStyles.miniLabel);
            }
        }

        void DrawStatCards()
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                DrawStatCard("Changes", report.TotalChanges, ReportSeverity.Success);
                DrawStatCard("Renamed", report.RenamedCount, ReportSeverity.Success);
                DrawStatCard("Moved", report.MovedCount, ReportSeverity.Success);
                DrawStatCard("Deleted", report.DeletedCount, ReportSeverity.Info);
            }

            using (new EditorGUILayout.HorizontalScope())
            {
                DrawStatCard("Missing", report.MissingScriptCount, ReportSeverity.Error);
                DrawStatCard("Dupes", report.DuplicateRemovedCount, ReportSeverity.Success);
                DrawStatCard("Warnings", report.WarningCount, ReportSeverity.Warning);
                DrawStatCard("Ideas", report.SuggestionCount, ReportSeverity.Suggestion);
            }
        }

        void DrawStatCard(string label, int value, ReportSeverity severity)
        {
            var previousColor = GUI.backgroundColor;
            GUI.backgroundColor = SceneRefactorStyles.GetSeverityColor(severity) * 0.55f + Color.gray * 0.25f;

            using (new EditorGUILayout.VerticalScope(SceneRefactorStyles.StatCard, GUILayout.MinHeight(64f)))
            {
                EditorGUILayout.LabelField(value.ToString("N0"), SceneRefactorStyles.StatValue);
                EditorGUILayout.LabelField(label, SceneRefactorStyles.StatLabel);
            }

            GUI.backgroundColor = previousColor;
        }

        void DrawToolbar()
        {
            using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
            {
                searchText = EditorGUILayout.TextField(searchText, GUI.skin.FindStyle("ToolbarSearchTextField"));
                if (GUILayout.Button(string.Empty, GUI.skin.FindStyle("ToolbarSearchCancelButton")))
                {
                    searchText = string.Empty;
                    GUI.FocusControl(null);
                }

                if (GUILayout.Button("Expand All", EditorStyles.toolbarButton))
                    SetAllFoldouts(true);

                if (GUILayout.Button("Collapse All", EditorStyles.toolbarButton))
                    SetAllFoldouts(false);
            }
        }

        void DrawSection(ReportCategory category, string title)
        {
            var entries = FilterEntries(report.GetEntries(category)).ToList();
            if (!foldouts.ContainsKey(category))
                foldouts[category] = entries.Count > 0 && entries.Count <= 8;

            var icon = SceneRefactorStyles.GetCategoryIcon(category);
            var color = SceneRefactorStyles.GetSeverityColor(GetSectionSeverity(category));
            var header = $"{title} ({entries.Count})";

            using (new EditorGUILayout.VerticalScope(GUI.skin.box))
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    if (icon != null)
                        GUILayout.Label(icon, GUILayout.Width(18f), GUILayout.Height(18f));

                    var previous = GUI.contentColor;
                    GUI.contentColor = color;
                    foldouts[category] = EditorGUILayout.Foldout(foldouts[category], header, true, SceneRefactorStyles.SectionTitle);
                    GUI.contentColor = previous;
                }

                if (!foldouts[category])
                    return;

                if (entries.Count == 0)
                {
                    EditorGUILayout.LabelField("Nothing here — looking clean.", SceneRefactorStyles.EntryDetail);
                    return;
                }

                foreach (var entry in entries)
                    DrawEntry(entry);
            }

            EditorGUILayout.Space(4f);
        }

        void DrawEntry(SceneRefactorReportEntry entry)
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                GUILayout.Space(6f);

                using (new EditorGUILayout.VerticalScope())
                {
                    EditorGUILayout.LabelField(entry.Title, SceneRefactorStyles.EntryTitle);
                    if (!string.IsNullOrEmpty(entry.Detail))
                        EditorGUILayout.LabelField(entry.Detail, SceneRefactorStyles.EntryDetail);
                }

                if (entry.Target != null)
                {
                    if (GUILayout.Button("Ping", GUILayout.Width(48f), GUILayout.Height(20f)))
                        SceneRefactorUtility.Ping(entry.Target);
                }
                else if (!string.IsNullOrEmpty(entry.HierarchyPath))
                {
                    if (GUILayout.Button("Path", GUILayout.Width(48f), GUILayout.Height(20f)))
                        EditorGUIUtility.systemCopyBuffer = entry.HierarchyPath;
                }
            }
        }

        void DrawFooter()
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Copy Summary", SceneRefactorStyles.ToolbarButton))
                    EditorGUIUtility.systemCopyBuffer = report.BuildSummary();

                if (GUILayout.Button("Open Launcher", SceneRefactorStyles.ToolbarButton))
                    SceneRefactorLauncherWindow.Open();

                if (GUILayout.Button("Close", SceneRefactorStyles.ToolbarButton))
                    Close();
            }
        }

        IEnumerable<SceneRefactorReportEntry> FilterEntries(IEnumerable<SceneRefactorReportEntry> entries)
        {
            if (string.IsNullOrWhiteSpace(searchText))
                return entries;

            return entries.Where(entry =>
                (entry.Title != null && entry.Title.IndexOf(searchText, System.StringComparison.OrdinalIgnoreCase) >= 0) ||
                (entry.Detail != null && entry.Detail.IndexOf(searchText, System.StringComparison.OrdinalIgnoreCase) >= 0) ||
                (entry.HierarchyPath != null && entry.HierarchyPath.IndexOf(searchText, System.StringComparison.OrdinalIgnoreCase) >= 0));
        }

        void SetAllFoldouts(bool expanded)
        {
            foreach (ReportCategory category in System.Enum.GetValues(typeof(ReportCategory)))
                foldouts[category] = expanded;
        }

        static ReportSeverity GetSectionSeverity(ReportCategory category)
        {
            return category switch
            {
                ReportCategory.MissingScript => ReportSeverity.Error,
                ReportCategory.Warning => ReportSeverity.Warning,
                ReportCategory.Suggestion => ReportSeverity.Suggestion,
                _ => ReportSeverity.Success
            };
        }
    }
}
