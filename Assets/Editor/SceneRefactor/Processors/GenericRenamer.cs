using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace SceneRefactor
{
    /// <summary>
    /// Renames generic placeholder GameObject names using component and prefab hints.
    /// </summary>
    public sealed class GenericRenamer : ISceneRefactorProcessor
    {
        static readonly HashSet<string> GenericNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "GameObject",
            "Cube",
            "Sphere",
            "Capsule",
            "Cylinder",
            "Plane",
            "Quad",
            "Empty",
            "New Game Object"
        };

        public string Key => "generic_renamer";
        public string Name => "Rename Generic Objects";
        public string Description => "Turns placeholder names like Cube or GameObject into descriptive names from components, meshes, or prefabs.";

        public void Process(SceneRefactorContext context)
        {
            foreach (var root in context.RootObjects)
                RenameRecursive(root.transform, context.Report);
        }

        static void RenameRecursive(Transform transform, SceneRefactorReport report)
        {
            if (GenericNames.Contains(transform.name))
            {
                var suggestedName = SuggestName(transform.gameObject);
                if (!string.Equals(transform.name, suggestedName, StringComparison.Ordinal))
                {
                    Undo.RecordObject(transform.gameObject, "Scene Refactor Rename");
                    var oldName = transform.name;
                    transform.name = suggestedName;
                    report.AddRename(
                        $"{suggestedName}",
                        transform.gameObject,
                        $"{oldName} → {suggestedName}");
                }
            }

            for (var i = 0; i < transform.childCount; i++)
                RenameRecursive(transform.GetChild(i), report);
        }

        static string SuggestName(GameObject gameObject)
        {
            var prefabName = GetPrefabAssetName(gameObject);
            if (!string.IsNullOrWhiteSpace(prefabName))
                return prefabName;

            var componentName = GetPrimaryComponentName(gameObject);
            if (!string.IsNullOrWhiteSpace(componentName))
                return MakeUniqueSiblingName(gameObject.transform.parent, componentName);

            return MakeUniqueSiblingName(gameObject.transform.parent, "Object");
        }

        static string GetPrefabAssetName(GameObject gameObject)
        {
            if (!PrefabUtility.IsPartOfPrefabInstance(gameObject))
                return null;

            var source = PrefabUtility.GetCorrespondingObjectFromOriginalSource(gameObject);
            return source != null ? source.name : null;
        }

        static string GetPrimaryComponentName(GameObject gameObject)
        {
            if (gameObject.GetComponent<Camera>() != null)
                return "Camera";

            if (gameObject.GetComponent<Canvas>() != null)
                return "Canvas";

            if (gameObject.GetComponent<AudioSource>() != null)
            {
                var clip = gameObject.GetComponent<AudioSource>().clip;
                return clip != null ? clip.name : "AudioSource";
            }

            if (gameObject.GetComponent<Light>() is Light light)
                return light.type + "Light";

            if (gameObject.GetComponent<ParticleSystem>() != null)
                return "ParticleEffect";

            if (gameObject.GetComponent<Rigidbody>() != null || gameObject.GetComponent<Rigidbody2D>() != null)
                return "PhysicsObject";

            var meshFilter = gameObject.GetComponent<MeshFilter>();
            if (meshFilter != null && meshFilter.sharedMesh != null)
                return meshFilter.sharedMesh.name;

            var spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
            if (spriteRenderer != null && spriteRenderer.sprite != null)
                return spriteRenderer.sprite.name;

            var behaviour = gameObject.GetComponents<MonoBehaviour>()
                .FirstOrDefault(component => component != null);
            if (behaviour != null)
                return behaviour.GetType().Name;

            var collider = gameObject.GetComponents<Collider>()
                .FirstOrDefault(component => component != null);
            if (collider != null)
                return collider.GetType().Name;

            return null;
        }

        static string MakeUniqueSiblingName(Transform parent, string baseName)
        {
            baseName = SanitizeName(baseName);
            if (parent == null)
                return baseName;

            if (!parent.Cast<Transform>().Any(child => child.name == baseName))
                return baseName;

            for (var index = 2; index < 1000; index++)
            {
                var candidate = $"{baseName}_{index}";
                if (!parent.Cast<Transform>().Any(child => child.name == candidate))
                    return candidate;
            }

            return baseName;
        }

        static string SanitizeName(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return "Object";

            var sanitized = value.Trim();
            foreach (var invalid in new[] { '/', '\\', ':', '*', '?', '"', '<', '>', '|' })
                sanitized = sanitized.Replace(invalid, '_');

            return sanitized;
        }
    }
}
