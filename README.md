# Quant Agent

An EFREI project built by six engineering students: configurable autonomous quantitative trading agents for the Serengeti marketplace.

**Today:** a minimal .NET executable and one xUnit smoke test. The executable prints a readiness message and exits with code 0. No trading logic, external integration, API, dashboard, or deployment is implemented.

## Structure

| Path | Purpose |
| --- | --- |
| `src/TradingEngine/` | Current C# executable |
| `tests/TradingEngine.Tests/` | Current automated tests |
| `src/Api/` | Reserved for the future management API |
| `python/` | Reserved for data pipelines, financial research, and AI training |
| `frontend/` | Reserved for the monitoring dashboard |
| `data/` | Local datasets, ignored except for `.gitkeep` |
| `configs/` | Reserved for non-sensitive configuration |
| `infra/` | Reserved for future deployment infrastructure |
| `docs/` | Consolidated architecture decisions |

Empty directories contain only `.gitkeep`. Add code and tooling when actual work requires them.

## Technology direction

C#/.NET 10 handles performance-sensitive trading, pricing, risk, and portfolio work. Python supports offline pipelines, research, and training. React/TypeScript and ASP.NET Core are future dashboard and management API choices. AWS ECS Fargate and EventBridge are future deployment and scheduling directions; Bedrock AgentCore remains an optional intelligence component. None of those future components is scaffolded. See [architecture decisions](docs/architecture.md).

## Build and test

Install Git and a stable .NET SDK patch at or above **10.0.404 within the 10.0.4xx feature band**. `global.json` uses `latestPatch`, rejects prereleases, and is shared with CI. Python, Node.js, AWS credentials, and a Serengeti account are not required.

```sh
git clone https://github.com/Abdel380/quant-agent.git
cd quant-agent
git switch develop
dotnet restore Serengeti.slnx --locked-mode
dotnet format Serengeti.slnx --verify-no-changes --no-restore
dotnet build Serengeti.slnx --configuration Release --no-restore
dotnet test --project tests/TradingEngine.Tests/TradingEngine.Tests.csproj --configuration Release --no-build --no-restore
dotnet run --project src/TradingEngine/TradingEngine.csproj --configuration Release --no-build --no-restore
```

Expected executable output: `Quant Agent foundation ready. Trading is not implemented.`

CI runs the same restore, format, build, and test sequence in one Ubuntu `build-and-test` job. Packages are cached; obsolete runs are canceled. No training, benchmarks, deployment, or service-dependent tests run in CI.

Package versions live directly in the project that needs them. Commit both `packages.lock.json` files. After an intentional dependency change, run `dotnet restore Serengeti.slnx --force-evaluate`, review the lock changes, then repeat validation. Dependabot checks existing NuGet and GitHub Actions dependencies weekly. SDK updates are reviewed separately.

Read [GIT_WORKFLOW.md](GIT_WORKFLOW.md) before contributing. Never commit secrets, private data, large datasets, trained models, or build outputs. No open-source license or module ownership has been agreed.
