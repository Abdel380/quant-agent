# Git and contribution workflow

## Branches and reviews

- `develop` is the default development and integration branch; `main` contains stable releases.
- No direct push to either permanent branch. Never force push or rewrite published history.
- Start ordinary work from up-to-date `develop`. Prefix branches with `feature/`, `fix/`, `refactor/`, `experiment/`, `docs/`, `test/`, or `chore/` and use lowercase kebab-case, optionally with an issue number.
- Every change requires a PR, green `build-and-test`, and resolved conversations. **Reviews are optional for develop; main requires two independent approvals under the team policy.** New commits require renewed approval where reviews are mandatory. GitHub does not allow authors to approve their own PRs; develop PRs can be merged without an approval.
- GitHub currently enforces zero approvals for develop and one for main. The two-approval main policy must be followed by reviewers until an administrator explicitly updates main enforcement.

## Merge policy

| Change | Base | Merge method |
| --- | --- | --- |
| Ordinary temporary branch | `develop` | Squash and Merge |
| Promotion from `develop` | `main` | Create a merge commit |
| `hotfix/*` created from `main` | `main` | Squash and Merge |
| Synchronization from `main` | `develop` | Create a merge commit |

Reintegrate every hotfix into develop before the next promotion. If synchronization conflicts, branch from develop using `hotfix/<issue>-reintegrate`, merge main into it, resolve conflicts, and merge its PR to develop with a **merge commit**. Do not squash or cherry-pick synchronization: preserve shared ancestry. Delete temporary branches after merging; keep main and develop.

## Daily commands

```sh
git switch develop
git pull --ff-only origin develop
git switch -c feature/42-short-description
# Make the change and run the README validation commands.
git add <specific-files>
git diff --cached
git commit -m "feat(engine): describe the change"
git push -u origin feature/42-short-description
# Open a PR targeting develop; obtain review and green CI, then squash merge.
```

Resolve conflicts without rewriting published commits:

```sh
git fetch origin
git merge origin/develop
# Resolve conflicts, remove markers, and review the result.
git add <resolved-files>
git merge --continue
# Repeat README validation, then push the temporary branch.
```

Use `git merge --abort` to abandon an unresolved merge. Discuss unclear intent with the affected contributors. After merging, update develop and delete the temporary branch. Git may refuse `git branch -d` after a squash; verify the merged PR and retained changes before deleting that local branch with `-D`.

## Commits and releases

Use Conventional Commits for commits and squash PR titles: `type(scope): imperative description`. Types include `feat`, `fix`, `refactor`, `perf`, `test`, `docs`, `build`, `ci`, `chore`, and `revert`; scope is optional. Example: `refactor(repo): simplify repository foundation`. Mark incompatible changes with `!` and a `BREAKING CHANGE:` footer. Write code, comments, commits, issues, and PRs in English.

Promote through a reviewed develop-to-main PR with two approvals and successful CI. Use annotated Semantic Versioning tags (`vMAJOR.MINOR.PATCH`, initially `v0.x.y`) on reviewed main commits. Never move a published tag.

```sh
git switch main
git pull --ff-only origin main
git tag -a v0.1.0 -m "Release v0.1.0"
git push origin v0.1.0
```

## Quality and Definition of Done

Keep changes focused, follow `.editorconfig`, and add dependencies only for current requirements. Validate the class diagram and contracts together before introducing business types or interfaces. Use deterministic, meaningful tests; keep services, training, and heavy benchmarks outside ordinary CI. Commit reviewed dependency locks with dependency changes.

A change is done when acceptance criteria are met, the README validation commands and CI pass, relevant tests and documentation are updated, required independent approvals are present, review conversations are resolved, and the staged diff contains no secrets, private data, large datasets, trained models, or generated outputs. Disclose unavailable checks in the PR. Validate workflow changes with actionlint when available.

Use issues and PRs; GitHub Projects is not used. No module ownership or CODEOWNERS policy is assigned. Adding a license requires team agreement.
