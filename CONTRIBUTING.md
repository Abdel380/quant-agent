# Contributing

Read `README.md` for setup and `GIT_WORKFLOW.md` for branching, commits, reviews, and releases. Use GitHub issues and pull requests; GitHub Projects is not part of this workflow. Do not assume ownership assignments for the six team members.

## Engineering quality

- Keep code, comments, technical documentation, issue descriptions, and PRs in English.
- Follow `.editorconfig`; use explicit, understandable names and nullable reference types.
- Keep dependencies and references minimal. Add a package only for a demonstrated need and centralize its version.
- Discuss domain contracts and module boundaries before implementing them. Record significant approved decisions in `docs/adr`.
- Add meaningful tests for changed behavior and regressions. Use deterministic data; avoid clock, network, or service dependencies in fast tests.
- Keep performance claims measurable. Heavy benchmarks, training, and service-dependent tests require explicit execution outside ordinary CI.
- Commit reviewed lock files with dependency changes. Do not silence warnings to bypass failures.
- Review staged files for secrets, data rights, generated outputs, and unintended changes. Ignore patterns do not replace review.
- Keep documentation close to its subject and link existing instructions instead of duplicating them.

## Definition of Done

A change is done when acceptance criteria are met, the diff is focused, relevant tests and `build-and-test` pass, documentation and any approved ADR are current, dependency lock files match, no secrets or large artifacts are committed, all review conversations are resolved, and at least one other team member has approved. New commits require renewed approval. Merge with the method prescribed by `GIT_WORKFLOW.md`.

Run the README validation commands or `./scripts/validate.sh` before review. Validate workflow changes with [actionlint](https://github.com/rhysd/actionlint). Disclose checks that cannot run and their reason in the PR.
