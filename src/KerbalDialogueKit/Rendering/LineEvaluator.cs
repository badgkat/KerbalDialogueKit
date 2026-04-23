using System.Collections.Generic;
using KerbalDialogueKit.Core;
using KerbalDialogueKit.Flags;

namespace KerbalDialogueKit.Rendering
{
    /// <summary>
    /// Filters scene items by their VisibleIf expression against the current
    /// flag state. DialogueChoice items always pass through; they are choice
    /// points, not flag-gated content.
    /// </summary>
    public static class LineEvaluator
    {
        public static bool IsVisible(IDialogueItem item, FlagStore flags)
        {
            if (item is DialogueChoice) return true;
            if (item is DialogueLine line)
            {
                if (string.IsNullOrWhiteSpace(line.VisibleIf)) return true;
                var expr = FlagExpressionParser.Parse(line.VisibleIf);
                return expr.Evaluate(flags);
            }
            return true;
        }

        public static IEnumerable<IDialogueItem> Filter(IEnumerable<IDialogueItem> items, FlagStore flags)
        {
            foreach (var item in items)
            {
                if (IsVisible(item, flags)) yield return item;
            }
        }
    }
}
