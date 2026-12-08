# GitHub repository setup

These settings require repository administrator access after publication. No remote resource or setting is created by the local foundation.

1. Create or select the intended GitHub repository. Agree on visibility and data rights; there is no open-source license. Push main and develop only after explicit approval.
2. Set `develop` as the default branch. Grant the six team members appropriate access without assigning unapproved module ownership.
3. Allow squash merges and merge commits; disable rebase merging. Use PR titles for squash commit titles. Do not enable a repository-wide linear-history requirement because promotions and hotfix reintegration require merge commits.
4. Protect both `main` and `develop` using branch rules or rulesets: require PRs, at least one approving review from another member, dismiss stale approvals, require resolved conversations and the `build-and-test` status check from GitHub Actions, block branch deletion and force pushes, and avoid routine administrator bypass. Where available, require approval of the most recent reviewable push by someone other than the pusher. Enable branch protections after initial publication. Private-repository protection availability depends on the organization's GitHub plan.
5. Let the initial CI run publish `build-and-test` before selecting that required check. Do not require manual benchmark or Python status workflows. There are no CI path filters, so relevant PRs always publish the required check. Prefer requiring branches to be up to date before merging, updating through ordinary merges without force pushes.
6. Require the Git workflow's merge method per PR: squash ordinary changes and hotfixes, merge-commit promotions and main-to-develop reintegration. GitHub's basic merge settings allow both methods globally; reviewers must enforce the correct choice for each PR. Automatic temporary-branch deletion is optional; never delete main or develop.
7. Enable GitHub Actions with read-only default token permissions. Allow the official actions used by CI. Do not configure production credentials or Serengeti secrets for this foundation. Approve fork workflow runs according to the organization's policy.
8. Confirm Dependabot can open weekly NuGet and GitHub Actions updates against develop. Security updates and alerts may be enabled according to repository availability and policy; they are separate from weekly version updates. Keep lock files synchronized in dependency PRs. Review SDK security updates explicitly; the weekly configuration does not update global.json automatically.
9. Run a trial PR against develop and a promotion PR against main to confirm required checks, independent approval, correct merge methods, and protection behavior. Manually run the status workflows if desired; they do not execute Python tests or benchmarks.

No GitHub Projects, CODEOWNERS policy, team responsibility assignments, deployment environments, or license is configured.
