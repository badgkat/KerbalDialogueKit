using System.Collections.Generic;
using KerbalDialogueKit.Core;

namespace KerbalDialogueKit.Config
{
    /// <summary>
    /// Lightweight abstraction over KSP's ConfigNode so loader logic stays
    /// testable without depending on UnityEngine. Real code wraps a
    /// KSP ConfigNode in ConfigNodeAdapter.
    /// </summary>
    public interface ISceneNode
    {
        string GetValue(string key);
        IEnumerable<ISceneNode> GetChildren(string name);
        IEnumerable<(string Name, ISceneNode Node)> AllChildren();
    }

    public static class DialogueSceneLoader
    {
        public static DialogueScene Load(ISceneNode node)
        {
            var scene = new DialogueScene(node.GetValue("id"))
                .WithTitle(node.GetValue("title"));

            foreach (var charNode in node.GetChildren("CHARACTER"))
            {
                var ch = new DialogueCharacter
                {
                    Id = charNode.GetValue("id"),
                    Name = charNode.GetValue("name"),
                    PortraitModel = charNode.GetValue("model"),
                    Color = charNode.GetValue("color") ?? "#FFFFFFFF",
                    Animation = charNode.GetValue("animation") ?? "idle"
                };
                if (ch.Id == "A") scene.CharacterA = ch;
                else if (ch.Id == "B") scene.CharacterB = ch;
            }

            foreach (var pair in node.AllChildren())
            {
                if (pair.Name == "LINE")
                {
                    var line = new DialogueLine
                    {
                        Speaker = pair.Node.GetValue("speaker"),
                        Text = pair.Node.GetValue("text") ?? "",
                        Animation = pair.Node.GetValue("animation") ?? "idle",
                        VisibleIf = pair.Node.GetValue("visibleIf")
                    };
                    scene.Items.Add(line);
                }
                else if (pair.Name == "CHOICE")
                {
                    var choice = new DialogueChoice
                    {
                        Id = pair.Node.GetValue("id"),
                        Prompt = pair.Node.GetValue("prompt")
                    };
                    foreach (var opt in pair.Node.GetChildren("OPTION"))
                    {
                        choice.Options.Add(new DialogueChoiceOption
                        {
                            Value = opt.GetValue("value"),
                            Text = opt.GetValue("text"),
                            Description = opt.GetValue("description")
                        });
                    }
                    scene.Items.Add(choice);
                }
            }

            return scene;
        }
    }
}
