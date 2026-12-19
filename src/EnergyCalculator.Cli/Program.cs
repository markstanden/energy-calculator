namespace EnergyCalculator.Cli;

/// <summary>Entry point for the energy calculator command-line tool.</summary>
internal static class Program
{
    /// <summary>Runs the energy calculator CLI with real file, console, and clock effects.</summary>
    /// <param name="args">The command-line arguments.</param>
    /// <returns>0 on success or help; 1 on invalid arguments or input errors.</returns>
    public static int Main(string[] args) =>
        CliApplication.Run(
            args,
            File.ReadAllText,
            Console.Out,
            Console.Error,
            TimeProvider.System);
}
