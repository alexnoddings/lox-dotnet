namespace Lox;

public static class Program
{
    public static int Main(string[] args)
    {
        var runner = new Runner();
        return runner.Run(args);
    }
}
