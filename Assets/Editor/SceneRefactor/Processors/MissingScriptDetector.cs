using UnityEditor;
using UnityEngine;

namespace SceneRefactor
{
    /// <summary>
    /// Reports every GameObject that contains missing MonoBehaviour references.
    /// </summary>
    public sealed class MissingScriptDetector : ISceneRefactorProcessor
    {
        public string Key => "missing_scripts";
        public string Name => "Detect Missing Scripts";
        public string Description => "Lists every GameObject with broken MonoBehaviour references.";

        public void Process(SceneRefactorContext context)
        {
            foreach (var transform in SceneRefactorUtility.EnumerateAllTransforms(context.RootObjects))
            {
                var missingCount = GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(transform.gameObject);
                if (missingCount <= 0)
                    continue;

                context.Report.AddMissingScript(
                    transform.name,
                    transform.gameObject,
                    $"{missingCount} missing script(s)");
            }
        }
    }
}
