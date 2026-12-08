using TUnit.Assertions.Conditions;
using TUnit.Assertions.Sources;

namespace Lox;

public static class LoxAssertionExtensions
{
    public static MemberAssertionResult<StringWriter> HasLines(this ValueAssertion<StringWriter> source, params ReadOnlySpan<string> lines)
    {
        var expected = string.Join(LoxTests.NewLine, lines) + LoxTests.NewLine;
        return source.Member(
            s => s.ToString(),
            s => s.IsEqualTo(expected, StringComparison.Ordinal).WithTrimming()
        );
    }

    public static MemberAssertionResult<StringWriter> IsEmpty(this ValueAssertion<StringWriter> source)
    {
        return source.Member(
            s => s.ToString(),
            s => s.IsEmpty()
        );
    }
}
