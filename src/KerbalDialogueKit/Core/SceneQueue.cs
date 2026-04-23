using System.Collections.Generic;

namespace KerbalDialogueKit.Core
{
    /// <summary>
    /// Queue of scenes awaiting playback. Enqueue appends; EnqueuePriority
    /// prepends. The renderer pulls one scene at a time.
    /// </summary>
    internal sealed class SceneQueue
    {
        private readonly LinkedList<DialogueScene> scenes = new LinkedList<DialogueScene>();

        public int Count => scenes.Count;
        public bool IsEmpty => scenes.Count == 0;

        public void Enqueue(DialogueScene scene)
        {
            scenes.AddLast(scene);
        }

        public void EnqueuePriority(DialogueScene scene)
        {
            scenes.AddFirst(scene);
        }

        public DialogueScene Dequeue()
        {
            if (scenes.First == null) return null;
            var scene = scenes.First.Value;
            scenes.RemoveFirst();
            return scene;
        }

        public void Clear()
        {
            scenes.Clear();
        }
    }
}
