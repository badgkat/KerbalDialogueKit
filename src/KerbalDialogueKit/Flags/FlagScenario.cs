using System;
using UnityEngine;

namespace KerbalDialogueKit.Flags
{
    /// <summary>
    /// Per-save persistence for the FlagStore. Loaded in Career, Science, and
    /// Sandbox so flag-driven dialogue can be used in any save mode.
    /// </summary>
    [KSPScenario(
        ScenarioCreationOptions.AddToAllGames,
        GameScenes.SPACECENTER, GameScenes.FLIGHT, GameScenes.TRACKSTATION, GameScenes.EDITOR)]
    public sealed class FlagScenario : ScenarioModule
    {
        public static FlagScenario Instance { get; private set; }
        public FlagStore Flags { get; } = new FlagStore();

        public override void OnAwake()
        {
            base.OnAwake();
            Instance = this;
        }

        public override void OnLoad(ConfigNode node)
        {
            base.OnLoad(node);
            Flags.Clear();
            var flagsNode = node.GetNode("FLAGS");
            if (flagsNode == null) return;
            foreach (ConfigNode.Value v in flagsNode.values)
            {
                Flags.Set(v.name, v.value);
            }
        }

        public override void OnSave(ConfigNode node)
        {
            base.OnSave(node);
            var flagsNode = node.AddNode("FLAGS");
            foreach (var key in Flags.Keys)
            {
                flagsNode.AddValue(key, Flags.Get(key));
            }
        }
    }
}
