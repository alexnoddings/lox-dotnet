namespace Lox;

public class ReplTests : LoxTests
{
    private static readonly TimeSpan _timeout = TimeSpan.FromMilliseconds(500);

    private async Task<Task> StartPromptAsync()
    {
        var task = Task.Run(() => Runner.RunPrompt());
        await Task.Delay(100);
        return task;
    }

    [Test]
    public async Task RunPrompt_PrintsHeader()
    {
        // Act
        var runPromptTask = await StartPromptAsync();
        In.Close();
        await runPromptTask.WaitAsync(_timeout);

        // Arrange
        await Assert.That(Out).HasLines(
            "** lox REPL **",
            "Enter 'exit' or Ctrl-Z, then return to exit",
            ">> "
        );
        await Assert.That(Error).IsEmpty();
    }

    [Test]
    public async Task RunPrompt_Exit_Exits()
    {
        // Act
        var runPromptTask = await StartPromptAsync();
        await In.WriteLineAsync("exit");
        await runPromptTask.WaitAsync(_timeout);

        // Arrange
        await Assert.That(Out).HasLines(
            "** lox REPL **",
            "Enter 'exit' or Ctrl-Z, then return to exit",
            ">> "
        );
        await Assert.That(Error).IsEmpty();
    }

    [Test]
    public async Task RunPrompt_CtrlZ_Exits()
    {
        // Act
        var runPromptTask = await StartPromptAsync();
        // ASCII 1A is Ctrl+Z (^Z)
        await In.WriteLineAsync("\u001A");
        await runPromptTask.WaitAsync(_timeout);

        // Arrange
        await Assert.That(Out).HasLines(
            "** lox REPL **",
            "Enter 'exit' or Ctrl-Z, then return to exit",
            ">> "
        );
        await Assert.That(Error).IsEmpty();
    }
}
