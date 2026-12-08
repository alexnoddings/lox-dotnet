using System.Globalization;

namespace Lox;

public class RunnerTests : LoxTests
{
    [Test]
    public async Task RunFile_Relative_DoesNotExist_PrintsError()
    {
        // Arrange
        var fakeFilePath = GetFakeFilePathAbsolute();
        var expectedError = "File not found: " + fakeFilePath;

        // Act
        Runner.RunFile(fakeFilePath);

        // Arrange
        await Assert.That(Out).IsEmpty();
        await Assert.That(Error).HasLines(expectedError);
    }

    [Test]
    public async Task RunFile_Absolute_DoesNotExist_PrintsError()
    {
        // Arrange
        var currentDirectory =  Directory.GetCurrentDirectory();
        var absoluteFakeFilePath = GetFakeFilePathAbsolute();
        var relativeFakeFilePath = Path.GetRelativePath(currentDirectory, absoluteFakeFilePath);
        var expectedError = "File not found: " + relativeFakeFilePath;

        // Act
        Runner.RunFile(relativeFakeFilePath);

        // Arrange
        await Assert.That(Out).IsEmpty();
        await Assert.That(Error).HasLines(expectedError);
    }

    private static string GetFakeFilePathAbsolute()
    {
        var tempPath = Path.GetTempPath();
        var fakeFileName = Random.Shared.Next(100_000, 999_999).ToString(CultureInfo.InvariantCulture) + ".tmp";
        return Path.Combine(tempPath, fakeFileName);
    }
}
