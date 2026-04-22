using System;
using System.Collections.Generic;
using System.Linq;

namespace KerbalDialogueKit.Flags
{
    /// <summary>
    /// Recursive-descent parser for visibleIf expressions.
    /// Empty input returns AlwaysTrueExpression.
    /// </summary>
    public static class FlagExpressionParser
    {
        public static FlagExpression Parse(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return new AlwaysTrueExpression();

            var tokens = FlagExpressionTokenizer.Tokenize(input).ToList();
            int pos = 0;
            var expr = ParseOr(tokens, ref pos);
            if (tokens[pos].Kind != TokenKind.Eof)
                throw new FormatException($"Unexpected token '{tokens[pos].Text}' after expression end");
            return expr;
        }

        private static FlagExpression ParseOr(List<Token> tokens, ref int pos)
        {
            var left = ParseAnd(tokens, ref pos);
            while (tokens[pos].Kind == TokenKind.OpOr)
            {
                pos++;
                var right = ParseAnd(tokens, ref pos);
                left = new OrExpression { Left = left, Right = right };
            }
            return left;
        }

        private static FlagExpression ParseAnd(List<Token> tokens, ref int pos)
        {
            var left = ParseComparison(tokens, ref pos);
            while (tokens[pos].Kind == TokenKind.OpAnd)
            {
                pos++;
                var right = ParseComparison(tokens, ref pos);
                left = new AndExpression { Left = left, Right = right };
            }
            return left;
        }

        private static FlagExpression ParseComparison(List<Token> tokens, ref int pos)
        {
            if (tokens[pos].Kind != TokenKind.Identifier)
                throw new FormatException($"Expected flag name, got '{tokens[pos].Text}' ({tokens[pos].Kind})");
            string flagName = tokens[pos].Text;
            pos++;

            // "in" list
            if (tokens[pos].Kind == TokenKind.KwIn)
            {
                pos++;
                if (tokens[pos].Kind != TokenKind.LParen)
                    throw new FormatException("Expected '(' after 'in'");
                pos++;

                var values = new List<string>();
                if (tokens[pos].Kind != TokenKind.Value)
                    throw new FormatException("Expected value inside 'in' list");
                values.Add(tokens[pos].Text);
                pos++;

                while (tokens[pos].Kind == TokenKind.Comma)
                {
                    pos++;
                    if (tokens[pos].Kind != TokenKind.Value)
                        throw new FormatException("Expected value after ',' in 'in' list");
                    values.Add(tokens[pos].Text);
                    pos++;
                }

                if (tokens[pos].Kind != TokenKind.RParen)
                    throw new FormatException("Expected ')' closing 'in' list");
                pos++;

                return new InListExpression { FlagName = flagName, Values = values };
            }

            // comparison operator
            ComparisonOp op;
            switch (tokens[pos].Kind)
            {
                case TokenKind.OpEq: op = ComparisonOp.Equal; break;
                case TokenKind.OpNeq: op = ComparisonOp.NotEqual; break;
                case TokenKind.OpGt: op = ComparisonOp.Greater; break;
                case TokenKind.OpLt: op = ComparisonOp.Less; break;
                case TokenKind.OpGte: op = ComparisonOp.GreaterOrEqual; break;
                case TokenKind.OpLte: op = ComparisonOp.LessOrEqual; break;
                default:
                    throw new FormatException($"Expected comparison operator or 'in' after '{flagName}', got '{tokens[pos].Text}'");
            }
            pos++;

            if (tokens[pos].Kind != TokenKind.Value)
                throw new FormatException($"Expected value after operator, got '{tokens[pos].Text}'");
            string rightValue = tokens[pos].Text;
            pos++;

            return new ComparisonExpression { FlagName = flagName, Op = op, RightValue = rightValue };
        }
    }
}
