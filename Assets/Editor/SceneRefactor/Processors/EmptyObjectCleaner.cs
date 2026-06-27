using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace SceneRefactor
{
    /// <summary>
    /// Finds empty GameObjects and deletes them after user confirmation.
    /// </summary>
    public sealed class EmptyObjectCleaner : ISceneRefactorProcessor
    {
        public string Key => "empty_cleaner";
        public string Name => "Remove Empty Objects";
        public string Description => "Finds Transform-only objects with no children and asks before deleting them.";

        public void Process(SceneRefactorContext context)
        {
            var emptyObjects = new List<GameObject>();

            foreach (var transform in SceneRefactorUtility.EnumerateAllTransforms(context.RootObjects))
            {
                if (IsEmptyObject(transform.gameObject))
                    emptyObjects.Add(transform.gameObject);
            }

            if (emptyObjects.Count == 0)
                return;

            var message =
                $"Found {emptyObjects.Count} empty GameObject(s) with no components besides Transform and no children.\n\nDelete them?";

            if (!EditorUtility.DisplayDialog("Scene Refactor - Empty Objects", message, "Delete", "Keep"))
            {
                context.Report.AddSuggestion($"Skipped deletion of {emptyObjects.Count} empty object(s).");
                return;
            }

            foreach (var emptyObject in emptyObjects)
            {
                if (emptyObject == null)
                    continue;

                var path = SceneRefactorUtility.GetHierarchyPath(emptyObject.transform);
                Undo.DestroyObjectImmediate(emptyObject);
                context.Report.AddDelete(path);
            }
        }

        static bool IsEmptyObject(GameObject gameObject)
        {
            if (IsProtectedEmptyObject(gameObject))
                return false;

            if (gameObject.transform.childCount > 0)
                return false;

            var components = gameObject.GetComponents<Component>();
            foreach (var component in components)
            {
                if (component == null || component is Transform)
                    continue;

                return false;
            }

            return true;
        }

        static bool IsProtectedEmptyObject(GameObject gameObject)
        {
            if (gameObject.transform.parent != null)
                return false;

            foreach (var folderName in SceneRefactorUtility.FolderNames)
            {
                if (gameObject.name == folderName)
                    return true;
            }

            return false;
        }
    }
}
