namespace Lox.Lexing;

public sealed record LexToken(LexTokenType Type, string Lexeme, object? Literal, int Offset)
{
    public override string ToString()
    {
        return Enum.GetName(Type)!;
    }
}
