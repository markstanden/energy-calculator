# Adapters

The translation layer of `EnergyCalculator`: it converts between external
representations (JSON config text, table and JSON output) and the validated
Core models.

## Contract

- **Adapters translate, Core decides.** Parsing validates structure and maps
  JSON into Core value types; formatting renders Core results. Business
  calculations and validation rules belong in `../EnergyCalculator.Core/`.
- **No ambient effects.** Keep file/console/clock effects out; inject or wire
  them in `../EnergyCalculator.Cli/`. Never reach for `Console.Out`,
  `DateTime.Now`/`UtcNow`, `DateTimeOffset.Now`/`UtcNow` or `System.Random`.
- **Direction is one-way.** This project references Core; Core never references
  this project. The project reference and architecture tests enforce it.
- **Public API is documented.** `CS1591` is a build error with warnings as
  errors: every public type and member carries useful XML docs.

## Layout

- `JsonEnergyParser.cs` — parses `usage.json` scenario arrays and
  `providers.json` flat/half-hourly tariffs into Core models.
- `MonthlyBreakdownFormatter.cs` — renders scenario reports as invariant text
  tables or indented camelCase JSON.
- `../../tests/EnergyCalculator.Adapters.Tests/` — parser and formatter
  examples over deterministic in-process inputs.
- `../../tests/EnergyCalculator.Architecture.Tests/` — dependency direction and
  Core purity rules.

## Checks

```bash
./scripts/verify.sh            # script tests, format, build, tests
defined comply                 # full gate, 100% line/branch coverage
./tools/mutation/run.sh        # audit-only Stryker.NET runs (Core + Adapters + Cli)
```
