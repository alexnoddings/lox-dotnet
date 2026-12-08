using System.Text;

namespace Lox;

public class Runner
{
    private readonly TextReader _in;
    private readonly TextWriter _out;
    private readonly TextWriter _error;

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

        RunPrompt();
        return 0;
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
        return 0;
    }

    internal void RunCode(string lox)
    {
        _ = _in;
        _ = lox;
    }

    internal void RunPrompt()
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
        }
    }
}
