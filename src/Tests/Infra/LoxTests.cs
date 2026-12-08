using System.Text;

namespace Lox;

public abstract class LoxTests : IDisposable
{
    internal static string NewLine { get; } = "\n";

    protected StreamWriter In { get; }
    protected StringWriter Out { get; }
    protected StringWriter Error { get; }
    protected Runner Runner { get; }

    public LoxTests()
    {
        var inStream = new MemoryStream();
        var inWriter = new StreamWriter(inStream);
        var inReader = new StreamReader(inStream, Encoding.UTF8);
        In = inWriter;

        Out = new StringWriter
        {
            NewLine = NewLine
        };
        Error = new StringWriter
        {
            NewLine = NewLine
        };
        Runner = new Runner(inReader, Out, Error);
    }

    public void Dispose()
    {
        In.Dispose();
        Out.Dispose();
        Error.Dispose();
        GC.SuppressFinalize(this);
    }
}
