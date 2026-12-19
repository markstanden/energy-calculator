using EnergyCalculator.Cli;

namespace EnergyCalculator.Cli.Tests;

public sealed class CliArgumentsParserTests
{
    [Fact]
    public void Parse_WithRequiredOptions_ReturnsDefaultArguments()
    {
        // Act
        var result = CliArgumentsParser.Parse(["--usage", "usage.json", "--providers", "providers.json"]);

        // Assert
        result.ShowHelp.ShouldBeFalse();
        result.Error.ShouldBeNull();
        result.Arguments.ShouldBe(
            new CliArguments("usage.json", "providers.json", null, OutputFormat.Table));
    }

    [Fact]
    public void Parse_WithOptionalOptions_ReturnsConfiguredArguments()
    {
        // Act
        var result = CliArgumentsParser.Parse(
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
    public void Parse_WithTableFormat_ReturnsTableArguments()
    {
        // Act
        var result = CliArgumentsParser.Parse(
            ["--usage", "usage.json", "--providers", "providers.json", "--format", "TABLE"]);

        // Assert
        result.Arguments.ShouldBe(
            new CliArguments("usage.json", "providers.json", null, OutputFormat.Table));
    }

    // Why not use property here: help aliases are the two fixed flag spellings.
    [Theory]
    [InlineData("--help")]
    [InlineData("-h")]
    public void Parse_WithHelpFlag_RequestsHelp(string helpFlag)
    {
        // Act
        var result = CliArgumentsParser.Parse([helpFlag]);

        // Assert
        result.ShowHelp.ShouldBeTrue();
        result.Arguments.ShouldBeNull();
        result.Error.ShouldBeNull();
    }

    [Fact]
    public void Parse_WithNullArgs_ThrowsArgumentNullException()
    {
        // Act
        Action act = () => _ = CliArgumentsParser.Parse(null!);

        // Assert
        act.ShouldThrow<ArgumentNullException>().ParamName.ShouldBe("args");
    }

    [Fact]
    public void Parse_WithUnknownArgument_ReturnsError()
    {
        // Act
        var result = CliArgumentsParser.Parse(["--bogus"]);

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
    public void Parse_WhenOptionHasNoValue_ReturnsError(string option)
    {
        // Act
        var result = CliArgumentsParser.Parse([option]);

        // Assert
        result.Error.ShouldBe($"Option '{option}' requires a value.");
    }

    // Why not use property here: non-integer and out-of-range year values are the fixed reject boundaries.
    [Theory]
    [InlineData("abc")]
    [InlineData("0")]
    [InlineData("10000")]
    public void Parse_WithInvalidYear_ReturnsError(string year)
    {
        // Act
        var result = CliArgumentsParser.Parse(
            ["--usage", "usage.json", "--providers", "providers.json", "--year", year]);

        // Assert
        result.Error.ShouldBe("Year must be an integer between 1 and 9999.");
    }

    [Fact]
    public void Parse_WithInvalidFormat_ReturnsError()
    {
        // Act
        var result = CliArgumentsParser.Parse(
            ["--usage", "usage.json", "--providers", "providers.json", "--format", "xml"]);

        // Assert
        result.Error.ShouldBe("Format must be 'table' or 'json'.");
    }

    [Fact]
    public void Parse_WithMissingUsage_ReturnsError()
    {
        // Act
        var result = CliArgumentsParser.Parse(["--providers", "providers.json"]);

        // Assert
        result.Error.ShouldBe("Missing required option '--usage <path>'.");
    }

    [Fact]
    public void Parse_WithMissingProviders_ReturnsError()
    {
        // Act
        var result = CliArgumentsParser.Parse(["--usage", "usage.json"]);

        // Assert
        result.Error.ShouldBe("Missing required option '--providers <path>'.");
    }
}
