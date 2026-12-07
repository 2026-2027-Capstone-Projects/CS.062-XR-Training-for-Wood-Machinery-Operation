# CONTRIBUTING.md

Contribution guidelines for **XR Training for Wood Machinery Operation** (OSU CS 461 capstone, CS.062).

**Related resources:** [GitHub repository](https://github.com/2026-2027-Capstone-Projects/CS.062-XR-Training-for-Wood-Machinery-Operation) · [Team Charter](https://docs.google.com/document/d/1aCvjpJvoKy4TYI0TW1dogsQggC9_3ZhhFm_XPdR4bxQ/edit) · [README](README.md) · [AGENTS.md](AGENTS.md)

This document describes the team workflow and its intended checks. A policy is not an automated gate unless GitHub or another tool actually enforces it. 
## 1. Development setup

1. Obtain repository access and access to the team's Microsoft Teams communications and authorized project documents.
2. Clone the repository:

   ```bash
   git clone https://github.com/2026-2027-Capstone-Projects/CS.062-XR-Training-for-Wood-Machinery-Operation.git
   ```

3. Install **Unity 6000.6.5f1** through Unity Hub and open `Photo Based Interaction/` (containing `Assets`, `Packages`, and `ProjectSettings`).
4. Use Visual Studio for C# development and its built-in static analysis feedback. The team's selected Unity Hub modules are Android Build Support (including SDK & NDK Tools and OpenJDK), iOS Build Support, and macOS Build Support. The Linux build CI currently uses Unity's built-in build pipeline. iOS device builds additionally need macOS, Xcode, an Apple developer account, and signing.
5. Use compatible versions of the selected Unity packages: **AR Foundation**, **Google ARCore XR Plug-in**, **Apple ARKit XR Plug-in**, **XR Plug-in Management**, and **XR Interaction Toolkit**. Manage package versions through the Unity project files; review changes to `Packages/manifest.json` and `Packages/packages-lock.json` in pull requests. 
6. Follow the [README quickstart](README.md) to launch `Assets/Scenes/Main Scene.unity`. 

Use the standard Unity AR stack for future mobile integration. The selected fall GitHub Pages channel, Windows fallback, distribution status and rollback are maintained in [design](docs/design.md). Public publication of the proposed showcase is not authorized.

## 2. Build, testing, lint, and security

The current CI configuration uses separate GitHub Actions build and PlayMode test workflows for `Photo Based Interaction/`. Both workflows are reported passing as of December 6, 2026. Final PRs are pending; record the passing checks again at the named submission commit. The earlier prototype raycast test is historical evidence only.

| Check | How to run / where enforced | Current evidence or limitation |
| --- | --- | --- |
| Unity Linux build | `.github/workflows/ci.yml`, `game-ci/unity-builder@v4`, `StandaloneLinux64` | Local and CI builds reported passing; record green run at submission SHA. |
| Unity automated tests | `.github/workflows/unity-tests.yml`, `game-ci/unity-test-runner@v4`, `projectPath: Photo Based Interaction`, `testMode: playmode` | Smoke and Training Engine regression tests reported passing; results uploaded from `artifacts/playmode` using an explicit path. |
| Local testing | Unity: Window > General > Test Runner > PlayMode | Run all tests; verify a normal Linux player build when changing assemblies or test dependencies. |
| Lint / static analysis | Visual Studio built-in analysis plus human review | No separate automated lint gate confirmed. |
| Confidentiality and security | PR review for secrets, signing keys, licensing and restricted partner material | No automated security workflow confirmed. |
| Manual smoke test | Run affected Unity scene and relevant Web preview or standalone development build | Exercise relevant modes, interactions, state transitions and results; test browser loading/input and logging where applicable. |

Maintain separate application runtime and PlayMode test assemblies. The test assembly references runtime code and NUnit; runtime code must not reference NUnit or test assemblies. Do not manually enable test-only scripting defines for normal player builds. Commit test scripts, assembly definitions (`.asmdef`), and relevant Unity `.meta` files alongside production changes.

**Regression demonstration:** Earlier failed CI runs provide evidence of configuration-failure detection and recovery, not a failed application assertion. Capture a separate production-code regression on an isolated branch (for example, allow an incorrect action to advance the current step). Keep the test assertion unchanged, record the failed CI run and failing test, restore the code and record a passing run. Do not merge deliberately broken behavior. This evidence is pending.

Require a teammate approval and successful build/test checks before merging. Verify actual ruleset enforcement and check names after updating the workflows; a planned gate is not an enforced gate.

## 3. Branching and commits

- `main` is the default branch. Make changes on feature or fix branches and open pull requests; do not commit directly to `main`.
- Each student uses their own GitHub account for code contributions. Reference relevant issues and GitHub Project tasks in PRs.
- Make focused commits whose messages explain **what changed and why**. Squash noisy branches as appropriate to keep history reviewable.
- Never force-push `main` or commit live credentials, Unity-generated cache/build directories, dependency directories, or large binaries outside Git LFS.
- Re-run relevant checks after resolving Unity scene merge conflicts.

## 4. Pull requests and review

- Require **one teammate approval** before merging.
- Include the linked issue/task, summary of code changes, tests run, affected scenes, and documentation updates in each PR.
- Reviewers check functionality, maintainability, safety and security implications, confidentiality, and consistency with `docs/requirements.md` and `docs/design.md`.
- Aim for a review **within 48 hours** once the PR is ready; communicate delays on Teams.
- Never treat a passing compilation check as validation of machinery operating or safety procedures; those require an appropriate human review against authorized documentation.

## 5. Definition of Done

A change is ready to merge when:

- [ ] The appropriate automated tests and existing CI build complete successfully.
- [ ] A teammate has reviewed and approved the PR.
- [ ] Any affected product documentation and tests are updated in the same PR.
- [ ] Visual Studio code-analysis feedback is addressed and the reviewer has checked for secrets, confidential partner material, and unsafe training assumptions.
- [ ] Changes to procedures or safety instructions have been reviewed against authoritative material by the appropriate designated person, **once that review responsibility is assigned**.
- [ ] GitHub Issue / Project status and contribution record are updated.

**Planned gates not yet verified:** automated lint and security scanning are not confirmed. The team must verify both required workflow statuses and branch protection before describing them as enforced.

## 6. Contribution norm and traceability

**Every student should own at least one piece of accepted work per sprint**, as required by the team charter assignment. Plan tasks small enough to review within a sprint, and record accepted work in each student's Sprint Notes *Contribution* line.

- **Code:** accepted after a reviewed PR merges and required CI checks pass; attribution is through the author's GitHub account and linked issue.
- **Tests, documentation, and design decisions:** accepted after an appropriate teammate reviews the work and it is recorded in the relevant PR, issue, or decision document. For repository documents, changes ordinarily follow the reviewed PR workflow.
- **Project coordination, partner clarification, and other non-code work:** accepted when the assigned issue or shared team record contains a concrete deliverable (such as reviewed meeting outcomes, clarified requirements, sprint-board updates, or checkpoint evidence) and another teammate confirms completion.
- **Pairing:** name both contributors and describe each person's contribution in the relevant issue/PR and sprint notes; pairing does not remove the individual traceability requirement.

Confirm these acceptance rules still match the Team Charter.

## 7. Where work lives and how to get help

- **GitHub Projects / Issues:** sprint work, owners, statuses, and technical tasks. Owen Koster coordinates project management and checkpoint evidence. [GitHub project board](https://github.com/orgs/2026-2027-Capstone-Projects/projects/6/views/1)
- **GitHub PRs:** code changes and review history. Technical feature owners are assigned per issue.
- **Repository:** `docs/requirements.md`, `docs/design.md`, `docs/risks.md` (the single project risk register), `README.md`, `CONTRIBUTING.md`, `AGENTS.md`, and technical RFCs/ADRs.
- **Microsoft Teams:** team questions, partner communications, weekly reviews, and access-controlled project documents.
- **Outside the product repository:** the Team Charter, retrospectives, Definition of Shipped, nontechnical incident records, and partner-designated handoff documents.

Owen Koster coordinates project management; Charley Pan is AI Coordinator and architecture-documentation contact; Jun Celvin Malit is the named CI/testing documentation contact. Ask for technical help in Teams or the relevant GitHub issue. Refer sensitive interpersonal matters to the team process or TA, not the technical risk register.

## 8. Distribution, staging and rollback

- Exercise changes in the Unity Editor, authorized local Web previews and standalone development builds before distributing either player. Linux remains the CI build target.
- Selected fall distribution: Unity Web on GitHub Pages. Record the actual URL, publishing workflow/source, authorization and visibility, source SHA, and an outside-team browser scenario run. The Windows build remains a fallback, not the selected channel. Confirm the applicable course criterion before claiming deployment acceptance.
- Preserve known-good Web artifacts, deployment records, Windows ZIPs and tags; redeploy the prior authorized Web artifact or revert and rebuild through reviewed PRs. Disable faulty or unauthorized hosting if necessary. Mark a faulty Windows release and redistribute the prior working version, or correct/revert and build a new candidate if none exists. Do not silently move release tags.
- Review changes to procedure and safety rules, logging schemas, dependencies, release configuration and publication access through PRs. Obtain appropriate expert validation for machine-specific safety content.
- Develop and test the showcase within authorized access boundaries; do not publish publicly without permission.
- See [technical design](docs/design.md) for the deployment decision and [risk register](docs/risks.md) for dependencies.

## 9. AI and confidentiality

Read [AGENTS.md](AGENTS.md) before AI-assisted work. Approved AI tools are **ChatGPT, Claude, and Gemini**; additional tools require approval from **Charley Pan (AI Coordinator)**. Do not send partner data, manuals, SOPs, imagery, meeting notes or recordings, credentials, keys, or other restricted content to AI tools without appropriate authorization. All AI-assisted changes still require normal tests and human review.

**Before submitting Repo Checkpoint 2:** verify these policies against the Team Charter, current repository ruleset and actual CI results at the named commit.
