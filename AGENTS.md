# Development assistant instructions

Read `README.md`, `CONTRIBUTING.md`, and `GIT_WORKFLOW.md` before changing the repository.

- Inspect the working tree and history first. Preserve existing work and limit edits to the requested task.
- Use English for code, comments, documentation, and commit messages.
- Preserve this modular .NET/Python monorepo. Add only necessary dependencies and references.
- Do not invent financial logic, business contracts, configuration schemas, or Serengeti API behavior. Obtain team validation before defining these.
- Keep the current host free of external side effects unless a reviewed task explicitly changes it.
- Keep Python training, bulk data downloads, benchmarks, and external-service tests out of ordinary CI.
- Never commit secrets, private data, large datasets, trained models, or generated build artifacts.
- Use centralized NuGet versions and update committed lock files intentionally. Keep SDK selection aligned with global.json.
- Run the relevant validation commands from README.md. Report failures and unavailable checks honestly.
- Follow the branch and merge rules. Do not push directly to main or develop after initialization. Never force push.
- Do not push, publish, or create remote resources without explicit authorization.
- Use the configured Git author identity. Do not add attribution trailers or change identity unless requested.
- Do not add a license, active CODEOWNERS, ownership assignments, or GitHub Projects configuration without team approval.
- Keep changes focused and documentation non-redundant. Summarize changed behavior, validation, and remaining limitations.
