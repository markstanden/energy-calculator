using System.Globalization;

namespace EnergyCalculator.Cli;

/// <summary>Parses command-line options into validated calculator arguments.</summary>
internal static class CliArgumentsParser
{
    /// <summary>The help text shown by <c>--help</c> and on usage errors.</summary>
    public const string HelpText =
        """
        Usage: energy-calculator --usage <path> --providers <path> [--year <yyyy>] [--format <table|json>]

        Options:
          --usage <path>         Path to usage scenarios JSON
          --providers <path>     Path to provider tariffs JSON
          --year <yyyy>          Calendar year to model (default: current UTC year)
          --format <table|json>  Output format (default: table)
          --help, -h             Show this help
        """;

    /// <summary>
    /// Parses <paramref name="args"/> into calculator options, a help request,
    /// or a usage error.
    /// </summary>
    /// <param name="args">The raw command-line arguments.</param>
    /// <returns>The parse result; never null.</returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="args"/> is null.
    /// </exception>
    public static CliParseResult Parse(string[] args)
    {
        ArgumentNullException.ThrowIfNull(args);
        string? usagePath = null;
        string? providersPath = null;
        int? year = null;
        OutputFormat format = OutputFormat.Table;

        for (int index = 0; index < args.Length; index++)
        {
            string option = args[index];
            switch (option)
            {
                case "--help":
                case "-h":
                    return new CliParseResult(null, true, null);
                case "--usage":
                    if (!TryReadValue(args, ref index, out usagePath))
                    {
                        return Error($"Option '{option}' requires a value.");
                    }

                    break;
                case "--providers":
                    if (!TryReadValue(args, ref index, out providersPath))
                    {
                        return Error($"Option '{option}' requires a value.");
                    }

                    break;
                case "--year":
                    if (!TryReadValue(args, ref index, out string? yearText))
                    {
                        return Error($"Option '{option}' requires a value.");
                    }

                    if (!int.TryParse(
                            yearText,
                            NumberStyles.None,
                            CultureInfo.InvariantCulture,
                            out int parsedYear)
                        || parsedYear is < 1 or > 9999)
                    {
                        return Error("Year must be an integer between 1 and 9999.");
                    }

                    year = parsedYear;
                    break;
                case "--format":
                    if (!TryReadValue(args, ref index, out string? formatText))
                    {
                        return Error($"Option '{option}' requires a value.");
                    }

                    if (string.Equals(formatText, "table", StringComparison.OrdinalIgnoreCase))
                    {
                        format = OutputFormat.Table;
                    }
                    else if (string.Equals(formatText, "json", StringComparison.OrdinalIgnoreCase))
                    {
                        format = OutputFormat.Json;
                    }
                    else
                    {
                        return Error("Format must be 'table' or 'json'.");
                    }

                    break;
                default:
                    return Error($"Unknown argument '{option}'.");
            }
        }

        if (usagePath is null)
        {
            return Error("Missing required option '--usage <path>'.");
        }

        if (providersPath is null)
        {
            return Error("Missing required option '--providers <path>'.");
        }

        return new CliParseResult(
            new CliArguments(usagePath, providersPath, year, format),
            false,
            null);
    }

    private static bool TryReadValue(string[] args, ref int index, out string value)
    {
        if (index + 1 >= args.Length)
        {
            value = string.Empty;
            return false;
        }

        index++;
        value = args[index];
        return true;
    }

    private static CliParseResult Error(string message) => new(null, false, message);
}
