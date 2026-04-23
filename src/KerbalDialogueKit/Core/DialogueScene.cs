using System.Collections.Generic;

namespace KerbalDialogueKit.Core
{
    /// <summary>
    /// A scene: title, up to two characters, and an ordered sequence of lines
    /// and choices. Scenes are constructed by consumers (either in code via
    /// the fluent API, or loaded from DIALOGUE_SCENE cfg nodes) and enqueued
    /// via DialogueKit.Enqueue.
    /// </summary>
    public sealed class DialogueScene
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public DialogueCharacter CharacterA { get; set; }
        public DialogueCharacter CharacterB { get; set; }
        public List<IDialogueItem> Items { get; } = new List<IDialogueItem>();
        public SceneCallbacks Callbacks { get; } = new SceneCallbacks();

        public DialogueScene() { }

        public DialogueScene(string id)
        {
            Id = id;
        }

        // ---- Fluent builder ----

        public DialogueScene WithTitle(string title)
        {
            Title = title;
            return this;
        }

        public DialogueScene WithCharacter(string slot, DialogueCharacter character)
        {
            character.Id = slot;
            if (slot == "A") CharacterA = character;
            else if (slot == "B") CharacterB = character;
            return this;
        }

        public DialogueScene AddLine(string speaker, string text, string animation = "idle", string visibleIf = null)
        {
            Items.Add(new DialogueLine
            {
                Speaker = speaker,
                Text = text,
                Animation = animation,
                VisibleIf = visibleIf
            });
            return this;
        }

        public DialogueScene AddChoice(string id, params DialogueChoiceOption[] options)
        {
            var choice = new DialogueChoice { Id = id };
            choice.Options.AddRange(options);
            Items.Add(choice);
            return this;
        }

        public DialogueScene OnSceneStart(System.Action<DialogueScene> cb)
        { Callbacks.OnSceneStart = cb; return this; }

        public DialogueScene OnLineActivated(System.Action<int, DialogueLine> cb)
        { Callbacks.OnLineActivated = cb; return this; }

        public DialogueScene OnChoiceMade(System.Action<string, string> cb)
        { Callbacks.OnChoiceMade = cb; return this; }

        public DialogueScene OnSceneEnd(System.Action<DialogueScene> cb)
        { Callbacks.OnSceneEnd = cb; return this; }

        public DialogueScene OnSceneCancelled(System.Action<DialogueScene> cb)
        { Callbacks.OnSceneCancelled = cb; return this; }
    }
}
