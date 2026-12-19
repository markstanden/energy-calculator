# AGENTS.md — Core

_Project-local rules; repo-wide rules live in the root `AGENTS.md`._

- Keep this project pure: no I/O, no vendor SDKs, no ambient time or random.
  Decisions live here; JSON parsing and formatting live in
  `../EnergyCalculator.Adapters/`, effect wiring in `../EnergyCalculator.Cli/`.
- Keep validation in the value types: constructors snapshot inputs and reject
  missing, null, negative, or wrong-length values with named exceptions.
- Public members need XML docs (`CS1591` fails the build). Document the
  contract, parameters, return and exceptions; no filler.
- Tests pair `<Subject>Tests.cs` with `<Subject>PropertyTests.cs` where a law
  applies. A contract law is an FsCheck property with a named `Arbitrary` and
  shrinker, and a `MutationCase` canary with a control row; no `Replay`
  literal. Read `~/.config/opencode/TESTING.md` before writing a test.
- Coverage floors are 100% line and branch per file (`.defined.json`), enforced
  by `defined comply`. Add the deterministic case for a branch; never lower the
  floor.
- New NuGet dependencies go through central package management: version in
  `Directory.Packages.props`, versionless `PackageReference` in the csproj.
- Update `RULES.md` and the root README when the contract changes.
- Run `./scripts/verify.sh` and `defined comply` before committing.
