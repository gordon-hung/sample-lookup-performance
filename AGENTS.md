# AGENTS.md

Instructions for AI coding agents (Codex, Claude Code, GitHub Copilot, Cursor and similar tools) working in **sample-lookup-performance**.

## Read the README first

Before changing anything, read the project documentation:

- [README.md](README.md) - English
- [README.zh-TW.md](README.zh-TW.md) - Traditional Chinese (繁體中文)

The README explains what this sample demonstrates, how it is organised and how to run it. Treat it as the source of truth for the intent of the project.

**Keep both README files in sync.** When a change affects behaviour, configuration, setup steps or project structure described in the README, update `README.md` and `README.zh-TW.md` in the same change.

## Repository facts

- GitHub: `gordon-hung/sample-lookup-performance`
- Solution: `SampleLookupPerformance.slnx`
- Target framework: .NET 11 (`net11.0`), defined in the project file.
- Root namespace: `SampleLookupPerformance.*`. Keep namespaces aligned with project and folder names.
- Projects:
  - `src/SampleLookupPerformance/SampleLookupPerformance.csproj` (library/app)
  - `tests/SampleLookupPerformance.Tests/SampleLookupPerformance.Tests.csproj` (tests)

## Build and test

```bash
dotnet restore
dotnet build
dotnet test
```

Tests must stay isolated: call `MenuBuilder` and the benchmark methods directly, and never start `BenchmarkRunner` from a test. Keep line coverage at 80% or above, and make sure `dotnet build` succeeds without new warnings.

CI runs on GitHub Actions: `.github/workflows/coverage.yml`, `.github/workflows/osv-scanner.yml`, `.github/workflows/sonarcloud.yml`. The OSV-Scanner workflow generates `packages.lock.json` during the run so that transitive packages are scanned; do not commit that file. Keep the `dotnet-version` in every workflow in line with the target framework.

## Conventions

- Follow the existing code style and `.editorconfig` (when present). Match the surrounding code before introducing new patterns.
- Async methods end with `Async`; interfaces start with `I`; prefer constructor injection.
- Values in `appsettings*.json` are local development samples. Never commit real secrets, tokens or connection strings.
- Commit messages follow Conventional Commits (`feat:`, `fix:`, `refactor:`, `docs:`, `chore:`, `ci:`).
