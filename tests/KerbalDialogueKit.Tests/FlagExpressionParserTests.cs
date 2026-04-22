using System;
using KerbalDialogueKit.Flags;
using Xunit;

namespace KerbalDialogueKit.Tests
{
    public class FlagExpressionParserTests
    {
        [Fact]
        public void EmptyStringParsesAsAlwaysTrue()
        {
            var expr = FlagExpressionParser.Parse("");
            Assert.IsType<AlwaysTrueExpression>(expr);
        }

        [Fact]
        public void SimpleEqualityParsesAsComparison()
        {
            var expr = FlagExpressionParser.Parse("mood == Enthusiastic") as ComparisonExpression;
            Assert.NotNull(expr);
            Assert.Equal("mood", expr.FlagName);
            Assert.Equal(ComparisonOp.Equal, expr.Op);
            Assert.Equal("Enthusiastic", expr.RightValue);
        }

        [Fact]
        public void AllComparisonOperators()
        {
            Assert.Equal(ComparisonOp.Equal, ((ComparisonExpression)FlagExpressionParser.Parse("a == b")).Op);
            Assert.Equal(ComparisonOp.NotEqual, ((ComparisonExpression)FlagExpressionParser.Parse("a != b")).Op);
            Assert.Equal(ComparisonOp.Greater, ((ComparisonExpression)FlagExpressionParser.Parse("a > b")).Op);
            Assert.Equal(ComparisonOp.Less, ((ComparisonExpression)FlagExpressionParser.Parse("a < b")).Op);
            Assert.Equal(ComparisonOp.GreaterOrEqual, ((ComparisonExpression)FlagExpressionParser.Parse("a >= b")).Op);
            Assert.Equal(ComparisonOp.LessOrEqual, ((ComparisonExpression)FlagExpressionParser.Parse("a <= b")).Op);
        }

        [Fact]
        public void InListParses()
        {
            var expr = FlagExpressionParser.Parse("mood in (Enthusiastic, Supportive)") as InListExpression;
            Assert.NotNull(expr);
            Assert.Equal("mood", expr.FlagName);
            Assert.Equal(new[] { "Enthusiastic", "Supportive" }, expr.Values);
        }

        [Fact]
        public void AndExpressionParses()
        {
            var expr = FlagExpressionParser.Parse("a == 1 && b == 2") as AndExpression;
            Assert.NotNull(expr);
            Assert.IsType<ComparisonExpression>(expr.Left);
            Assert.IsType<ComparisonExpression>(expr.Right);
        }

        [Fact]
        public void OrExpressionParses()
        {
            var expr = FlagExpressionParser.Parse("a == 1 || b == 2") as OrExpression;
            Assert.NotNull(expr);
        }

        [Fact]
        public void AndBindsTighterThanOr()
        {
            // "a && b || c && d" should parse as "(a && b) || (c && d)"
            var expr = FlagExpressionParser.Parse("a == 1 && b == 2 || c == 3 && d == 4") as OrExpression;
            Assert.NotNull(expr);
            Assert.IsType<AndExpression>(expr.Left);
            Assert.IsType<AndExpression>(expr.Right);
        }

        [Fact]
        public void MalformedExpressionThrows()
        {
            Assert.Throws<FormatException>(() => FlagExpressionParser.Parse("a =="));
            Assert.Throws<FormatException>(() => FlagExpressionParser.Parse("== b"));
            Assert.Throws<FormatException>(() => FlagExpressionParser.Parse("a in b"));
            Assert.Throws<FormatException>(() => FlagExpressionParser.Parse("a in ("));
        }
    }
}
