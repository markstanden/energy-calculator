using System.Globalization;
using System.Text.Json;
using EnergyCalculator.Cli;

namespace EnergyCalculator.Cli.Tests;

public sealed class CliApplicationTests
{
    private const string UsageJson =
        """
        [{
          "name": "Average week",
          "days": {
            "Monday": [1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1],
            "Tuesday": [1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1],
            "Wednesday": [1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1],
            "Thursday": [1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1],
            "Friday": [1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1],
            "Saturday": [1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1],
            "Sunday": [1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1]
          }
        }]
        """;

    private const string ProvidersJson =
        """
        {
          "providers": [
            {
              "name": "Example Flat",
              "standingChargePencePerDay": 50,
              "unitRatePencePerKwh": 10
            }
          ]
        }
        """;

    [Fact]
    public static void Run_TableFormat_WritesBreakdown()
    {
        // Arrange
        using StringWriter stdout = new(CultureInfo.InvariantCulture) { NewLine = "\n" };
        using StringWriter stderr = new(CultureInfo.InvariantCulture) { NewLine = "\n" };
        FixedTimeProvider clock = new(new DateTimeOffset(2031, 5, 1, 0, 0, 0, TimeSpan.Zero));

        // Act
        int exitCode = CliApplication.Run(
            ["--usage", "usage.json", "--providers", "providers.json", "--year", "2026"],
            ReadConfig,
            stdout,
            stderr,
            clock);

        // Assert
        exitCode.ShouldBe(0);
        stderr.ToString().ShouldBeEmpty();
        stdout.ToString().ShouldContain("Monthly breakdown for 2026 (GBP)");
        stdout.ToString().ShouldContain("Scenario: Average week");
        stdout.ToString().ShouldContain("Provider: Example Flat");
        stdout.ToString().ShouldContain(
            "January | 31 | 1488.00 | 15.50 | 148.80 | 164.30\n");
    }

    [Fact]
    public static void Run_JsonFormat_WritesJsonBreakdown()
    {
        // Arrange
        using StringWriter stdout = new(CultureInfo.InvariantCulture) { NewLine = "\n" };
        using StringWriter stderr = new(CultureInfo.InvariantCulture) { NewLine = "\n" };
        FixedTimeProvider clock = new(new DateTimeOffset(2031, 5, 1, 0, 0, 0, TimeSpan.Zero));

        // Act
        int exitCode = CliApplication.Run(
            [
                "--usage", "usage.json",
                "--providers", "providers.json",
                "--year", "2026",
                "--format", "json",
            ],
            ReadConfig,
            stdout,
            stderr,
            clock);

        // Assert
        exitCode.ShouldBe(0);
        stderr.ToString().ShouldBeEmpty();
        using JsonDocument document = JsonDocument.Parse(stdout.ToString());
        document.RootElement.GetProperty("year").GetInt32().ShouldBe(2026);
        document.RootElement.GetProperty("scenarios")[0]
            .GetProperty("scenarioName").GetString().ShouldBe("Average week");
    }

    [Fact]
    public static void Run_MissingYear_UsesClockYear()
    {
        // Arrange
        using StringWriter stdout = new(CultureInfo.InvariantCulture) { NewLine = "\n" };
        using StringWriter stderr = new(CultureInfo.InvariantCulture) { NewLine = "\n" };
        FixedTimeProvider clock = new(new DateTimeOffset(2031, 5, 1, 0, 0, 0, TimeSpan.Zero));

        // Act
        int exitCode = CliApplication.Run(
            ["--usage", "usage.json", "--providers", "providers.json"],
            ReadConfig,
            stdout,
            stderr,
            clock);

        // Assert
        exitCode.ShouldBe(0);
        stdout.ToString().ShouldContain("Monthly breakdown for 2031 (GBP)");
    }

    [Fact]
    public static void Run_Help_PrintsHelpToStdout()
    {
        // Arrange
        using StringWriter stdout = new(CultureInfo.InvariantCulture) { NewLine = "\n" };
        using StringWriter stderr = new(CultureInfo.InvariantCulture) { NewLine = "\n" };
        FixedTimeProvider clock = new(new DateTimeOffset(2031, 5, 1, 0, 0, 0, TimeSpan.Zero));

        // Act
        int exitCode = CliApplication.Run(["--help"], ReadConfig, stdout, stderr, clock);

        // Assert
        exitCode.ShouldBe(0);
        stdout.ToString().ShouldBe(CliArgumentsParser.HelpText + "\n");
        stderr.ToString().ShouldBeEmpty();
    }

