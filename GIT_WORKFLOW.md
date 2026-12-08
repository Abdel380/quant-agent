# Git workflow

## Permanent branches and merge policy

- `main` contains stable deliveries.
- `develop` is the integration branch and default working branch.
- After initialization, both branches accept changes only through pull requests. No direct or force pushes.
- Ordinary branches start from current `develop` and target `develop`. Use Squash and Merge and delete the temporary branch afterwards.
- Promotions from `develop` to `main` use a merge commit, never squash or rebase merging. This preserves shared ancestry across releases. Do not delete `develop`.
- Hotfix branches start from `main`. After the hotfix reaches `main`, merge `main` back into `develop` through a PR using a merge commit so both branches share the fix.

## Names and commits

Allowed temporary prefixes: `feature/`, `fix/`, `refactor/`, `experiment/`, `docs/`, `test/`, `chore/`, `hotfix/`. Use lowercase kebab-case and an issue number when available, for example `feature/42-agent-configuration`. One focused concern per branch.

Commit messages and squash PR titles follow [Conventional Commits](https://www.conventionalcommits.org/en/v1.0.0/): `type(scope): imperative description`. Types: `feat`, `fix`, `refactor`, `perf`, `test`, `docs`, `build`, `ci`, `chore`, `revert`. Scope is optional. Branch prefix `feature/` maps to commit type `feat`. Use `!` and a `BREAKING CHANGE:` footer for incompatible changes. Write English messages; do not include credentials or private data in messages or diffs.

Examples: `feat(agents): add configuration validation`, `test(host): cover startup failure`, `chore(deps): update test SDK`.

## Ordinary contribution

```sh
git switch develop
git pull --ff-only origin develop
git switch -c feature/42-agent-configuration
# Implement a focused change and run validation.
git add <specific-files>
git diff --cached
git commit -m "feat(agents): add configuration validation"
git push -u origin feature/42-agent-configuration
# Open a PR with base develop; request another team member's review.
# Squash and Merge after approval and successful CI.
git switch develop
git pull --ff-only origin develop
git branch -d feature/42-agent-configuration
```

Git may refuse `branch -d` after a squash because original commits are not ancestors of develop. Verify the merged PR and the retained changes before using `git branch -D` on that local temporary branch.

## Review and conflicts

Require at least one approval from another team member, successful `build-and-test`, and resolved review conversations. Authors must not approve their own PRs. Keep PRs small, explain the resulting behavior, provide evidence, and address feedback. Any new commit requires fresh approval. Team responsibilities are not yet assigned; there is no active CODEOWNERS file or code-owner approval policy.

To resolve conflicts without rewriting published history:

```sh
git fetch origin
git switch feature/42-agent-configuration
git merge origin/develop
# Edit conflicts; remove conflict markers and preserve intended behavior.
git add <resolved-files>
git merge --continue
./scripts/validate.sh
git push
```

Use `git merge --abort` to abandon an unresolved merge. Coordinate with affected contributors if intent is unclear. Never solve a shared-branch conflict with force push. Rebase is optional only for unpublished local work; published branches use merges.

## Releases

Open a promotion PR with head `develop` and base `main`, documenting delivered scope and validation. After review and CI, select **Create a merge commit**. Keep squash and rebase merging disabled for this PR. No `release/*` branch is required.

Tag the resulting stable main commit using [Semantic Versioning](https://semver.org/): `vMAJOR.MINOR.PATCH`, with `v0.x.y` for pre-1.0 iterations. Major versions indicate breaking changes, minor versions backward-compatible additions, and patch versions fixes. Never move a published tag. Do not tag an unvalidated foundation as a release automatically.

```sh
git switch main
git pull --ff-only origin main
git tag -a v0.1.0 -m "Release v0.1.0"
git push origin v0.1.0
```

## Hotfixes

```sh
git switch main
git pull --ff-only origin main
git switch -c hotfix/57-startup-failure
# Fix, validate, commit, and push this temporary branch.
# PR: hotfix/57-startup-failure -> main; require review and CI.
# Squash the fix, then tag the reviewed stable main commit if releasing.
# PR: main -> develop; use Create a merge commit, review, and CI.
```

Complete reintegration before the next promotion. If reintegration conflicts, create `hotfix/57-reintegrate` from `develop`, merge `origin/main`, resolve and validate, then PR it to `develop` with a **merge commit**. This exception preserves main ancestry. Do not cherry-pick or squash the reintegration.

## Initial publication

An empty repository starts with one foundation commit shared by `main` and `develop`. Initialization is the only direct-push exception, before protections are enabled. A maintainer can run the following only after approving publication to a new empty remote:

```sh
git remote add origin <repository-url>
git push -u origin main develop
```

Then set the default branch and protections as described in `docs/architecture/github-setup.md`. For an existing codebase, preserve its history and propose foundation changes from `chore/repository-foundation` instead of reinitializing it.
