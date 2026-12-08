# 0001: Modular monorepo foundation

Status: Accepted for repository initialization; business contracts remain undecided.

## Context

Six developers need a shared foundation for configurable equity trading agents with interchangeable mathematical and AI models. The runtime uses .NET 10 LTS; research and training use Python. No financial behavior or real Serengeti integration is authorized in this phase.

## Decision

Use one monorepo and one SDK-style `.slnx` solution. Create twelve production projects and two real xUnit test projects. Keep production projects independent until agreed contracts justify references. The console host exposes only technical bootstrap behavior and exits without side effects. Leave end-to-end and performance directories documented without placeholder test projects.

Pin SDK 10.0.404 without roll-forward. Use centralized, exact NuGet versions and per-project lock files, with locked restore in validation and CI. Tests use xUnit with the native .NET 10 Microsoft.Testing.Platform runner selected in global.json; the sole direct package is xunit.v3.mtp-v2, without VSTest dependencies. Production code uses only the .NET base class library. NuGet.Config explicitly selects the public source.

Use a single Ubuntu CI job with one Release build, no path filters on required .NET checks, and read-only permissions. Pin official actions to release commit hashes. Benchmark and Python workflows are manual status notices until real workloads exist.

Use main/develop and temporary branches as documented in GIT_WORKFLOW.md. No ownership assignments, license, deployment stack, database, microservice, container, or GitHub Projects is introduced.

## Consequences

The solution compiles and startup is testable without secrets or external systems. SDK updates require an explicit change. Empty module assemblies are intentional scaffolding, not approved interfaces. Python interoperability, framework selection, data contracts, and operational deployment require later decisions. The default CI speed target is an objective, not a measured hosted-runner guarantee.
