namespace EnergyCalculator.Cli;

/// <summary>The result of parsing command-line arguments.</summary>
/// <param name="Arguments">The parsed options when parsing succeeds without help.</param>
/// <param name="ShowHelp">True when the operator requested the help text.</param>
/// <param name="Error">The usage error text when parsing fails.</param>
internal sealed record CliParseResult(
    CliArguments? Arguments,
    bool ShowHelp,
    string? Error);
