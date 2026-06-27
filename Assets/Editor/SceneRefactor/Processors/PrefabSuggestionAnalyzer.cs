using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace SceneRefactor
{
    /// <summary>
    /// Finds repeated object structures that are good prefab candidates.
    /// </summary>
    public sealed class PrefabSuggestionAnalyzer : ISceneRefactorProcessor
    {
        public string Key => "prefab_suggestions";
        public string Name => "Suggest Prefabs";
        public string Description => "Finds repeated hierarchies that would make good prefab candidates.";

        public void Process(SceneRefactorContext context)
        {
            var signatures = new Dictionary<string, List<Transform>>();

            foreach (var transform in SceneRefactorUtility.EnumerateAllTransforms(context.RootObjects))
            {
                if (transform.childCount == 0 && transform.GetComponents<Component>().Length <= 1)
                    continue;

                var signature = BuildSignature(transform);
                if (!signatures.TryGetValue(signature, out var group))
                {
                    group = new List<Transform>();
                    signatures[signature] = group;
                }

                group.Add(transform);
            }

            foreach (var pair in signatures.Where(entry => entry.Value.Count >= 2))
            {
                var exampleName = pair.Value[0].name;
                var paths = pair.Value.Take(5).Select(item => SceneRefactorUtility.GetHierarchyPath(item));
                context.Report.AddSuggestion(
                    $"Prefab candidate: {exampleName}",
                    pair.Value[0].gameObject,
                    $"{pair.Value.Count} similar hierarchies. Examples: {string.Join(", ", paths)}");
            }
        }

        static string BuildSignature(Transform root)
        {
            var builder = new StringBuilder();
            BuildSignatureRecursive(root, builder, 0);
            return builder.ToString();
        }

        static void BuildSignatureRecursive(Transform transform, StringBuilder builder, int depth)
        {
            if (depth > 4)
                return;

            builder.Append('[').Append(transform.name).Append(':');

            var componentTypes = transform.GetComponents<Component>()
                .Where(component => component != null && component is not Transform)
                .Select(component => component.GetType().Name)
                .OrderBy(name => name);

            builder.Append(string.Join(",", componentTypes)).Append(']');

            for (var i = 0; i < transform.childCount; i++)
                BuildSignatureRecursive(transform.GetChild(i), builder, depth + 1);
        }
    }
}
