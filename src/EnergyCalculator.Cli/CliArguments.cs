namespace EnergyCalculator.Cli;

/// <summary>The output formats supported by the energy calculator CLI.</summary>
internal enum OutputFormat
{
    /// <summary>Human-readable monthly tables in pounds.</summary>
    Table,

    /// <summary>Indented camelCase JSON for further processing.</summary>
    Json,
}

/// <summary>Validated command-line options for one calculator invocation.</summary>
/// <param name="UsagePath">Path to the usage scenarios JSON file.</param>
/// <param name="ProvidersPath">Path to the provider tariffs JSON file.</param>
/// <param name="Year">Explicit calendar year, or null to use the injected clock's year.</param>
/// <param name="Format">The output format.</param>
internal sealed record CliArguments(
    string UsagePath,
    string ProvidersPath,
    int? Year,
    OutputFormat Format);
