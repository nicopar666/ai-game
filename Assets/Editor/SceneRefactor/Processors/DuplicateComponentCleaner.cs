using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace SceneRefactor
{
    /// <summary>
    /// Removes duplicate component instances on the same GameObject when safe.
    /// </summary>
    public sealed class DuplicateComponentCleaner : ISceneRefactorProcessor
    {
        static readonly HashSet<Type> SkipTypes = new HashSet<Type>
        {
            typeof(Transform),
            typeof(RectTransform)
        };

        public string Key => "duplicate_components";
        public string Name => "Remove Duplicate Components";
        public string Description => "Removes safe duplicate component instances and flags risky ones for review.";

        public void Process(SceneRefactorContext context)
        {
            foreach (var transform in SceneRefactorUtility.EnumerateAllTransforms(context.RootObjects))
                RemoveDuplicatesOnObject(transform.gameObject, context.Report);
        }

        static void RemoveDuplicatesOnObject(GameObject gameObject, SceneRefactorReport report)
        {
            var components = gameObject.GetComponents<Component>();
            var seenTypes = new HashSet<Type>();
            var toRemove = new List<Component>();

            foreach (var component in components)
            {
                if (component == null || SkipTypes.Contains(component.GetType()))
                    continue;

                if (!seenTypes.Add(component.GetType()))
                {
                    if (!IsSafeToRemoveDuplicate(component))
                    {
                        report.AddWarning(
                            $"Duplicate {component.GetType().Name}",
                            gameObject,
                            "Kept for manual review.");
                        continue;
                    }

                    toRemove.Add(component);
                }
            }

            foreach (var component in toRemove)
            {
                Undo.DestroyObjectImmediate(component);
                report.AddDuplicateRemoved(
                    $"Removed duplicate {component.GetType().Name}",
                    gameObject);
            }
        }

        static bool IsSafeToRemoveDuplicate(Component component)
        {
            if (component is MeshCollider or BoxCollider or SphereCollider or CapsuleCollider or CharacterController)
                return true;

            if (component is MeshRenderer or SpriteRenderer or CanvasRenderer)
                return true;

            if (component is AudioSource or Light or Camera)
                return true;

            if (component is MonoBehaviour behaviour)
            {
                var attributes = behaviour.GetType().GetCustomAttributes(typeof(DisallowMultipleComponent), true);
                return attributes.Length > 0;
            }

            return false;
        }
    }
}
