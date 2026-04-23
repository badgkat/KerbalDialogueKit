using KerbalDialogueKit.Core;
using Xunit;

namespace KerbalDialogueKit.Tests
{
    public class DialogueSceneBuilderTests
    {
        private DialogueCharacter CharA() => new DialogueCharacter
        {
            Name = "Wernher",
            PortraitModel = "Instructor_Wernher",
            Color = "#FF82B4E8"
        };

        private DialogueCharacter CharB() => new DialogueCharacter
        {
            Name = "Gus",
            PortraitModel = "Strategy_MechanicGuy",
            Color = "#FFFFC078"
        };

        [Fact]
        public void EmptySceneHasNoItems()
        {
            var scene = new DialogueScene("empty");
            Assert.Empty(scene.Items);
        }

        [Fact]
        public void WithCharacterAssignsSlot()
        {
            var scene = new DialogueScene()
                .WithCharacter("A", CharA())
                .WithCharacter("B", CharB());

            Assert.Equal("Wernher", scene.CharacterA.Name);
            Assert.Equal("Gus", scene.CharacterB.Name);
            Assert.Equal("A", scene.CharacterA.Id);
            Assert.Equal("B", scene.CharacterB.Id);
        }

        [Fact]
        public void AddLineAppendsDialogueLine()
        {
            var scene = new DialogueScene()
                .AddLine("A", "Hello.");
            Assert.Single(scene.Items);
            var line = (DialogueLine)scene.Items[0];
            Assert.Equal("A", line.Speaker);
            Assert.Equal("Hello.", line.Text);
            Assert.Equal("idle", line.Animation);
            Assert.Null(line.VisibleIf);
        }

        [Fact]
        public void AddLineRespectsVisibleIf()
        {
            var scene = new DialogueScene()
                .AddLine("A", "Only if.", visibleIf: "mood == Enthusiastic");
            var line = (DialogueLine)scene.Items[0];
            Assert.Equal("mood == Enthusiastic", line.VisibleIf);
        }

        [Fact]
        public void AddChoiceAppendsDialogueChoice()
        {
            var scene = new DialogueScene()
                .AddChoice("approach",
                    new DialogueChoiceOption { Value = "safe", Text = "Play it safe" },
                    new DialogueChoiceOption { Value = "bold", Text = "Go for it" });
            Assert.Single(scene.Items);
            var choice = (DialogueChoice)scene.Items[0];
            Assert.Equal("approach", choice.Id);
            Assert.Equal(2, choice.Options.Count);
            Assert.Equal("safe", choice.Options[0].Value);
            Assert.Equal("bold", choice.Options[1].Value);
        }

        [Fact]
        public void ItemsOrderedAsBuilt()
        {
            var scene = new DialogueScene()
                .AddLine("A", "First")
                .AddChoice("c", new DialogueChoiceOption { Value = "x", Text = "X" })
                .AddLine("A", "Third");
            Assert.Equal(3, scene.Items.Count);
            Assert.IsType<DialogueLine>(scene.Items[0]);
            Assert.IsType<DialogueChoice>(scene.Items[1]);
            Assert.IsType<DialogueLine>(scene.Items[2]);
        }

        [Fact]
        public void CallbacksFluentApiStoresDelegates()
        {
            bool sceneStartCalled = false;
            var scene = new DialogueScene()
                .OnSceneStart(s => sceneStartCalled = true);
            scene.Callbacks.OnSceneStart?.Invoke(scene);
            Assert.True(sceneStartCalled);
        }
    }
}
