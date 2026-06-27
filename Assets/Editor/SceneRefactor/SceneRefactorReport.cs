using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace SceneRefactor
{
    /// <summary>
    /// Collects structured entries and high-level metrics for the refactor pass.
    /// </summary>
    public sealed class SceneRefactorReport
    {
        public readonly List<SceneRefactorReportEntry> Entries = new List<SceneRefactorReportEntry>();

        public string SceneName { get; set; }
        public string ScenePath { get; set; }
        public double DurationSeconds { get; set; }
        public readonly List<string> ProcessorsRun = new List<string>();

        public int TotalChanges =>
            RenamedCount + MovedCount + DeletedCount + DuplicateRemovedCount;

        public int RenamedCount => Count(ReportCategory.Rename);
        public int MovedCount => Count(ReportCategory.Move);
        public int DeletedCount => Count(ReportCategory.Delete);
        public int MissingScriptCount => Count(ReportCategory.MissingScript);
        public int DuplicateRemovedCount => Count(ReportCategory.DuplicateRemoved);
        public int WarningCount => Count(ReportCategory.Warning);
        public int SuggestionCount => Count(ReportCategory.Suggestion);

        public void AddEntry(SceneRefactorReportEntry entry) => Entries.Add(entry);

        public void AddRename(string title, GameObject target = null, string detail = null) =>
            AddEntry(new SceneRefactorReportEntry(ReportCategory.Rename, title, detail, target));

        public void AddMove(string title, GameObject target = null, string detail = null) =>
            AddEntry(new SceneRefactorReportEntry(ReportCategory.Move, title, detail, target));

        public void AddDelete(string hierarchyPath, string detail = null) =>
            AddEntry(new SceneRefactorReportEntry(ReportCategory.Delete, hierarchyPath, detail, hierarchyPath: hierarchyPath));

        public void AddMissingScript(string title, GameObject target = null, string detail = null) =>
            AddEntry(new SceneRefactorReportEntry(ReportCategory.MissingScript, title, detail, target));

        public void AddDuplicateRemoved(string title, GameObject target = null, string detail = null) =>
            AddEntry(new SceneRefactorReportEntry(ReportCategory.DuplicateRemoved, title, detail, target));

        public void AddWarning(string title, GameObject target = null, string detail = null) =>
            AddEntry(new SceneRefactorReportEntry(ReportCategory.Warning, title, detail, target));

        public void AddSuggestion(string title, GameObject target = null, string detail = null) =>
            AddEntry(new SceneRefactorReportEntry(ReportCategory.Suggestion, title, detail, target));

        public IEnumerable<SceneRefactorReportEntry> GetEntries(ReportCategory category) =>
            Entries.Where(entry => entry.Category == category);

        public string BuildSummary()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"Scene Refactor Report");
            sb.AppendLine($"Scene: {SceneName} ({ScenePath})");
            sb.AppendLine($"Duration: {DurationSeconds:0.00}s");
            sb.AppendLine($"Changes: {TotalChanges} | Warnings: {WarningCount} | Suggestions: {SuggestionCount}");
            sb.AppendLine();

            AppendSection(sb, "Renamed Objects", ReportCategory.Rename);
            AppendSection(sb, "Moved Objects", ReportCategory.Move);
            AppendSection(sb, "Deleted Objects", ReportCategory.Delete);
            AppendSection(sb, "Missing Scripts", ReportCategory.MissingScript);
            AppendSection(sb, "Duplicate Components Removed", ReportCategory.DuplicateRemoved);
            AppendSection(sb, "Warnings", ReportCategory.Warning);
            AppendSection(sb, "Suggestions", ReportCategory.Suggestion);
            return sb.ToString();
        }

        void AppendSection(StringBuilder sb, string title, ReportCategory category)
        {
            var items = GetEntries(category).ToList();
            sb.AppendLine(title);
            sb.AppendLine(new string('-', title.Length));

            if (items.Count == 0)
            {
                sb.AppendLine("  (none)");
            }
            else
            {
                foreach (var item in items)
                {
                    sb.Append("  • ").Append(item.Title);
                    if (!string.IsNullOrEmpty(item.Detail))
                        sb.Append(" — ").Append(item.Detail);
                    sb.AppendLine();
                }
            }

            sb.AppendLine();
        }

        int Count(ReportCategory category) => Entries.Count(entry => entry.Category == category);
    }
}
