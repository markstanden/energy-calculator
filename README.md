# Energy Calculator

Personal CLI for comparing flat-rate and half-hourly electricity tariffs from
editable JSON usage scenarios and provider configs. It builds a twelve-month
cost breakdown in GBP for a chosen calendar year.

## Quick start

```bash
./scripts/verify.sh
dotnet run --project src/EnergyCalculator.Cli -- \
  --usage usage.example.json \
  --providers providers.example.json \
  --year 2026
```

Add `--format json` for machine-readable output. Omit `--year` to use the
current UTC year. `--help` prints usage.

The committed `usage.example.json` and `providers.example.json` contain neutral
example values. Copy them to `usage.json` and `providers.json` for personal
data; both local names are gitignored.

## Configuration

`usage.json` is a JSON array of named usage scenarios. Each scenario's `days`
object maps `Monday` through `Sunday` to 48 non-negative average kWh values per
half-hour interval (the snippet below is truncated for brevity):

```json
[
    {
        "name": "Average week",
        "days": {
            "Monday": [0.25, 0.25, 0.25],
            "Tuesday": [0.25, 0.25, 0.25]
        }
    }
]
```

The example file contains all 48 values per day. Octopus Energy half-hourly
consumption data can be averaged/edited into this shape; the neutral example
scenarios are placeholders, not real household data.

`providers.json` is an object with a `providers` array. A provider carries a
non-negative daily standing charge in pence and exactly one rate shape either a
flat pence-per-kWh unit rate or a `halfHourlyPencePerKwh` map of 48 pence-per-kWh
rates for each weekday (the snippet below is truncated for brevity):

```json
{
    "providers": [
        {
            "name": "Example Flat",
            "standingChargePencePerDay": 62.9201,
            "unitRatePencePerKwh": 24.5
        },
        {
            "name": "Example Time-of-Use",
            "standingChargePencePerDay": 62.9201,
            "halfHourlyPencePerKwh": {
                "Monday": [15, 30]
            }
        }
    ]
}
```

## Domain rules

See [`RULES.md`](RULES.md) for the full validation and rounding contract.

## Development workflow

| Action                                              | Command                                            |
| --------------------------------------------------- | -------------------------------------------------- |
| Full gate (format, scripts, build, tests, coverage) | `defined comply`                                   |
| Fast local verify                                   | `./scripts/verify.sh`                              |
| Auto-format code                                    | `FORMAT_APPLY=1 ./scripts/dotnet-format.sh`        |
| Clean build/test/mutation artifacts                 | `./scripts/clean.sh`                               |
| Run .NET tests                                      | `dotnet test --solution EnergyCalculator.slnx`     |
| Run script tests                                    | `npm test`                                         |
| Typecheck scripts                                   | `npm run typecheck`                                |
| Script coverage report                              | `npm run test:coverage`                            |
| Full mutation audit (audit-only)                    | `MUTATION_CONCURRENCY=16 mutation-harness audit`   |
| Script mutation audit (StrykerJS only, audit-only)  | `npm --prefix tools/mutation run mutation:scripts` |
| Build                                               | `dotnet build`                                     |

`.defined.json` owns the gate configuration: the pinned image, seeded gate-owned
files (`.editorconfig`, `.gitattributes`, `Directory.Build.props`, `tsconfig.json`,
the managed AGENTS block and `.github/workflows/defined--verify.yml`), the purity
frontier, `node` checks and the coverage floors and source population for both
`.NET` and Node. The test projects run under Microsoft.Testing.Platform
(`global.json`) and write Cobertura with `Microsoft.Testing.Extensions.CodeCoverage`;
never duplicate the coverage floors in the csproj or package scripts.

Property tests use FsCheck in the .NET test projects and fast-check in the
`*.property.test.mts` script files, with the package seed channel. Mutation is an
audit, not a gate check: the shared `mutation-harness` host launcher runs the
pinned .NET image with coverage, the three Stryker.NET targets
(`.config/dotnet-tools.json`, one config per `src` project) and the private
StrykerJS harness (`tools/mutation/package.json`, `mutation:scripts:dry`,
`mutation:scripts`), then writes the summary and baseline. See
`tools/mutation/README.md`.

The pre-commit hook verifies formatting on every commit. CI runs the managed
`defined--verify.yml` gate and `dotnet--verify.yml` (`npm ci` + `verify.sh`) on
push to `main` and on pull requests. `sonarqube--scan.yml` runs secretless
SonarQube Cloud analysis through GitHub OIDC, importing both the .NET and Node
coverage reports; `.sonarlint/connectedMode.json` binds the IDE to the project
(`markstanden_energy-calculator`).

## Layout

- `src/EnergyCalculator.Core/` — pure domain models and cost calculations (no
  I/O or ambient clock/random)
- `src/EnergyCalculator.Adapters/` — JSON parsing and table/JSON formatting
- `src/EnergyCalculator.Cli/` — argument parsing, application wiring and
  executable entry point
- `tests/EnergyCalculator.Core.Tests/` — Core examples and FsCheck law
- `tests/EnergyCalculator.Adapters.Tests/` — parser and formatter examples
- `tests/EnergyCalculator.Cli.Tests/` — argument, application and entry-point
  examples
- `tests/EnergyCalculator.Architecture.Tests/` — dependency direction and Core
  purity rules; the banned-API analyser enforces ambient clock/random bans
- `scripts/core/` — pure `.mts` decisions and orchestrators (no Node built-ins)
- `scripts/adapters/` — one-capability `.mts` effect adapters
- `scripts/lib/` — thin entry wiring behind the `scripts/*.sh` wrappers
- `tools/mutation/` — `mutation-harness.config.json`, Stryker.NET configs,
  `scope.json`, `verify-config.mjs` and the private StrykerJS harness; reports
  under the gitignored `.mutation-testing/`
- `.config/dotnet-tools.json` — pinned local tools (Roslyn LSP, dotnet-stryker)
- `.defined.json` — `defined` gate configuration, purity frontier and coverage
  floors
- `.githooks/` — git hooks (installed by `dev-setup.sh`)
- `.github/workflows/` — `defined--verify.yml` (managed), `dotnet--verify.yml` and
  `sonarqube--scan.yml`

## LSP (Roslyn) for AI agents

The repository ships opencode configuration (`opencode.json`) that runs the
Roslyn language server for C# instead of the default `csharp-ls`. The server is
pinned as a local .NET tool in `.config/dotnet-tools.json` and installed by
`dev-setup.sh` (`dotnet tool restore`), so every machine gets the same version.
Enable the experimental LSP tool with `OPENCODE_EXPERIMENTAL_LSP_TOOL=true` for
go-to-definition, find-references, and hover.

## Env overrides

See `.env.example`. `dev-setup.sh` creates `.env` from it, and the build/test
scripts source it when present. Overrides include `FORMAT_ANALYZER_SEVERITY` and
`FORMAT_APPLY`. Coverage floors live in `.defined.json`; mutation config, image
pin, thresholds, scope and container overrides live in `tools/mutation/`.
