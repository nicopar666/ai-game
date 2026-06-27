using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SceneRefactor
{
    public static class SceneRefactorUtility
    {
        public static readonly string[] FolderNames =
        {
            "Environment",
            "Props",
            "Enemies",
            "NPCs",
            "UI",
            "Audio",
            "Lighting",
            "Effects",
            "Managers",
            "Spawn Points"
        };

        public static string GetHierarchyPath(Transform transform)
        {
            if (transform == null)
                return string.Empty;

            var path = transform.name;
            var current = transform.parent;
            while (current != null)
            {
                path = current.name + "/" + path;
                current = current.parent;
            }

            return path;
        }

        public static Transform FindTransformByPath(Scene scene, string hierarchyPath)
        {
            if (string.IsNullOrEmpty(hierarchyPath))
                return null;

            var parts = hierarchyPath.Split('/');
            if (parts.Length == 0)
                return null;

            Transform current = null;
            foreach (var root in scene.GetRootGameObjects())
            {
                if (root.name != parts[0])
                    continue;

                current = root.transform;
                break;
            }

            if (current == null)
                return null;

            for (var i = 1; i < parts.Length; i++)
            {
                current = current.Find(parts[i]);
                if (current == null)
                    return null;
            }

            return current;
        }

        public static void Ping(UnityEngine.Object target)
        {
            if (target == null)
                return;

            EditorGUIUtility.PingObject(target);
            Selection.activeObject = target;
        }

        public static IEnumerable<Transform> EnumerateAllTransforms(IEnumerable<GameObject> roots)
        {
            foreach (var root in roots)
            {
                foreach (var transform in EnumerateAllTransforms(root.transform))
                    yield return transform;
            }
        }

        public static IEnumerable<Transform> EnumerateAllTransforms(Transform root)
        {
            yield return root;
            for (var i = 0; i < root.childCount; i++)
            {
                foreach (var child in EnumerateAllTransforms(root.GetChild(i)))
                    yield return child;
            }
        }

        public static int CountSceneObjects(Scene scene)
        {
            var count = 0;
            foreach (var _ in EnumerateAllTransforms(scene.GetRootGameObjects()))
                count++;
            return count;
        }

        public static bool ContainsAny(string source, params string[] tokens)
        {
            if (string.IsNullOrEmpty(source))
                return false;

            foreach (var token in tokens)
            {
                if (source.IndexOf(token, StringComparison.OrdinalIgnoreCase) >= 0)
                    return true;
            }

            return false;
        }
    }
}