    [Fact]
    public static void Run_InvalidArguments_ReportsUsageError()
    {
        // Arrange
        using StringWriter stdout = new(CultureInfo.InvariantCulture) { NewLine = "\n" };
        using StringWriter stderr = new(CultureInfo.InvariantCulture) { NewLine = "\n" };
        FixedTimeProvider clock = new(new DateTimeOffset(2031, 5, 1, 0, 0, 0, TimeSpan.Zero));

        // Act
        int exitCode = CliApplication.Run(["--bogus"], ReadConfig, stdout, stderr, clock);

        // Assert
        exitCode.ShouldBe(1);
        stdout.ToString().ShouldBeEmpty();
        stderr.ToString().ShouldContain("Unknown argument '--bogus'.\n");
        stderr.ToString().ShouldContain(CliArgumentsParser.HelpText);
    }

    // Why not use property here: each caught effect failure is a distinct fixed exception boundary.
    [Theory]
    [InlineData("io", "disk gone")]
    [InlineData("unauthorized", "denied")]
    [InlineData("format", "Usage JSON is not valid JSON.")]
    [InlineData("argument", "must not be negative")]
    public static void Run_InputFailure_ReportsErrorToStderr(string failure, string expectedDetail)
    {
        // Arrange
        using StringWriter stdout = new(CultureInfo.InvariantCulture) { NewLine = "\n" };
        using StringWriter stderr = new(CultureInfo.InvariantCulture) { NewLine = "\n" };
        FixedTimeProvider clock = new(new DateTimeOffset(2031, 5, 1, 0, 0, 0, TimeSpan.Zero));
        Func<string, string> readFile = failure switch
        {
            "io" => _ => throw new IOException("disk gone"),
            "unauthorized" => _ => throw new UnauthorizedAccessException("denied"),
            "format" => _ => "not json",
            _ => path => path == "usage.json"
                ? UsageJson
                : ProvidersJson.Replace("10", "-1", StringComparison.Ordinal),
        };

        // Act
        int exitCode = CliApplication.Run(
            ["--usage", "usage.json", "--providers", "providers.json", "--year", "2026"],
            readFile,
            stdout,
            stderr,
            clock);

        // Assert
        exitCode.ShouldBe(1);
        stdout.ToString().ShouldBeEmpty();
        stderr.ToString().ShouldStartWith("energy-calculator: ");
        stderr.ToString().ShouldContain(expectedDetail);
    }

    // Why not use property here: each Run parameter is a distinct null-guard boundary.
    [Theory]
    [InlineData("args")]
    [InlineData("readFile")]
    [InlineData("stdout")]
    [InlineData("stderr")]
    [InlineData("clock")]
    public void Run_NullArgument_ThrowsArgumentNullException(string parameterName)
    {
        // Arrange
        using StringWriter stdout = new(CultureInfo.InvariantCulture);
        using StringWriter stderr = new(CultureInfo.InvariantCulture);
        FixedTimeProvider clock = new(new DateTimeOffset(2031, 5, 1, 0, 0, 0, TimeSpan.Zero));
        Action act = parameterName switch
        {
            "args" => () => CliApplication.Run(null!, ReadConfig, stdout, stderr, clock),
            "readFile" => () => CliApplication.Run([], null!, stdout, stderr, clock),
            "stdout" => () => CliApplication.Run([], ReadConfig, null!, stderr, clock),
            "stderr" => () => CliApplication.Run([], ReadConfig, stdout, null!, clock),
            _ => () => CliApplication.Run([], ReadConfig, stdout, stderr, null!),
        };

        // Act & Assert
        act.ShouldThrow<ArgumentNullException>().ParamName.ShouldBe(parameterName);
    }

    [Fact]
    public static void Run_OverflowingCharge_ReportsErrorToStderr()
    {
        // Arrange
        using StringWriter stdout = new(CultureInfo.InvariantCulture) { NewLine = "\n" };
        using StringWriter stderr = new(CultureInfo.InvariantCulture) { NewLine = "\n" };
        FixedTimeProvider clock = new(new DateTimeOffset(2031, 5, 1, 0, 0, 0, TimeSpan.Zero));
        static string readFile(string path) => path == "usage.json"
            ? UsageJson
            : ProvidersJson.Replace("50", "79228162514264337593543950335", StringComparison.Ordinal);

        // Act
        int exitCode = CliApplication.Run(
            ["--usage", "usage.json", "--providers", "providers.json", "--year", "2026"],
            readFile,
            stdout,
            stderr,
            clock);

        // Assert
        exitCode.ShouldBe(1);
        stdout.ToString().ShouldBeEmpty();
        string stderrText = stderr.ToString();
        stderrText.ShouldStartWith("energy-calculator: ");
        stderrText["energy-calculator: ".Length..].Trim().ShouldNotBeNullOrEmpty();
    }

    private static string ReadConfig(string path) =>
        path == "usage.json" ? UsageJson : ProvidersJson;

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
