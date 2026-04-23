namespace KerbalDialogueKit.Core
{
    /// <summary>
    /// One speaker slot in a scene. Id is the slot label ("A" or "B");
    /// Name is the display name, PortraitModel is the KSP instructor model path
    /// (e.g. "Instructor_Gene"), Color is in KSP hex format ("#FFxxxxxx").
    /// </summary>
    public sealed class DialogueCharacter
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string PortraitModel { get; set; }
        public string Color { get; set; } = "#FFFFFFFF";
        public string Animation { get; set; } = "idle";
    }
}
