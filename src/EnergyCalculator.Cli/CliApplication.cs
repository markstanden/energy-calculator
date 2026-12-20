using EnergyCalculator.Adapters;
using EnergyCalculator.Core;

namespace EnergyCalculator.Cli;

/// <summary>
/// Wires command-line arguments, file text, and output writers to the pure
/// calculator and formatters.
/// </summary>
internal static class CliApplication
{
    /// <summary>
    /// Runs one calculator invocation.
    /// </summary>
    /// <param name="args">The raw command-line arguments.</param>
    /// <param name="readFile">Reads a configuration file's text by path.</param>
    /// <param name="stdout">Receives successful output or help.</param>
    /// <param name="stderr">Receives usage and effect error messages.</param>
    /// <param name="clock">Supplies the current year when <c>--year</c> is omitted.</param>
    /// <returns>0 on success or help; 1 on invalid arguments or input errors.</returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when any argument is null.
    /// </exception>
    public static int Run(
        string[] args,
        Func<string, string> readFile,
        TextWriter stdout,
        TextWriter stderr,
        TimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(args);
        ArgumentNullException.ThrowIfNull(readFile);
        ArgumentNullException.ThrowIfNull(stdout);
        ArgumentNullException.ThrowIfNull(stderr);
        ArgumentNullException.ThrowIfNull(clock);

        CliParseResult parsed = CliArgumentsParser.Parse(args);
        if (parsed.Error is not null)
        {
            stderr.WriteLine(parsed.Error);
            stderr.WriteLine(CliArgumentsParser.HelpText);
            return 1;
        }

        if (parsed.ShowHelp)
        {
            stdout.WriteLine(CliArgumentsParser.HelpText);
            return 0;
        }

        CliArguments arguments = parsed.Arguments!;
        try
        {
            IReadOnlyList<UsageScenario> scenarios = JsonEnergyParser.ParseUsage(readFile(arguments.UsagePath));
            IReadOnlyList<ProviderTariff> providers = JsonEnergyParser.ParseProviders(readFile(arguments.ProvidersPath));
            int year = arguments.Year ?? clock.GetUtcNow().Year;
            EnergyScenariosReport report = EnergyCostCalculator.CompareScenarios(scenarios, providers, year);
            string output = arguments.Format == OutputFormat.Json
                ? MonthlyBreakdownFormatter.FormatJson(report)
                : MonthlyBreakdownFormatter.FormatTable(report);
            stdout.WriteLine(output);
            return 0;
        }
        catch (Exception exception) when (exception is IOException
            or UnauthorizedAccessException
            or ArgumentException
            or FormatException
            or OverflowException)
        {
            stderr.WriteLine($"energy-calculator: {exception.Message}");
            return 1;
        }
    }
}
