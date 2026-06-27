using System.Collections.Generic;
using UnityEditor;

namespace SceneRefactor
{
    /// <summary>
    /// Persists per-processor enable flags for the launcher window.
    /// </summary>
    public static class SceneRefactorSettings
    {
        const string Prefix = "SceneRefactor.Processor.";

        public static bool GetProcessorEnabled(string processorKey, bool defaultValue = true)
        {
            return EditorPrefs.GetBool(Prefix + processorKey, defaultValue);
        }

        public static void SetProcessorEnabled(string processorKey, bool enabled)
        {
            EditorPrefs.SetBool(Prefix + processorKey, enabled);
        }

        public static void SetAll(IReadOnlyList<ISceneRefactorProcessor> processors, bool enabled)
        {
            foreach (var processor in processors)
                SetProcessorEnabled(processor.Key, enabled);
        }
    }
}
