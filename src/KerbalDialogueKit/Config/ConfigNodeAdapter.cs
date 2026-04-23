using System.Collections.Generic;

namespace KerbalDialogueKit.Config
{
    /// <summary>
    /// Wraps a KSP ConfigNode in the ISceneNode interface so DialogueSceneLoader
    /// can parse it without depending on UnityEngine directly.
    /// </summary>
    internal sealed class ConfigNodeAdapter : ISceneNode
    {
        private readonly ConfigNode node;

        public ConfigNodeAdapter(ConfigNode node) { this.node = node; }

        public string GetValue(string key) => node.HasValue(key) ? node.GetValue(key) : null;

        public IEnumerable<ISceneNode> GetChildren(string name)
        {
            foreach (ConfigNode child in node.GetNodes(name))
                yield return new ConfigNodeAdapter(child);
        }

        public IEnumerable<(string Name, ISceneNode Node)> AllChildren()
        {
            foreach (ConfigNode child in node.nodes)
                yield return (child.name, new ConfigNodeAdapter(child));
        }
    }
}
