using System.Collections.Generic;

namespace KerbalDialogueKit.Core
{
    /// <summary>
    /// A pause point in a scene presenting 2-4 option cards. When the player
    /// selects one, the flag named Id is set to the chosen option's Value, and
    /// the scene resumes. Subsequent lines' VisibleIf can check this flag.
    /// </summary>
    public sealed class DialogueChoice : IDialogueItem
    {
        public string Id { get; set; }
        public string Prompt { get; set; }
        public List<DialogueChoiceOption> Options { get; } = new List<DialogueChoiceOption>();
    }
}
