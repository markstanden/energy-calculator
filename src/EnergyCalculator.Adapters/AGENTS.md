# AGENTS.md — Adapters

_Project-local rules; repo-wide rules live in the root `AGENTS.md`._

- Keep this project a thin translation layer: parse external JSON into Core
  value types and format Core results. Decisions and pure calculations belong
  in `../EnergyCalculator.Core/`.
- Keep ambient effects out: no `Console`, `DateTime.*Now`, `DateTimeOffset.*Now`
  or `System.Random`; the banned-API analyser fails the build. The CLI owns the
  file/console/clock wiring.
- Keep the reference one-way (`Adapters` → `Core`); never add a Core reference
  back to Adapters.
- Public members need XML docs (`CS1591` fails the build): state the contract,
  parameters and exceptions.
- Tests assert parsed values and exact formatted output using deterministic
  in-process inputs, not the real filesystem or console. Read
  `~/.config/opencode/TESTING.md` before writing a test.
- Coverage floors are 100% line and branch per file (`.defined.json`); add the
  deterministic case for a branch and never lower the floor.
- New NuGet dependencies go through central package management: version in
  `Directory.Packages.props`, versionless `PackageReference` in the csproj.
- Update the root README and `RULES.md` when the input or output contract changes.
- Run `./scripts/verify.sh` and `defined comply` before committing.
