# CLI

The command-line entry point for `EnergyCalculator`. It parses arguments,
wires file reads, console writers and the system clock, and delegates costing
to Core and rendering to Adapters.

## Contract

- **Effects live at the composition root.** `Program.Main` supplies
  `File.ReadAllText`, `Console.Out`, `Console.Error` and `TimeProvider.System`;
  `CliApplication.Run` takes those as injected parameters so tests stay
  in-process and deterministic.
- **Internal API by design.** `CA1515` requires the executable's types to be
  `internal`; tests reach them through `InternalsVisibleTo` from
  `Directory.Build.targets`.
- **Exit contract.** `0` means success or help; `1` means an invalid argument,
  read failure, parse failure, overflow, or calculation validation error.
  Argument errors print the parse error and help text on standard error; read,
  parse, overflow and calculation errors print an `energy-calculator: …`
  message on standard error.
- **XML docs.** Public members of internal types still carry doc comments so
  the contract, parameters and error conditions stay readable.

## Layout

- `Program.cs` — executable entry point wiring the real effects.
- `CliArguments.cs` / `CliParseResult.cs` — parsed options, output format and
  parse result records.
- `CliArgumentsParser.cs` — option parsing and the canonical help text.
- `CliApplication.cs` — reads configs, runs Core, renders output and maps
  input failures to exit code 1.
- `../../tests/EnergyCalculator.Cli.Tests/` — deterministic argument,
  application, error and entry-point examples.

## Checks

```bash
./scripts/verify.sh            # script tests, format, build, tests
defined comply                 # full gate, 100% line/branch coverage
./tools/mutation/run.sh        # audit-only Stryker.NET runs (Core + Adapters + Cli)
```
