using System;
using System.Diagnostics;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Debug = UnityEngine.Debug;

namespace SceneRefactor
{
    /// <summary>
    /// Runs enabled refactor processors against the active scene inside a single Undo group.
    /// </summary>
    public static class SceneRefactorRunner
    {
        public static ISceneRefactorProcessor[] Processors { get; } =
        {
            new GenericRenamer(),
            new EmptyObjectCleaner(),
            new HierarchyOrganizer(),
            new MissingScriptDetector(),
            new DuplicateComponentCleaner(),
            new TagLayerValidator(),
            new PrefabSuggestionAnalyzer(),
            new PerformanceChecker()
        };

        static SceneRefactorReport lastReport;

        public static SceneRefactorReport LastReport => lastReport;

        public static SceneRefactorReport RunActiveScene()
        {
            var scene = SceneManager.GetActiveScene();
            if (!scene.IsValid() || !scene.isLoaded)
            {
                EditorUtility.DisplayDialog("Scene Refactor", "Open a valid scene before running Scene Refactor.", "OK");
                return null;
            }

            var report = new SceneRefactorReport
            {
                SceneName = scene.name,
                ScenePath = scene.path
            };

            var context = new SceneRefactorContext(scene, report);
            var stopwatch = Stopwatch.StartNew();

            Undo.IncrementCurrentGroup();
            var undoGroup = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Scene Refactor");

            var enabledCount = 0;
            try
            {
                for (var i = 0; i < Processors.Length; i++)
                {
                    var processor = Processors[i];
                    if (!SceneRefactorSettings.GetProcessorEnabled(processor.Key))
                        continue;

                    enabledCount++;
                    var progress = (float)(i + 1) / Processors.Length;
                    if (EditorUtility.DisplayCancelableProgressBar(
                            "Scene Refactor",
                            processor.Name,
                            progress))
                    {
                        report.AddWarning("Scene refactor cancelled by user.");
                        break;
                    }

                    processor.Process(context);
                    report.ProcessorsRun.Add(processor.Name);
                }
            }
            finally
            {
                EditorUtility.ClearProgressBar();
                Undo.CollapseUndoOperations(undoGroup);
            }

            stopwatch.Stop();
            report.DurationSeconds = stopwatch.Elapsed.TotalSeconds;

            if (enabledCount == 0)
            {
                report.AddWarning("No processors were enabled. Enable at least one step in the launcher.");
            }

            if (scene.isDirty)
                EditorSceneManager.MarkSceneDirty(scene);

            LogSummary(report);
            lastReport = report;
            return report;
        }

        static void LogSummary(SceneRefactorReport report)
        {
            Debug.Log(
                $"<b>Scene Refactor complete</b> on <i>{report.SceneName}</i> in {report.DurationSeconds:0.00}s\n" +
                $"Changes: {report.TotalChanges} | Renamed: {report.RenamedCount} | Moved: {report.MovedCount} | Deleted: {report.DeletedCount}\n" +
                $"Missing scripts: {report.MissingScriptCount} | Warnings: {report.WarningCount} | Suggestions: {report.SuggestionCount}");
        }
    }
}
