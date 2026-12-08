using System.Diagnostics.CodeAnalysis;

namespace Lox.Lexing;

[SuppressMessage("Naming", "CA1720: Identifier contains type name")]
public enum LexTokenType
{
    // Simple tokens
    LeftParenthesis,
    RightParenthesis,
    LeftBrace,
    RightBrace,
    Dot,
    Comma,
    Plus,
    Minus,
    Semicolon,
    ForwardSlash,
    Asterisk,

    // Equality
    Bang,
    BangEqual,
    Equal,
    EqualEqual,
    Greater,
    GreaterEqual,
    Less,
    LessEqual,

    // Literals
    Identifier,
    String,
    Number,

    // Keywords
    And,
    Or,
    If,
    Else,
    True,
    False,
    Var,
    Fun,
    Return,
    For,
    While,
    Class,
    Super,
    This,
    Nil,
    Print,

    // Misc
    NewLine,
    Eof
}
