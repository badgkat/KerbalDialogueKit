using System.Linq;
using KerbalDialogueKit.Core;
using KerbalDialogueKit.Flags;
using KerbalDialogueKit.Rendering;
using Xunit;

namespace KerbalDialogueKit.Tests
{
    public class LineEvaluatorTests
    {
        [Fact]
        public void LineWithNoVisibleIfPasses()
        {
            var line = new DialogueLine { Text = "always" };
            var flags = new FlagStore();
            Assert.True(LineEvaluator.IsVisible(line, flags));
        }

        [Fact]
        public void LineWithEmptyVisibleIfPasses()
        {
            var line = new DialogueLine { Text = "always", VisibleIf = "" };
            var flags = new FlagStore();
            Assert.True(LineEvaluator.IsVisible(line, flags));
        }

        [Fact]
        public void LineWithMatchingVisibleIfPasses()
        {
            var line = new DialogueLine { Text = "happy", VisibleIf = "mood == Enthusiastic" };
            var flags = new FlagStore();
            flags.Set("mood", "Enthusiastic");
            Assert.True(LineEvaluator.IsVisible(line, flags));
        }

        [Fact]
        public void LineWithNonMatchingVisibleIfFails()
        {
            var line = new DialogueLine { Text = "happy", VisibleIf = "mood == Enthusiastic" };
            var flags = new FlagStore();
            flags.Set("mood", "Frustrated");
            Assert.False(LineEvaluator.IsVisible(line, flags));
        }

        [Fact]
        public void ChoiceItemsAlwaysVisible()
        {
            var choice = new DialogueChoice { Id = "x" };
            var flags = new FlagStore();
            Assert.True(LineEvaluator.IsVisible(choice, flags));
        }

        [Fact]
        public void FilterPreservesOrder()
        {
            var flags = new FlagStore();
            flags.Set("mood", "Enthusiastic");
            var items = new IDialogueItem[]
            {
                new DialogueLine { Text = "a", VisibleIf = "mood == Enthusiastic" },
                new DialogueLine { Text = "b", VisibleIf = "mood == Frustrated" },
                new DialogueLine { Text = "c" },
                new DialogueChoice { Id = "q" },
                new DialogueLine { Text = "d", VisibleIf = "mood == Enthusiastic" }
            };
            var kept = LineEvaluator.Filter(items, flags).ToList();
            Assert.Equal(4, kept.Count);
            Assert.Equal("a", ((DialogueLine)kept[0]).Text);
            Assert.Equal("c", ((DialogueLine)kept[1]).Text);
            Assert.IsType<DialogueChoice>(kept[2]);
            Assert.Equal("d", ((DialogueLine)kept[3]).Text);
        }
    }
}
