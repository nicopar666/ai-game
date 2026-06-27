using UnityEngine;

namespace SceneRefactor
{
    public enum ReportCategory
    {
        Rename,
        Move,
        Delete,
        MissingScript,
        DuplicateRemoved,
        Warning,
        Suggestion
    }

    public enum ReportSeverity
    {
        Info,
        Success,
        Warning,
        Error,
        Suggestion
    }

    /// <summary>
    /// A single line in the refactor report, optionally linked to a scene object.
    /// </summary>
    public sealed class SceneRefactorReportEntry
    {
        public ReportCategory Category { get; }
        public ReportSeverity Severity { get; }
        public string Title { get; }
        public string Detail { get; }
        public string HierarchyPath { get; }
        public UnityEngine.Object Target { get; }

        public SceneRefactorReportEntry(
            ReportCategory category,
            string title,
            string detail = null,
            UnityEngine.Object target = null,
            string hierarchyPath = null,
            ReportSeverity? severity = null)
        {
            Category = category;
            Title = title;
            Detail = detail;
            Target = target;
            HierarchyPath = hierarchyPath ?? (target != null ? SceneRefactorUtility.GetHierarchyPath((target as GameObject)?.transform ?? (target as Component)?.transform) : null);
            Severity = severity ?? GetDefaultSeverity(category);
        }

        static ReportSeverity GetDefaultSeverity(ReportCategory category)
        {
            return category switch
            {
                ReportCategory.Rename => ReportSeverity.Success,
                ReportCategory.Move => ReportSeverity.Success,
                ReportCategory.Delete => ReportSeverity.Info,
                ReportCategory.MissingScript => ReportSeverity.Error,
                ReportCategory.DuplicateRemoved => ReportSeverity.Success,
                ReportCategory.Warning => ReportSeverity.Warning,
                ReportCategory.Suggestion => ReportSeverity.Suggestion,
                _ => ReportSeverity.Info
            };
        }
    }
}
