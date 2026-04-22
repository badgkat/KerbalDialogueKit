using System;
using System.Collections.Generic;
using System.Text;

namespace KerbalDialogueKit.Flags
{
    public enum TokenKind
    {
        Identifier,
        Value,
        OpEq, OpNeq, OpGt, OpLt, OpGte, OpLte,
        OpAnd, OpOr,
        KwIn,
        LParen, RParen,
        Comma,
        Eof
    }

    public struct Token
    {
        public TokenKind Kind;
        public string Text;

        public Token(TokenKind kind, string text)
        {
            Kind = kind;
            Text = text;
        }
    }

    /// <summary>
    /// Pure tokenizer for visibleIf expressions.
    /// Grammar:
    ///   expr   := or
    ///   or     := and ("||" and)*
    ///   and    := cmp ("&&" cmp)*
    ///   cmp    := ident op value | ident "in" "(" value ("," value)* ")"
    ///   ident  := [a-zA-Z_][a-zA-Z0-9_]*
    ///   value  := quoted string | bareword | number
    /// </summary>
    public static class FlagExpressionTokenizer
    {
        public static IEnumerable<Token> Tokenize(string input)
        {
            var tokens = new List<Token>();
            int i = 0;
            int n = input?.Length ?? 0;

            // State: after a comparison operator or KwIn or LParen or Comma, the next
            // word is a Value; after operators like && / || or at the start, a word is
            // an Identifier or keyword. This is a simple state flag.
            bool expectValue = false;

            while (i < n)
            {
                char c = input[i];
                if (char.IsWhiteSpace(c)) { i++; continue; }

                // Multi-char operators first
                if (i + 1 < n)
                {
                    string two = input.Substring(i, 2);
                    if (two == "==") { tokens.Add(new Token(TokenKind.OpEq, "==")); i += 2; expectValue = true; continue; }
                    if (two == "!=") { tokens.Add(new Token(TokenKind.OpNeq, "!=")); i += 2; expectValue = true; continue; }
                    if (two == ">=") { tokens.Add(new Token(TokenKind.OpGte, ">=")); i += 2; expectValue = true; continue; }
                    if (two == "<=") { tokens.Add(new Token(TokenKind.OpLte, "<=")); i += 2; expectValue = true; continue; }
                    if (two == "&&") { tokens.Add(new Token(TokenKind.OpAnd, "&&")); i += 2; expectValue = false; continue; }
                    if (two == "||") { tokens.Add(new Token(TokenKind.OpOr, "||")); i += 2; expectValue = false; continue; }
                }

                if (c == '>') { tokens.Add(new Token(TokenKind.OpGt, ">")); i++; expectValue = true; continue; }
                if (c == '<') { tokens.Add(new Token(TokenKind.OpLt, "<")); i++; expectValue = true; continue; }
                if (c == '(') { tokens.Add(new Token(TokenKind.LParen, "(")); i++; expectValue = true; continue; }
                if (c == ')') { tokens.Add(new Token(TokenKind.RParen, ")")); i++; expectValue = false; continue; }
                if (c == ',') { tokens.Add(new Token(TokenKind.Comma, ",")); i++; expectValue = true; continue; }

                if (c == '"')
                {
                    // Quoted value
                    i++;
                    var sb = new StringBuilder();
                    while (i < n && input[i] != '"')
                    {
                        if (input[i] == '\\' && i + 1 < n) { sb.Append(input[i + 1]); i += 2; }
                        else { sb.Append(input[i]); i++; }
                    }
                    if (i >= n) throw new FormatException("Unterminated quoted string in expression");
                    i++; // skip closing quote
                    tokens.Add(new Token(TokenKind.Value, sb.ToString()));
                    expectValue = false;
                    continue;
                }

                // Bareword — identifier, keyword, or value
                if (IsIdentStart(c))
                {
                    int start = i;
                    while (i < n && IsIdentChar(input[i])) i++;
                    string word = input.Substring(start, i - start);

                    if (!expectValue)
                    {
                        // It's an identifier or the "in" keyword
                        if (word == "in") { tokens.Add(new Token(TokenKind.KwIn, "in")); expectValue = true; }
                        else tokens.Add(new Token(TokenKind.Identifier, word));
                    }
                    else
                    {
                        tokens.Add(new Token(TokenKind.Value, word));
                        expectValue = false;
                    }
                    continue;
                }

                // Numeric bareword (starts with digit or minus)
                if (char.IsDigit(c) || c == '-')
                {
                    int start = i;
                    if (c == '-') i++;
                    while (i < n && (char.IsDigit(input[i]) || input[i] == '.')) i++;
                    string word = input.Substring(start, i - start);
                    tokens.Add(new Token(TokenKind.Value, word));
                    expectValue = false;
                    continue;
                }

                throw new FormatException($"Unexpected character '{c}' at position {i} in expression '{input}'");
            }

            tokens.Add(new Token(TokenKind.Eof, ""));
            return tokens;
        }

        private static bool IsIdentStart(char c) => char.IsLetter(c) || c == '_';
        private static bool IsIdentChar(char c) => char.IsLetterOrDigit(c) || c == '_';
    }
}
