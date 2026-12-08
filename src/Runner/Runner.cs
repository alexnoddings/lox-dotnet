using System.Text;
using Lox.Lexing;

namespace Lox;

public class Runner
{
    private readonly TextReader _in;
    private readonly TextWriter _out;
    private readonly TextWriter _error;

    public bool Errored { get; private set; }

    public Runner(TextReader @in, TextWriter @out, TextWriter error)
    {
        _in = @in;
        _out = @out;
        _error = error;
    }

    public Runner() : this(Console.In, Console.Out, Console.Error)
    {
    }

    // Exit codes come from https://man.freebsd.org/cgi/man.cgi?query=sysexits
    public int Run(string[] args)
    {
        if (args.Length > 1)
        {
            _error.WriteLine("Usage: lox [script]");
            return 64;
        }

        if (args.Length == 1)
        {
            return RunFile(args[0]);
        }

        return RunPrompt();
    }

    internal int RunFile(string path)
    {
        if (!File.Exists(path))
        {
            _error.WriteLine("File not found: " + path);
            return 66;
        }

        var content = File.ReadAllText(path, Encoding.UTF8);
        RunCode(content);
        return Errored ? 65 : 0;
    }

    internal int RunPrompt()
    {
        _out.WriteLine("** lox REPL **");
        _out.WriteLine("Enter 'exit' or Ctrl-Z, then return to exit");
        while (true)
        {
            _out.Write(">> ");
            var line = _in.ReadLine();
            // ^Z (Ctrl-Z + return) will return null
            if (line is null || line.Equals("exit", StringComparison.Ordinal))
                break;

            RunCode(line);
            Errored = false;
        }

        return 0;
    }

    internal void RunCode(string code)
    {
        var scanner = new Lexer(code);
        var result = scanner.Scan();

        // Temp impl
        foreach (var token in result.Tokens)
        {
            _out.Write(token.Lexeme);
        }
    }

    internal void PrintError(int line, string message)
    {
        ReportError(line, "", message);
    }

    private void ReportError(int line, string where, string message)
    {
        _error.WriteLine("[line " + line + "] Error" + where + ": " + message);
        Errored = true;
    }

}
