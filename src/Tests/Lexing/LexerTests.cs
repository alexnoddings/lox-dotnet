using System.Diagnostics.CodeAnalysis;
using TUnit.Assertions.Enums;

namespace Lox.Lexing;

[RequiresUnreferencedCode("Required for IsEquivalentTo.")]
public class LexerTests
{
    [Test]
    // Simple tokens
    [Arguments("(", LexTokenType.LeftParenthesis)]
    [Arguments(")", LexTokenType.RightParenthesis)]
    [Arguments("{", LexTokenType.LeftBrace)]
    [Arguments("}", LexTokenType.RightBrace)]
    [Arguments(".", LexTokenType.Dot)]
    [Arguments(",", LexTokenType.Comma)]
    [Arguments("+", LexTokenType.Plus)]
    [Arguments("-", LexTokenType.Minus)]
    [Arguments(";", LexTokenType.Semicolon)]
    // [Arguments("/", TokenType.ForwardSlash)]
    [Arguments("*", LexTokenType.Asterisk)]
    // // Equality
    [Arguments("!", LexTokenType.Bang)]
    [Arguments("!=", LexTokenType.BangEqual)]
    [Arguments("=", LexTokenType.Equal)]
    [Arguments("==", LexTokenType.EqualEqual)]
    [Arguments(">", LexTokenType.Greater)]
    [Arguments(">=", LexTokenType.GreaterEqual)]
    [Arguments("<", LexTokenType.Less)]
    [Arguments("<=", LexTokenType.LessEqual)]
    // // Literals
    // [Arguments("thing", TokenType.Identifier)]
    // [Arguments("\"str\"", TokenType.String)]
    // [Arguments("42", TokenType.Number)]
    // // Keywords
    // [Arguments("and", TokenType.And)]
    // [Arguments("or", TokenType.Or)]
    // [Arguments("if", TokenType.If)]
    // [Arguments("else", TokenType.Else)]
    // [Arguments("true", TokenType.True)]
    // [Arguments("false", TokenType.False)]
    // [Arguments("var", TokenType.Var)]
    // [Arguments("fun", TokenType.Fun)]
    // [Arguments("return", TokenType.Return)]
    // [Arguments("for", TokenType.For)]
    // [Arguments("while", TokenType.While)]
    // [Arguments("class", TokenType.Class)]
    // [Arguments("super", TokenType.Super)]
    // [Arguments("this", TokenType.This)]
    // [Arguments("nil", TokenType.Nil)]
    // [Arguments("print", TokenType.Print)]
    // Misc
    [Arguments("\n", LexTokenType.NewLine)]
    public async Task Scan_HandlesEachLexeme(string lexeme, LexTokenType expectedType)
    {
        // Arrange
        var code = lexeme;
        var scanner = new Lexer(code);

        // Act
        var result = scanner.Scan();

        // Assert
        await Assert.That(result.Errors).IsEmpty();
        List<LexToken> expected =
        [
            new(expectedType, lexeme, null, 0),
            new(LexTokenType.Eof, "", null, lexeme.Length),
        ];
        await Assert.That(result.Tokens).IsEquivalentTo(expected, CollectionOrdering.Matching);
    }

    [Test]
    public async Task Scan_InvalidInput_ReturnsError()
    {
        // Arrange
        var code = "@";
        var scanner = new Lexer(code);

        // Act
        var result = scanner.Scan();

        // Assert
        List<LexError> expectedErrors =
        [
            new("Unexpected character", 0)
        ];
        await Assert.That(result.Errors).IsEquivalentTo(expectedErrors, CollectionOrdering.Matching);

        List<LexToken> expectedTokens =
        [
            new(LexTokenType.Eof, "", null, 1)
        ];
        await Assert.That(result.Tokens).IsEquivalentTo(expectedTokens, CollectionOrdering.Matching);
    }
}
