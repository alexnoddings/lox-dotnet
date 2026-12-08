namespace Lox.Lexing;

public class LexResult
{
    public List<LexToken> Tokens { get; }
    public List<LexError> Errors { get; }

    public LexResult(List<LexToken> tokens, List<LexError> errors)
    {
        Tokens = tokens;
        Errors = errors;
    }
}
