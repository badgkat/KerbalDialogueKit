namespace KerbalDialogueKit.Core
{
    /// <summary>
    /// One line of dialogue. Speaker is the character slot id ("A" or "B").
    /// VisibleIf, if set, is a flag expression. If the expression evaluates
    /// false at scene build time, the line is skipped.
    /// </summary>
    public sealed class DialogueLine : IDialogueItem
    {
        public string Speaker { get; set; }
        public string Text { get; set; }
        public string Animation { get; set; }
        public string VisibleIf { get; set; }
        public string LineAudio { get; set; }
        public float LineLevel { get; set; }
    }
}
