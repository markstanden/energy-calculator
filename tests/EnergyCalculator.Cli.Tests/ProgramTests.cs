using System.Globalization;
using EnergyCalculator.Cli;

namespace EnergyCalculator.Cli.Tests;

public sealed class ProgramTests
{
    // Why use debug-output here: the entry-point test redirects both console writers in try/finally and restores them, asserting the exact help output.
    [Fact]
    public static void Main_Help_PrintsHelpText()
    {
        // Arrange
        TextWriter originalOut = Console.Out;
        TextWriter originalError = Console.Error;
        using StringWriter output = new(CultureInfo.InvariantCulture) { NewLine = "\n" };
        using StringWriter error = new(CultureInfo.InvariantCulture) { NewLine = "\n" };
        Console.SetOut(output);
        Console.SetError(error);

        // Act & Assert
        try
        {
            int exitCode = Program.Main(["--help"]);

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
