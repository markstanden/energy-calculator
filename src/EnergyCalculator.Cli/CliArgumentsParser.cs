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
        ParseState state = new();
        for (int index = 0; index < args.Length; index++)
        {
            CliParseResult? early = ApplyOption(args, ref index, state);
            if (early is not null)
            {
                return early;
            }
        }

        return ToResult(state);
    }

    private static CliParseResult? ApplyOption(string[] args, ref int index, ParseState state)
    {
        string option = args[index];
        if (option is "--help" or "-h")
        {
            return new CliParseResult(null, true, null);
        }

        if (option is not ("--usage" or "--providers" or "--year" or "--format"))
        {
            return Error($"Unknown argument '{option}'.");
        }

        if (!TryReadValue(args, ref index, out string value))
        {
            return Error($"Option '{option}' requires a value.");
        }

        switch (option)
        {
            case "--usage":
                state.UsagePath = value;
                return null;
            case "--providers":
                state.ProvidersPath = value;
                return null;
            case "--year":
                return ApplyYear(value, state);
            default:
                return ApplyFormat(value, state);
        }
    }

    private static CliParseResult? ApplyYear(string value, ParseState state)
    {
        if (!int.TryParse(
                value,
                NumberStyles.None,
                CultureInfo.InvariantCulture,
                out int parsedYear)
            || parsedYear is < 1 or > 9999)
        {
            return Error("Year must be an integer between 1 and 9999.");
        }

        state.Year = parsedYear;
        return null;
    }

    private static CliParseResult? ApplyFormat(string value, ParseState state)
    {
        if (string.Equals(value, "table", StringComparison.OrdinalIgnoreCase))
        {
            state.Format = OutputFormat.Table;
            return null;
        }

        if (string.Equals(value, "json", StringComparison.OrdinalIgnoreCase))
        {
            state.Format = OutputFormat.Json;
            return null;
        }

        return Error("Format must be 'table' or 'json'.");
    }

    private static CliParseResult ToResult(ParseState state)
    {
        if (state.UsagePath is null)
        {
            return Error("Missing required option '--usage <path>'.");
        }

        if (state.ProvidersPath is null)
        {
            return Error("Missing required option '--providers <path>'.");
        }

        return new CliParseResult(
            new CliArguments(state.UsagePath, state.ProvidersPath, state.Year, state.Format),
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

    private sealed class ParseState
    {
        public string? UsagePath { get; set; }

        public string? ProvidersPath { get; set; }

        public int? Year { get; set; }

        public OutputFormat Format { get; set; } = OutputFormat.Table;
    }
}
