using System;
using System.Collections.Generic;
using KerbalDialogueKit.Flags;
using KerbalDialogueKit.Rendering;

namespace KerbalDialogueKit.Core
{
    /// <summary>
    /// Public static entry point. Consumer mods call these methods to
    /// interact with KerbalDialogueKit.
    /// </summary>
    public static class DialogueKit
    {
        private static SceneRenderer renderer;
        private static FlagStore flagsRef;
        private static readonly Dictionary<string, DialogueScene> registry =
            new Dictionary<string, DialogueScene>();

        public static event Action<string, string, string> OnAnyChoiceMade;
        public static event Action<string> OnAnySceneEnded;

        internal static void RaiseChoiceMade(string sceneId, string choiceId, string value) =>
            OnAnyChoiceMade?.Invoke(sceneId, choiceId, value);

        internal static void RaiseSceneEnded(string sceneId) =>
            OnAnySceneEnded?.Invoke(sceneId);

        /// <summary>
        /// Called once by KerbalDialogueKitAddon at startup. Not for public use.
        /// </summary>
        internal static void Initialize(SceneRenderer sceneRenderer, FlagStore flags)
        {
            renderer = sceneRenderer;
            flagsRef = flags;
        }

        /// <summary>Current flag store. Persisted per-save by FlagScenario.</summary>
        public static FlagStore Flags => flagsRef;

        /// <summary>Add a scene to the end of the queue.</summary>
        public static void Enqueue(DialogueScene scene) => renderer?.Enqueue(scene);

        /// <summary>Add a scene to the front of the queue.</summary>
        public static void EnqueuePriority(DialogueScene scene) => renderer?.EnqueuePriority(scene);

        /// <summary>True if a scene is currently playing.</summary>
        public static bool IsPlaying() => renderer != null && renderer.IsPlaying;

        /// <summary>Number of scenes waiting in the queue (excluding any current).</summary>
        public static int QueueLength() => renderer?.QueueLength ?? 0;

        /// <summary>Drop all queued scenes. The current scene continues.</summary>
        public static void ClearQueue() => renderer?.ClearQueue();

        // ---- Registry / config scenes ----

        /// <summary>
        /// Register a scene for later lookup by Id. Called by the addon as it
        /// loads DIALOGUE_SCENE cfg nodes; consumers can also register scenes
        /// they build in code.
        /// </summary>
        public static void Register(DialogueScene scene)
        {
            if (string.IsNullOrEmpty(scene?.Id)) return;
            registry[scene.Id] = scene;
        }

        /// <summary>True if a scene with this id is registered.</summary>
        public static bool HasScene(string id) => registry.ContainsKey(id);

        /// <summary>
        /// Enqueue a previously-registered scene by id. Returns false if no
        /// scene with that id was registered. Callbacks is optional; when
        /// non-null, it replaces any set via the fluent builder on the
        /// registered template.
        /// </summary>
        public static bool EnqueueById(string id, SceneCallbacks callbacks = null)
        {
            if (!registry.TryGetValue(id, out var template)) return false;

            var scene = CloneScene(template);
            if (callbacks != null)
            {
                scene.Callbacks.OnSceneStart = callbacks.OnSceneStart;
                scene.Callbacks.OnLineActivated = callbacks.OnLineActivated;
                scene.Callbacks.OnChoiceMade = callbacks.OnChoiceMade;
                scene.Callbacks.OnSceneEnd = callbacks.OnSceneEnd;
                scene.Callbacks.OnSceneCancelled = callbacks.OnSceneCancelled;
            }
            Enqueue(scene);
            return true;
        }

        private static DialogueScene CloneScene(DialogueScene source)
        {
            var clone = new DialogueScene(source.Id) { Title = source.Title };
            clone.CharacterA = source.CharacterA;
            clone.CharacterB = source.CharacterB;
            foreach (var item in source.Items) clone.Items.Add(item);
            return clone;
        }
    }
}
