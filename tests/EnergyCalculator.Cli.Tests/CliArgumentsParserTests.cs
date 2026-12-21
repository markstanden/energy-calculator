using EnergyCalculator.Cli;

namespace EnergyCalculator.Cli.Tests;

public sealed class CliArgumentsParserTests
{
    [Fact]
    public static void Parse_RequiredOptions_ReturnsDefaultArguments()
    {
        // Act
        CliParseResult result = CliArgumentsParser.Parse(["--usage", "usage.json", "--providers", "providers.json"]);

        // Assert
        result.ShowHelp.ShouldBeFalse();
        result.Error.ShouldBeNull();
        result.Arguments.ShouldBe(
            new CliArguments("usage.json", "providers.json", null, OutputFormat.Table));
    }

    [Fact]
    public static void Parse_OptionalOptions_ReturnsConfiguredArguments()
    {
        // Act
        CliParseResult result = CliArgumentsParser.Parse(
        [
            "--usage", "usage.json",
            "--providers", "providers.json",
            "--year", "2026",
            "--format", "JSON",
        ]);

        // Assert
        result.Arguments.ShouldBe(
            new CliArguments("usage.json", "providers.json", 2026, OutputFormat.Json));
    }

    [Fact]
    public static void Parse_TableFormat_ReturnsTableArguments()
    {
        // Act
        CliParseResult result = CliArgumentsParser.Parse(
            ["--usage", "usage.json", "--providers", "providers.json", "--format", "TABLE"]);

        // Assert
        result.Arguments.ShouldBe(
            new CliArguments("usage.json", "providers.json", null, OutputFormat.Table));
    }

    // Why not use property here: help aliases are the two fixed flag spellings.
    [Theory]
    [InlineData("--help")]
    [InlineData("-h")]
    public static void Parse_HelpFlag_RequestsHelp(string helpFlag)
    {
        // Act
        CliParseResult result = CliArgumentsParser.Parse([helpFlag]);

        // Assert
        result.ShowHelp.ShouldBeTrue();
        result.Arguments.ShouldBeNull();
        result.Error.ShouldBeNull();
    }

    [Fact]
    public void Parse_NullArgs_ThrowsArgumentNullException()
    {
        // Act
        Action act = () => _ = CliArgumentsParser.Parse(null!);

        // Assert
        act.ShouldThrow<ArgumentNullException>().ParamName.ShouldBe("args");
    }

    [Fact]
    public static void Parse_UnknownArgument_ReturnsError()
    {
        // Act
        CliParseResult result = CliArgumentsParser.Parse(["--bogus"]);

        // Assert
        result.Error.ShouldBe("Unknown argument '--bogus'.");
        result.Arguments.ShouldBeNull();
        result.ShowHelp.ShouldBeFalse();
    }

    // Why not use property here: each option is a distinct parser branch with one fixed missing-value shape.
    [Theory]
    [InlineData("--usage")]
    [InlineData("--providers")]
    [InlineData("--year")]
    [InlineData("--format")]
    public static void Parse_WhenOptionHasNoValue_ReturnsError(string option)
    {
        // Act
        CliParseResult result = CliArgumentsParser.Parse([option]);

        // Assert
        result.Error.ShouldBe($"Option '{option}' requires a value.");
    }

    // Why not use property here: non-integer and out-of-range year values are the fixed reject boundaries.
    [Theory]
    [InlineData("abc")]
    [InlineData("0")]
    [InlineData("10000")]
    public static void Parse_InvalidYear_ReturnsError(string year)
    {
        // Act
        CliParseResult result = CliArgumentsParser.Parse(
            ["--usage", "usage.json", "--providers", "providers.json", "--year", year]);

        // Assert
        result.Error.ShouldBe("Year must be an integer between 1 and 9999.");
    }

    // Why not use property here: 1 and 9999 are the fixed valid year boundaries.
    [Theory]
    [InlineData("1", 1)]
    [InlineData("9999", 9999)]
    public static void Parse_BoundaryYear_ReturnsArguments(string yearText, int expectedYear)
    {
        // Act
        CliParseResult result = CliArgumentsParser.Parse(
            ["--usage", "usage.json", "--providers", "providers.json", "--year", yearText]);

        // Assert
        result.Error.ShouldBeNull();
        result.Arguments!.Year.ShouldBe(expectedYear);
    }

    [Fact]
    public static void Parse_InvalidFormat_ReturnsError()
    {
        // Act
        CliParseResult result = CliArgumentsParser.Parse(
            ["--usage", "usage.json", "--providers", "providers.json", "--format", "xml"]);

        // Assert
        result.Error.ShouldBe("Format must be 'table' or 'json'.");
    }

    [Fact]
    public static void Parse_MissingUsage_ReturnsError()
    {
        // Act
        CliParseResult result = CliArgumentsParser.Parse(["--providers", "providers.json"]);

        // Assert
        result.Error.ShouldBe("Missing required option '--usage <path>'.");
    }

    [Fact]
    public static void Parse_MissingProviders_ReturnsError()
    {
        // Act
        CliParseResult result = CliArgumentsParser.Parse(["--usage", "usage.json"]);

        // Assert
        result.Error.ShouldBe("Missing required option '--providers <path>'.");
    }

    [Fact]
    public static void HelpText_ListsDocumentedUsageAndOptions()
    {
        // Act
        string helpText = CliArgumentsParser.HelpText;

        // Assert
        helpText.ShouldBe(
            """
            Usage: energy-calculator --usage <path> --providers <path> [--year <yyyy>] [--format <table|json>]

            Options:
              --usage <path>         Path to usage scenarios JSON
              --providers <path>     Path to provider tariffs JSON
              --year <yyyy>          Calendar year to model (default: current UTC year)
              --format <table|json>  Output format (default: table)
              --help, -h             Show this help
            """);
    }
}
