namespace Lox.Lexing;

public class Lexer
{
    private readonly string _source;
    private readonly List<LexToken> _tokens = [];
    private readonly List<LexError> _errors = [];

    private int _start;
    private int _current;

    public Lexer(string source)
    {
        _source = source;
    }

    public LexResult Scan()
    {
        while (_current < _source.Length)
        {
            // Start next lexeme
            _start = _current;
            ScanNextToken();
        }

        _tokens.Add(new LexToken(LexTokenType.Eof, "", null, _source.Length));
        return new LexResult(_tokens, _errors);
    }

    private void ScanNextToken()
    {
        var c = MoveNextChar();
        switch (c)
        {
            case '\n': AddToken(LexTokenType.NewLine); break;
            case '(': AddToken(LexTokenType.LeftParenthesis); break;
            case ')': AddToken(LexTokenType.RightParenthesis); break;
            case '{': AddToken(LexTokenType.LeftBrace); break;
            case '}': AddToken(LexTokenType.RightBrace); break;
            case ',': AddToken(LexTokenType.Comma); break;
            case '.': AddToken(LexTokenType.Dot); break;
            case '-': AddToken(LexTokenType.Minus); break;
            case '+': AddToken(LexTokenType.Plus); break;
            case ';': AddToken(LexTokenType.Semicolon); break;
            case '*': AddToken(LexTokenType.Asterisk); break;
            case '!':
                if (PeekNextChar() == '=')
                {
                    MoveNextChar();
                    AddToken(LexTokenType.BangEqual);
                }
                else
                {
                    AddToken(LexTokenType.Bang);
                }
                break;
            case '=':
                if (PeekNextChar() == '=')
                {
                    MoveNextChar();
                    AddToken(LexTokenType.EqualEqual);
                }
                else
                {
                    AddToken(LexTokenType.Equal);
                }
                break;
            case '<':
                if (PeekNextChar() == '=')
                {
                    MoveNextChar();
                    AddToken(LexTokenType.LessEqual);
                }
                else
                {
                    AddToken(LexTokenType.Less);
                }
                break;
            case '>':
                if (PeekNextChar() == '=')
                {
                    MoveNextChar();
                    AddToken(LexTokenType.GreaterEqual);
                }
                else
                {
                    AddToken(LexTokenType.Greater);
                }
                break;
            default:
                AddError("Unexpected character");
                break;
        }
    }

    private char PeekNextChar()
    {
        if (_current >= _source.Length)
            return '\0';

        return _source[_current];
    }

    private char MoveNextChar()
    {
        var currentChar = _source[_current];
        _current++;
        return currentChar;
    }

    private void AddToken(LexTokenType type)
    {
        AddToken(type, null);
    }

    private void AddToken(LexTokenType type, object? literal)
    {
        var text = _source.Substring(_start, _current);
        _tokens.Add(new LexToken(type, text, literal, _start));
    }

    private void AddError(string error)
    {
        _errors.Add(new LexError(error, _start));
    }
}
