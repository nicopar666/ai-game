using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SceneRefactor
{
    /// <summary>
    /// Reports common scene performance issues without modifying assets.
    /// </summary>
    public sealed class PerformanceChecker : ISceneRefactorProcessor
    {
        const int HighPolyThreshold = 50000;
        const int MeshColliderWarningThreshold = 10;
        const int MaxDisabledObjectReports = 25;

        public string Key => "performance_checks";
        public string Name => "Performance Checks";
        public string Description => "Reports mesh collider overload, heavy meshes, shared materials, and disabled objects.";

        public void Process(SceneRefactorContext context)
        {
            var meshColliderCount = 0;
            var materialUsage = new Dictionary<Material, int>();
            var disabledObjects = new List<GameObject>();

            foreach (var transform in SceneRefactorUtility.EnumerateAllTransforms(context.RootObjects))
            {
                var gameObject = transform.gameObject;
                TrackDisabledObject(gameObject, disabledObjects);
                if (gameObject.GetComponent<MeshCollider>() != null)
                    meshColliderCount++;

                CheckPolyCount(gameObject, context.Report);
                TrackMaterials(gameObject, materialUsage);
            }

            if (meshColliderCount > MeshColliderWarningThreshold)
            {
                context.Report.AddWarning(
                    $"Scene has {meshColliderCount} MeshColliders",
                    detail: "Consider primitive colliders where possible.");
            }

            foreach (var pair in materialUsage.Where(entry => entry.Value >= 8))
            {
                context.Report.AddWarning(
                    $"Material used {pair.Value} times",
                    detail: pair.Key != null ? pair.Key.name : "Unknown material");
            }

            foreach (var disabledObject in disabledObjects.Take(MaxDisabledObjectReports))
            {
                context.Report.AddWarning("Disabled object", disabledObject, "May be unnecessary.");
            }

            if (disabledObjects.Count > MaxDisabledObjectReports)
            {
                context.Report.AddWarning(
                    $"{disabledObjects.Count - MaxDisabledObjectReports} more disabled objects not shown",
                    detail: "Use the search bar to inspect disabled objects manually.");
            }
        }

        static void TrackDisabledObject(GameObject gameObject, List<GameObject> disabledObjects)
        {
            if (!gameObject.activeInHierarchy || !gameObject.activeSelf)
                disabledObjects.Add(gameObject);
        }

        static void CheckPolyCount(GameObject gameObject, SceneRefactorReport report)
        {
            var meshFilter = gameObject.GetComponent<MeshFilter>();
            if (meshFilter == null || meshFilter.sharedMesh == null)
                return;

            var vertexCount = meshFilter.sharedMesh.vertexCount;
            if (vertexCount >= HighPolyThreshold)
            {
                report.AddWarning(
                    $"High poly mesh ({vertexCount:N0} verts)",
                    gameObject,
                    meshFilter.sharedMesh.name);
            }
        }

        static void TrackMaterials(GameObject gameObject, Dictionary<Material, int> materialUsage)
        {
            var renderer = gameObject.GetComponent<Renderer>();
            if (renderer == null)
                return;

            foreach (var material in renderer.sharedMaterials)
            {
                if (material == null)
                    continue;

                materialUsage.TryGetValue(material, out var count);
                materialUsage[material] = count + 1;
            }
        }
    }
}
