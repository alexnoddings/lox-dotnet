namespace Lox.Lexing;

public sealed record LexError(string Error, int Offset)
{
    public override string ToString()
    {
        return $"{Error} @ {Offset}";
    }
}
