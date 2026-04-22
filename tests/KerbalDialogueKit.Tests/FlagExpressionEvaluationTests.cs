using KerbalDialogueKit.Flags;
using Xunit;

namespace KerbalDialogueKit.Tests
{
    public class FlagExpressionEvaluationTests
    {
        private FlagStore Store(params (string k, string v)[] kv)
        {
            var s = new FlagStore();
            foreach (var pair in kv) s.Set(pair.k, pair.v);
            return s;
        }

        [Fact]
        public void AlwaysTrueEvaluatesTrue()
        {
            var expr = FlagExpressionParser.Parse("");
            Assert.True(expr.Evaluate(new FlagStore()));
        }

        [Fact]
        public void EqualityTrue()
        {
            var s = Store(("mood", "Enthusiastic"));
            Assert.True(FlagExpressionParser.Parse("mood == Enthusiastic").Evaluate(s));
        }

        [Fact]
        public void EqualityFalse()
        {
            var s = Store(("mood", "Neutral"));
            Assert.False(FlagExpressionParser.Parse("mood == Enthusiastic").Evaluate(s));
        }

        [Fact]
        public void MissingFlagTreatedAsEmptyString()
        {
            var s = new FlagStore();
            Assert.True(FlagExpressionParser.Parse("mood != Enthusiastic").Evaluate(s));
            Assert.False(FlagExpressionParser.Parse("mood == Enthusiastic").Evaluate(s));
        }

        [Fact]
        public void NumericComparison()
        {
            var s = Store(("score", "7"));
            Assert.True(FlagExpressionParser.Parse("score > 5").Evaluate(s));
            Assert.False(FlagExpressionParser.Parse("score > 10").Evaluate(s));
            Assert.True(FlagExpressionParser.Parse("score >= 7").Evaluate(s));
            Assert.True(FlagExpressionParser.Parse("score <= 7").Evaluate(s));
            Assert.False(FlagExpressionParser.Parse("score < 7").Evaluate(s));
        }

        [Fact]
        public void InListMatch()
        {
            var s = Store(("mood", "Supportive"));
            Assert.True(FlagExpressionParser.Parse("mood in (Enthusiastic, Supportive)").Evaluate(s));
            Assert.False(FlagExpressionParser.Parse("mood in (Frustrated, Skeptical)").Evaluate(s));
        }

        [Fact]
        public void AndShortCircuits()
        {
            var s = Store(("a", "1"), ("b", "2"));
            Assert.True(FlagExpressionParser.Parse("a == 1 && b == 2").Evaluate(s));
            Assert.False(FlagExpressionParser.Parse("a == 1 && b == 99").Evaluate(s));
        }

        [Fact]
        public void OrShortCircuits()
        {
            var s = Store(("a", "99"), ("b", "2"));
            Assert.True(FlagExpressionParser.Parse("a == 1 || b == 2").Evaluate(s));
            Assert.False(FlagExpressionParser.Parse("a == 1 || b == 99").Evaluate(s));
        }

        [Fact]
        public void PrecedenceAndBeatsOr()
        {
            var s = Store(("a", "1"), ("b", "2"), ("c", "0"), ("d", "0"));
            // (a==1 && b==2) || (c==1 && d==1) → true || false → true
            Assert.True(FlagExpressionParser.Parse("a == 1 && b == 2 || c == 1 && d == 1").Evaluate(s));
        }

        [Fact]
        public void NumericComparisonAgainstNonNumericIsFalse()
        {
            var s = Store(("mood", "Enthusiastic"));
            Assert.False(FlagExpressionParser.Parse("mood > 5").Evaluate(s));
        }
    }
}
