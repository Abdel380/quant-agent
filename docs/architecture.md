# Architecture decisions

## Current foundation

One monorepo contains one .NET 10 console project, TradingEngine, and one xUnit test project. The entry point prints a status message and exits; its smoke test calls the real entry point and checks successful completion. There is no financial logic or external integration.

Keep future Domain, Pricing, MarketData, Agents, Strategies, Risk, Portfolio, Execution, and Backtesting modules inside TradingEngine using folders, namespaces, and interfaces when needed. Do not create them before the team validates the class diagram and the first real use case. Split assemblies only when an actual dependency or deployment boundary justifies it.

## Retained decisions

- Keep performance-sensitive runtime work in C# and offline research and training in Python. No cross-language runtime bridge has been selected.
- Keep business contracts, configuration schemas, data boundaries, error/cancellation semantics, and model evaluation/consumption subject to team validation.
- Use locked NuGet restoration, the public package source, stable SDK patch roll-forward, and one fast CI build/test job. The only direct external package supports testing.
- Keep credentials, private data, bulk datasets, and trained weights outside Git. No license or module ownership has been selected.

This simplification supersedes the original twelve-production-project foundation and exact-patch SDK policy. The original decision remains in [Git history](https://github.com/Abdel380/quant-agent/blob/0be0f1feb3ecacca2034b86a100efe894f38612e/docs/adr/0001-modular-monorepo-foundation.md). No architecture diagrams existed at the time of this audit.

## Future directions, not implemented

ASP.NET Core may provide the management API, React/TypeScript the monitoring dashboard, and Python the data pipelines, research, and AI training. AWS ECS Fargate is the deployment direction, EventBridge the session scheduler, and Bedrock AgentCore a possible complementary intelligence component. These are planning context, not dependencies or deployed resources.

No API endpoints, frontend app, Python pipeline, container, Terraform, AWS resource, database, or Serengeti connector is included. Add architecture decisions and actual diagrams here when the team produces them.
