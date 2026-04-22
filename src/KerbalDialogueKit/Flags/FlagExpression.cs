using System.Collections.Generic;

namespace KerbalDialogueKit.Flags
{
    /// <summary>
    /// AST node for a visibleIf expression. Evaluated against a FlagStore to produce
    /// a bool. Construction is parser-only; evaluation is pure given the flag snapshot.
    /// </summary>
    public abstract class FlagExpression
    {
        public abstract bool Evaluate(FlagStore flags);
    }

    public sealed class AlwaysTrueExpression : FlagExpression
    {
        public override bool Evaluate(FlagStore flags) => true;
    }

    public enum ComparisonOp
    {
        Equal, NotEqual, Greater, Less, GreaterOrEqual, LessOrEqual
    }

    public sealed class ComparisonExpression : FlagExpression
    {
        public string FlagName;
        public ComparisonOp Op;
        public string RightValue;

        public override bool Evaluate(FlagStore flags)
        {
            string left = flags.Get(FlagName) ?? string.Empty;
            switch (Op)
            {
                case ComparisonOp.Equal: return left == RightValue;
                case ComparisonOp.NotEqual: return left != RightValue;
                case ComparisonOp.Greater:
                case ComparisonOp.Less:
                case ComparisonOp.GreaterOrEqual:
                case ComparisonOp.LessOrEqual:
                    return CompareNumeric(left, RightValue, Op);
                default: return false;
            }
        }

        private static bool CompareNumeric(string a, string b, ComparisonOp op)
        {
            if (!double.TryParse(a, out var da)) return false;
            if (!double.TryParse(b, out var db)) return false;
            switch (op)
            {
                case ComparisonOp.Greater: return da > db;
                case ComparisonOp.Less: return da < db;
                case ComparisonOp.GreaterOrEqual: return da >= db;
                case ComparisonOp.LessOrEqual: return da <= db;
                default: return false;
            }
        }
    }

    public sealed class InListExpression : FlagExpression
    {
        public string FlagName;
        public List<string> Values = new List<string>();

        public override bool Evaluate(FlagStore flags)
        {
            string left = flags.Get(FlagName) ?? string.Empty;
            return Values.Contains(left);
        }
    }

    public sealed class AndExpression : FlagExpression
    {
        public FlagExpression Left;
        public FlagExpression Right;

        public override bool Evaluate(FlagStore flags) =>
            Left.Evaluate(flags) && Right.Evaluate(flags);
    }

    public sealed class OrExpression : FlagExpression
    {
        public FlagExpression Left;
        public FlagExpression Right;

        public override bool Evaluate(FlagStore flags) =>
            Left.Evaluate(flags) || Right.Evaluate(flags);
    }
}
