using System.Collections.Generic;
using System.Linq;
using KerbalDialogueKit.Flags;
using Xunit;

namespace KerbalDialogueKit.Tests
{
    public class FlagExpressionTokenizerTests
    {
        private static List<TokenKind> Kinds(string input)
        {
            return FlagExpressionTokenizer.Tokenize(input).Select(t => t.Kind).ToList();
        }

        private static List<string> Texts(string input)
        {
            return FlagExpressionTokenizer.Tokenize(input).Select(t => t.Text).ToList();
        }

        [Fact]
        public void EmptyInputYieldsOnlyEof()
        {
            Assert.Equal(new[] { TokenKind.Eof }, Kinds(""));
        }

        [Fact]
        public void WhitespaceOnlyYieldsOnlyEof()
        {
            Assert.Equal(new[] { TokenKind.Eof }, Kinds("   \t  "));
        }

        [Fact]
        public void SimpleEquality()
        {
            Assert.Equal(
                new[] { TokenKind.Identifier, TokenKind.OpEq, TokenKind.Value, TokenKind.Eof },
                Kinds("mood == Enthusiastic"));
        }

        [Fact]
        public void AllComparisonOperators()
        {
            Assert.Equal(TokenKind.OpEq, FlagExpressionTokenizer.Tokenize("a == b").ElementAt(1).Kind);
            Assert.Equal(TokenKind.OpNeq, FlagExpressionTokenizer.Tokenize("a != b").ElementAt(1).Kind);
            Assert.Equal(TokenKind.OpGte, FlagExpressionTokenizer.Tokenize("a >= b").ElementAt(1).Kind);
            Assert.Equal(TokenKind.OpLte, FlagExpressionTokenizer.Tokenize("a <= b").ElementAt(1).Kind);
            Assert.Equal(TokenKind.OpGt, FlagExpressionTokenizer.Tokenize("a > b").ElementAt(1).Kind);
            Assert.Equal(TokenKind.OpLt, FlagExpressionTokenizer.Tokenize("a < b").ElementAt(1).Kind);
        }

        [Fact]
        public void LogicalAndOr()
        {
            Assert.Equal(
                new[] {
                    TokenKind.Identifier, TokenKind.OpEq, TokenKind.Value,
                    TokenKind.OpAnd,
                    TokenKind.Identifier, TokenKind.OpEq, TokenKind.Value,
                    TokenKind.Eof },
                Kinds("a == 1 && b == 2"));

            Assert.Equal(
                new[] {
                    TokenKind.Identifier, TokenKind.OpEq, TokenKind.Value,
                    TokenKind.OpOr,
                    TokenKind.Identifier, TokenKind.OpEq, TokenKind.Value,
                    TokenKind.Eof },
                Kinds("a == 1 || b == 2"));
        }

        [Fact]
        public void InOperatorWithList()
        {
            Assert.Equal(
                new[] {
                    TokenKind.Identifier, TokenKind.KwIn,
                    TokenKind.LParen,
                    TokenKind.Value, TokenKind.Comma, TokenKind.Value,
                    TokenKind.RParen, TokenKind.Eof },
                Kinds("mood in (Enthusiastic, Supportive)"));
        }

        [Fact]
        public void TokenTextIsPreserved()
        {
            var texts = Texts("mood == Enthusiastic");
            Assert.Equal(new[] { "mood", "==", "Enthusiastic", "" }, texts);
        }

        [Fact]
        public void QuotedValuePreservesInnerSpaces()
        {
            var tokens = FlagExpressionTokenizer.Tokenize("name == \"Dr. Sidmund\"").ToList();
            Assert.Equal(TokenKind.Value, tokens[2].Kind);
            Assert.Equal("Dr. Sidmund", tokens[2].Text);
        }

        [Fact]
        public void NumericValuesRemainAsText()
        {
            var tokens = FlagExpressionTokenizer.Tokenize("score > 5").ToList();
            Assert.Equal(TokenKind.Value, tokens[2].Kind);
            Assert.Equal("5", tokens[2].Text);
        }
    }
}
