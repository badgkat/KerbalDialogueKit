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

        /// <summary>
        /// Called once by KerbalDialogueKitAddon at startup. Not for public use.
        /// </summary>
        internal static void Initialize(SceneRenderer sceneRenderer, FlagStore flags)
        {
            renderer = sceneRenderer;
            flagsRef = flags;
        }

        /// <summary>
        /// Current flag store. Flags survive across scene changes; persisted
        /// per-save by FlagScenario.
        /// </summary>
        public static FlagStore Flags => flagsRef;

        /// <summary>Add a scene to the end of the queue.</summary>
        public static void Enqueue(DialogueScene scene) => renderer?.Enqueue(scene);

        /// <summary>Add a scene to the front of the queue.</summary>
        public static void EnqueuePriority(DialogueScene scene) => renderer?.EnqueuePriority(scene);

        /// <summary>True if a scene is currently playing.</summary>
        public static bool IsPlaying() => renderer != null && renderer.IsPlaying;

        /// <summary>Number of scenes waiting in the queue (excluding any current).</summary>
        public static int QueueLength() => renderer?.QueueLength ?? 0;

        /// <summary>Drop all queued scenes. Does not cancel the current scene.</summary>
        public static void ClearQueue() => renderer?.ClearQueue();
    }
}
