using System.Collections.Generic;
using KerbalDialogueKit.Config;
using KerbalDialogueKit.Core;
using Xunit;

namespace KerbalDialogueKit.Tests
{
    public class DialogueSceneLoaderTests
    {
        private static TestSceneNode MakeSceneNode()
        {
            var node = new TestSceneNode();
            node.SetValue("id", "test_scene");
            node.SetValue("title", "A Test Scene");

            var ca = new TestSceneNode();
            ca.SetValue("id", "A");
            ca.SetValue("name", "Wernher");
            ca.SetValue("model", "Instructor_Wernher");
            ca.SetValue("color", "#FF82B4E8");
            node.AddChild("CHARACTER", ca);

            var line1 = new TestSceneNode();
            line1.SetValue("speaker", "A");
            line1.SetValue("text", "Hello there.");
            node.AddChild("LINE", line1);

            var choice = new TestSceneNode();
            choice.SetValue("id", "approach");
            var opt1 = new TestSceneNode();
            opt1.SetValue("value", "safe");
            opt1.SetValue("text", "Play it safe");
            choice.AddChild("OPTION", opt1);
            var opt2 = new TestSceneNode();
            opt2.SetValue("value", "bold");
            opt2.SetValue("text", "Go for it");
            choice.AddChild("OPTION", opt2);
            node.AddChild("CHOICE", choice);

            var line2 = new TestSceneNode();
            line2.SetValue("speaker", "A");
            line2.SetValue("text", "Conservative choice.");
            line2.SetValue("visibleIf", "approach == safe");
            node.AddChild("LINE", line2);
            return node;
        }

        [Fact]
        public void LoadParsesId()
        {
            var scene = DialogueSceneLoader.Load(MakeSceneNode());
            Assert.Equal("test_scene", scene.Id);
            Assert.Equal("A Test Scene", scene.Title);
        }

        [Fact]
        public void LoadParsesCharacter()
        {
            var scene = DialogueSceneLoader.Load(MakeSceneNode());
            Assert.NotNull(scene.CharacterA);
            Assert.Equal("Wernher", scene.CharacterA.Name);
            Assert.Equal("Instructor_Wernher", scene.CharacterA.PortraitModel);
        }

        [Fact]
        public void LoadPreservesItemOrder()
        {
            var scene = DialogueSceneLoader.Load(MakeSceneNode());
            Assert.Equal(3, scene.Items.Count);
            Assert.IsType<DialogueLine>(scene.Items[0]);
            Assert.IsType<DialogueChoice>(scene.Items[1]);
            Assert.IsType<DialogueLine>(scene.Items[2]);
        }

        [Fact]
        public void LoadParsesChoiceOptions()
        {
            var scene = DialogueSceneLoader.Load(MakeSceneNode());
            var choice = (DialogueChoice)scene.Items[1];
            Assert.Equal("approach", choice.Id);
            Assert.Equal(2, choice.Options.Count);
            Assert.Equal("safe", choice.Options[0].Value);
            Assert.Equal("Play it safe", choice.Options[0].Text);
        }

        [Fact]
        public void LoadParsesVisibleIf()
        {
            var scene = DialogueSceneLoader.Load(MakeSceneNode());
            var line = (DialogueLine)scene.Items[2];
            Assert.Equal("approach == safe", line.VisibleIf);
        }
    }

    // Lightweight stand-in for KSP ConfigNode used only by tests.
    internal sealed class TestSceneNode : ISceneNode
    {
        private readonly Dictionary<string, string> values = new Dictionary<string, string>();
        private readonly List<(string Name, ISceneNode Node)> children = new List<(string, ISceneNode)>();

        public string GetValue(string key) => values.TryGetValue(key, out var v) ? v : null;
        public void SetValue(string key, string val) => values[key] = val;

        public IEnumerable<ISceneNode> GetChildren(string name)
        {
            foreach (var pair in children)
                if (pair.Name == name) yield return pair.Node;
        }

        public IEnumerable<(string Name, ISceneNode Node)> AllChildren() => children;

        public void AddChild(string name, ISceneNode node) => children.Add((name, node));
    }
}
