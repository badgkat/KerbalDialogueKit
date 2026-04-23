using System;

namespace KerbalDialogueKit.Core
{
    /// <summary>
    /// Optional callbacks fired at scene lifecycle events. All are nullable;
    /// the renderer skips any that are null.
    /// </summary>
    public sealed class SceneCallbacks
    {
        public Action<DialogueScene> OnSceneStart;
        public Action<int, DialogueLine> OnLineActivated;
        public Action<string, string> OnChoiceMade;  // (choiceId, value)
        public Action<DialogueScene> OnSceneEnd;
        public Action<DialogueScene> OnSceneCancelled;
    }
}
