# Quant Agent

Quant Agent is an EFREI engineering project within the Serengeti ecosystem, maintained by a team of six developers. The goal is modular, configurable autonomous equity trading agents with interchangeable mathematical and AI pricing models.

**Current state:** repository foundation only. No financial logic, pricing model, strategy, domain contract, or real Serengeti integration is implemented. Running the host prints a status message and exits.

## Architecture

A modular monorepo combines a C#/.NET 10 LTS runtime with a separate Python research workspace. Production projects currently have no project or external package dependencies. The two test projects reference only the host. Module contracts and future dependency direction require team review before implementation.

| Location | Responsibility |
| --- | --- |
| `src/QuantTrading.Domain` | Domain concepts and invariants |
| `src/QuantTrading.Abstractions` | Approved extension points |
| `src/QuantTrading.Pricing` | Interchangeable pricing implementations |
| `src/QuantTrading.MarketData` | Market data access and normalization |
| `src/QuantTrading.Strategies` | Trading strategies |
| `src/QuantTrading.Risk` | Risk controls |
| `src/QuantTrading.Portfolio` | Portfolio state and accounting |
| `src/QuantTrading.Execution` | Order execution orchestration |
| `src/QuantTrading.Agents` | Agent composition and coordination |
| `src/QuantTrading.Backtesting` | Historical simulation |
| `src/QuantTrading.Connectors.Serengeti` | Future external adapter |
| `src/QuantTrading.Host` | Executable and future composition root |
| `tests` | Unit, integration, future end-to-end and performance checks |
| `research` | Python notebooks, training, evaluation, experiments |
| `configs` | Non-sensitive agent, model, environment configuration |
| `data` | Small sample fixtures and reviewed schemas |
| `docs` | Architecture, decisions, future API documentation |
| `scripts`, `artifacts` | Developer commands and ignored generated outputs |

## Prerequisites and installation

Install Git and the exact stable .NET SDK **10.0.404** from the [official .NET 10 download page](https://dotnet.microsoft.com/en-us/download/dotnet/10.0). `global.json` disables SDK roll-forward to keep local development and CI aligned. Windows, macOS, and Linux are supported; no Docker, database, broker account, or secret is required.

Python is not required for the foundation. Its supported version and dependency tooling will be selected when real research code is introduced.

```sh
git clone https://github.com/Abdel380/quant-agent.git
cd quant-agent
git switch develop
dotnet --version
dotnet restore Serengeti.slnx --locked-mode
```

## Build, formatting, and tests

```sh
dotnet format Serengeti.slnx --verify-no-changes --no-restore
dotnet build Serengeti.slnx --configuration Release --no-restore
dotnet test --project tests/UnitTests/UnitTests.csproj --configuration Release --no-build --no-restore
dotnet test --project tests/IntegrationTests/IntegrationTests.csproj --configuration Release --no-build --no-restore
```

POSIX shell users can run `./scripts/validate.sh` for the full sequence including restore. To apply formatting intentionally, run `dotnet format Serengeti.slnx --no-restore` and review the diff.

## Quick start

```sh
dotnet run --project src/QuantTrading.Host/QuantTrading.Host.csproj --configuration Release --no-build --no-restore
```

Expected output: `Serengeti foundation ready. Trading is not implemented.` Exit code: `0`.

## Dependencies and CI

Tests use xUnit with the .NET 10 Microsoft.Testing.Platform runner selected in `global.json`; no VSTest adapter is needed.

NuGet versions are centralized in `Directory.Packages.props`; every project commits its `packages.lock.json`. After an intentional dependency change, run `dotnet restore Serengeti.slnx --force-evaluate`, review the central versions and lock-file diff, then run the validation sequence. SDK updates must change `global.json` and this prerequisite together.

CI always runs `build-and-test` for PRs targeting `main` or `develop`, and pushes to either branch. It uses one Ubuntu job, cached packages, a single build, and a five-minute timeout. A warm run aims for under two minutes; hosted-runner and package-network latency may vary. Benchmarks and Python workflow files currently expose manual status notices only. No training, large data downloads, heavy benchmark, or external Serengeti test runs automatically.

Weekly Dependabot updates target `develop` for NuGet and GitHub Actions. Python dependency updates will be added when actual dependencies exist. Official action releases are pinned to full commit hashes.

See [Git workflow](GIT_WORKFLOW.md), [contribution rules](CONTRIBUTING.md), and [architecture decisions](docs/adr/README.md). Repository administration steps are in [GitHub setup](docs/architecture/github-setup.md).

## Data and licensing

Never commit credentials, private market data, bulk datasets, or trained models. See `data/README.md` and `research/README.md`. No open-source license has been selected; team validation is required before adding one or authorizing external reuse.
