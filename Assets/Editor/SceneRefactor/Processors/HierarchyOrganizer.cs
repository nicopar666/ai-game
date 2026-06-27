using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SceneRefactor
{
    /// <summary>
    /// Groups root-level scene objects into standard hierarchy folders.
    /// </summary>
    public sealed class HierarchyOrganizer : ISceneRefactorProcessor
    {
        public string Key => "hierarchy_organizer";
        public string Name => "Organize Hierarchy";
        public string Description => "Creates standard root folders and moves matching objects into Environment, UI, NPCs, and more.";

        public void Process(SceneRefactorContext context)
        {
            var folders = EnsureFolderRoots(context.Scene, context.Report);
            var roots = new List<Transform>();

            foreach (var root in context.RootObjects)
            {
                if (IsOrganizerFolder(root))
                    continue;

                roots.Add(root.transform);
            }

            foreach (var root in roots)
            {
                var folderName = ResolveFolderName(root.gameObject);
                if (string.IsNullOrEmpty(folderName) || !folders.TryGetValue(folderName, out var folder))
                    continue;

                if (root.parent == folder)
                    continue;

                Undo.SetTransformParent(root, folder, "Scene Refactor Organize");
                reportMove(context.Report, root, folderName);
            }
        }

        static Dictionary<string, Transform> EnsureFolderRoots(Scene scene, SceneRefactorReport report)
        {
            var folders = new Dictionary<string, Transform>(StringComparer.Ordinal);

            foreach (var folderName in SceneRefactorUtility.FolderNames)
            {
                var existing = FindRootFolder(scene, folderName);
                if (existing != null)
                {
                    folders[folderName] = existing;
                    continue;
                }

                var folderObject = new GameObject(folderName);
                Undo.RegisterCreatedObjectUndo(folderObject, "Scene Refactor Create Folder");
                SceneManager.MoveGameObjectToScene(folderObject, scene);
                folders[folderName] = folderObject.transform;
                report.AddMove($"Created folder '{folderName}'", folderObject);
            }

            return folders;
        }

        static Transform FindRootFolder(Scene scene, string folderName)
        {
            foreach (var root in scene.GetRootGameObjects())
            {
                if (root.name == folderName && root.transform.childCount >= 0)
                    return root.transform;
            }

            return null;
        }

        static bool IsOrganizerFolder(GameObject gameObject)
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

        static string ResolveFolderName(GameObject gameObject)
        {
            var name = gameObject.name;

            if (gameObject.GetComponent<Canvas>() != null ||
                gameObject.GetComponent<GraphicRaycaster>() != null ||
                gameObject.GetComponent<CanvasScaler>() != null ||
                SceneRefactorUtility.ContainsAny(name, "UI", "HUD", "Canvas"))
                return "UI";

            if (gameObject.GetComponent<AudioSource>() != null || gameObject.GetComponent<AudioListener>() != null)
                return "Audio";

            if (gameObject.GetComponent<Light>() != null)
                return "Lighting";

            if (gameObject.GetComponent<ParticleSystem>() != null)
                return "Effects";

            if (SceneRefactorUtility.ContainsAny(name, "Spawn", "Spawner", "SpawnPoint"))
                return "Spawn Points";

            if (SceneRefactorUtility.ContainsAny(name, "Manager", "Controller", "Director", "System") ||
                name.EndsWith("Manager", StringComparison.OrdinalIgnoreCase))
                return "Managers";

            if (gameObject.CompareTag("Enemy") ||
                SceneRefactorUtility.ContainsAny(name, "Enemy", "Boss", "Hostile"))
                return "Enemies";

            if (gameObject.GetComponent<NpcChat>() != null ||
                SceneRefactorUtility.ContainsAny(name, "NPC", "Npc", "Merchant", "Villager"))
                return "NPCs";

            if (gameObject.isStatic ||
                SceneRefactorUtility.ContainsAny(name, "Terrain", "Ground", "Floor", "Wall", "Environment", "Building", "Tree", "Rock"))
                return "Environment";

            if (gameObject.GetComponent<MeshRenderer>() != null ||
                gameObject.GetComponent<SpriteRenderer>() != null ||
                gameObject.GetComponent<Collider>() != null ||
                gameObject.GetComponent<Rigidbody>() != null)
                return "Props";

            return null;
        }

        static void reportMove(SceneRefactorReport report, Transform moved, string folderName)
        {
            report.AddMove(moved.name, moved.gameObject, $"Moved to {folderName}");
        }
    }
}
