// TagExpressionParser.cs - Parses and evaluates boolean tag expressions

namespace PlaywrightTestFramework.Core.Filtering;

/// <summary>
/// Parses and evaluates boolean tag expressions for test filtering.
/// Supports AND (&amp;), OR (|), NOT (!), parentheses, and tag inheritance.
/// 
/// Examples:
///   "smoke"              → tests tagged @smoke
///   "smoke &amp; P0"         → tests tagged both @smoke AND @P0
///   "smoke | regression" → tests tagged @smoke OR @regression
///   "!slow"              → tests NOT tagged @slow
///   "(smoke | P0) &amp; !wip" → (smoke OR P0) AND NOT wip
/// </summary>
public static class TagExpressionParser
{
    /// <summary>
    /// Evaluates a tag expression against a set of tags.
    /// </summary>
    /// <param name="expression">The boolean tag expression.</param>
    /// <param name="tags">The tags to evaluate against.</param>
    /// <returns>True if the tags satisfy the expression.</returns>
    public static bool Evaluate(string expression, IEnumerable<string> tags)
    {
        if (string.IsNullOrWhiteSpace(expression))
            return true;

        var tagSet = new HashSet<string>(tags, StringComparer.OrdinalIgnoreCase);
        var tokens = Tokenize(expression);
        var index = 0;
        return ParseOr(tokens, ref index, tagSet);
    }

    /// <summary>
    /// Filters a collection of tagged items by a tag expression.
    /// </summary>
    /// <typeparam name="T">Type of items to filter.</typeparam>
    /// <param name="items">Items to filter.</param>
    /// <param name="expression">Tag expression to filter by.</param>
    /// <param name="tagSelector">Function to extract tags from an item.</param>
    /// <returns>Items whose tags satisfy the expression.</returns>
    public static IEnumerable<T> Filter<T>(
        IEnumerable<T> items,
        string expression,
        Func<T, IEnumerable<string>> tagSelector)
    {
        if (string.IsNullOrWhiteSpace(expression))
            return items;

        return items.Where(item => Evaluate(expression, tagSelector(item)));
    }

    /// <summary>
    /// Validates that a tag expression is syntactically correct.
    /// </summary>
    /// <param name="expression">The expression to validate.</param>
    /// <returns>True if valid, false otherwise.</returns>
    public static bool IsValid(string expression)
    {
        if (string.IsNullOrWhiteSpace(expression))
            return true;

        try
        {
            var tokens = Tokenize(expression);
            var index = 0;
            ParseOr(tokens, ref index, new HashSet<string>());
            return index >= tokens.Count;
        }
        catch
        {
            return false;
        }
    }

    #region Parser (Recursive Descent)

    // Grammar:
    //   expr     → or_expr
    //   or_expr  → and_expr ("|" and_expr)*
    //   and_expr → not_expr ("&" not_expr)*
    //   not_expr → "!" not_expr | primary
    //   primary  → "(" or_expr ")" | TAG

    private static bool ParseOr(List<Token> tokens, ref int index, HashSet<string> tags)
    {
        var result = ParseAnd(tokens, ref index, tags);

        while (index < tokens.Count && tokens[index].Type == TokenType.Or)
        {
            index++; // consume |
            result = ParseAnd(tokens, ref index, tags) || result;
        }

        return result;
    }

    private static bool ParseAnd(List<Token> tokens, ref int index, HashSet<string> tags)
    {
        var result = ParseNot(tokens, ref index, tags);

        while (index < tokens.Count && tokens[index].Type == TokenType.And)
        {
            index++; // consume &
            result = ParseNot(tokens, ref index, tags) && result;
        }

        return result;
    }

    private static bool ParseNot(List<Token> tokens, ref int index, HashSet<string> tags)
    {
        if (index < tokens.Count && tokens[index].Type == TokenType.Not)
        {
            index++; // consume !
            return !ParseNot(tokens, ref index, tags);
        }

        return ParsePrimary(tokens, ref index, tags);
    }

    private static bool ParsePrimary(List<Token> tokens, ref int index, HashSet<string> tags)
    {
        if (index >= tokens.Count)
            throw new InvalidOperationException("Unexpected end of tag expression");

        var token = tokens[index];

        if (token.Type == TokenType.OpenParen)
        {
            index++; // consume (
            var result = ParseOr(tokens, ref index, tags);

            if (index >= tokens.Count || tokens[index].Type != TokenType.CloseParen)
                throw new InvalidOperationException("Missing closing parenthesis in tag expression");

            index++; // consume )
            return result;
        }

        if (token.Type == TokenType.Tag)
        {
            index++; // consume tag
            return tags.Contains(token.Value);
        }

        throw new InvalidOperationException($"Unexpected token: '{token.Value}' at position {index}");
    }

    #endregion

    #region Tokenizer

    private enum TokenType { Tag, And, Or, Not, OpenParen, CloseParen }

    private record Token(TokenType Type, string Value);

    private static List<Token> Tokenize(string expression)
    {
        var tokens = new List<Token>();
        var i = 0;

        while (i < expression.Length)
        {
            var c = expression[i];

            if (char.IsWhiteSpace(c))
            { i++; continue; }

            switch (c)
            {
                case '&':
                    tokens.Add(new Token(TokenType.And, "&"));
                    i++;
                    break;
                case '|':
                    tokens.Add(new Token(TokenType.Or, "|"));
                    i++;
                    break;
                case '!':
                    tokens.Add(new Token(TokenType.Not, "!"));
                    i++;
                    break;
                case '(':
                    tokens.Add(new Token(TokenType.OpenParen, "("));
                    i++;
                    break;
                case ')':
                    tokens.Add(new Token(TokenType.CloseParen, ")"));
                    i++;
                    break;
                case '@':
                    // Skip @ prefix on tags
                    i++;
                    break;
                default:
                    // Read tag name
                    var start = i;
                    while (i < expression.Length && IsTagChar(expression[i]))
                    {
                        i++;
                    }
                    if (i > start)
                    {
                        tokens.Add(new Token(TokenType.Tag, expression[start..i]));
                    }
                    break;
            }
        }

        return tokens;
    }

    private static bool IsTagChar(char c) =>
        char.IsLetterOrDigit(c) || c == '-' || c == '_' || c == '.';

    #endregion
}
