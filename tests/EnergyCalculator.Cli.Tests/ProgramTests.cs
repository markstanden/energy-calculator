using System.Globalization;
using EnergyCalculator.Cli;

namespace EnergyCalculator.Cli.Tests;

public sealed class ProgramTests
{
    // Why use debug-output here: the entry-point test redirects both console writers in try/finally and restores them, asserting the exact help output.
    [Fact]
    public void Main_WithHelp_WritesHelpAndReturnsZero()
    {
        // Arrange
        var originalOut = Console.Out;
        var originalError = Console.Error;
        using var output = new StringWriter(CultureInfo.InvariantCulture) { NewLine = "\n" };
        using var error = new StringWriter(CultureInfo.InvariantCulture) { NewLine = "\n" };
        Console.SetOut(output);
        Console.SetError(error);

        // Act & Assert
        try
        {
            var exitCode = Program.Main(["--help"]);

            exitCode.ShouldBe(0);
            output.ToString().ShouldBe(CliArgumentsParser.HelpText + "\n");
            error.ToString().ShouldBeEmpty();
        }
        finally
        {
            Console.SetOut(originalOut);
            Console.SetError(originalError);
        }
    }
}
