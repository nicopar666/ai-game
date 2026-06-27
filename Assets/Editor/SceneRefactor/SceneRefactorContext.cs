using UnityEngine;
using UnityEngine.SceneManagement;

namespace SceneRefactor
{
    /// <summary>
    /// Shared state passed to every refactor processor for the active scene.
    /// </summary>
    public sealed class SceneRefactorContext
    {
        public Scene Scene { get; }
        public SceneRefactorReport Report { get; }
        public GameObject[] RootObjects { get; }

        public SceneRefactorContext(Scene scene, SceneRefactorReport report)
        {
            Scene = scene;
            Report = report;
            RootObjects = scene.GetRootGameObjects();
        }
    }
}
