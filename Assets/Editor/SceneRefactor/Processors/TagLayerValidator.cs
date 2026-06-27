using UnityEditorInternal;
using UnityEngine;

namespace SceneRefactor
{
    /// <summary>
    /// Reports objects using default or suspicious tags and layers.
    /// </summary>
    public sealed class TagLayerValidator : ISceneRefactorProcessor
    {
        public string Key => "tag_layer_validation";
        public string Name => "Validate Tags And Layers";
        public string Description => "Flags gameplay objects still using Untagged or the default layer.";

        public void Process(SceneRefactorContext context)
        {
            foreach (var transform in SceneRefactorUtility.EnumerateAllTransforms(context.RootObjects))
            {
                ValidateTagsAndLayers(transform.gameObject, context.Report);
            }
        }

        static void ValidateTagsAndLayers(GameObject gameObject, SceneRefactorReport report)
        {
            if (gameObject.CompareTag("Untagged") && HasGameplayRole(gameObject))
                report.AddWarning("Uses Untagged tag", gameObject, "This object looks gameplay-related.");

            if (!IsValidTag(gameObject.tag))
                report.AddWarning($"Invalid tag '{gameObject.tag}'", gameObject);

            if (gameObject.layer == 0 && HasGameplayRole(gameObject))
                report.AddWarning("Uses default layer", gameObject, "Consider assigning a gameplay layer.");

            var layerName = LayerMask.LayerToName(gameObject.layer);
            if (string.IsNullOrEmpty(layerName))
                report.AddWarning($"Unnamed layer index {gameObject.layer}", gameObject);
        }

        static bool HasGameplayRole(GameObject gameObject)
        {
            return gameObject.GetComponent<Collider>() != null ||
                   gameObject.GetComponent<Rigidbody>() != null ||
                   gameObject.GetComponent<Rigidbody2D>() != null ||
                   gameObject.GetComponent<MonoBehaviour>() != null ||
                   gameObject.GetComponent<Renderer>() != null;
        }

        static bool IsValidTag(string tag)
        {
            if (tag == "Untagged" || tag == "Respawn" || tag == "Finish" || tag == "EditorOnly" || tag == "MainCamera" || tag == "Player" || tag == "GameController")
                return true;

            foreach (var definedTag in InternalEditorUtility.tags)
            {
                if (definedTag == tag)
                    return true;
            }

            return false;
        }
    }
}
