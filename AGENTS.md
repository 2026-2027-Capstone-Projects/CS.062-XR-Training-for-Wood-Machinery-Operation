# Project context for AI-assisted development

XR Training for Wood Machinery Operation (OSU CS 461, CS.062). Unity 6000.6.5f1, C#. The Unity project is `Photo Based Interaction/` (contains `Assets/`, `Packages/`, `ProjectSettings/`). Open `Photo Based Interaction/Assets/Scenes/Main Scene.unity`; normal use stays in this scene.

## Sources of truth

- [README.md](README.md): setup, launch, build and test instructions.
- [docs/requirements.md](docs/requirements.md): product requirements, constraints, scope and acceptance criteria.
- [docs/design.md](docs/design.md): architecture, data model, interfaces, deployment and rollback.
- [docs/risks.md](docs/risks.md): single ranked risk register; flag affected risks and do not silently change their status.
- [CONTRIBUTING.md](CONTRIBUTING.md): team workflow, review rules, testing and Definition of Done.

Read the relevant files and code before making changes. Do not duplicate requirements or deployment policy in this file.

## Architecture and conventions

- Preserve shared training and interaction logic across input environments; see the technical design for contracts.
- `UIEngine` handles the main menu and selection workflow; `UIManager` primarily handles the training interface.
- Configure machine-specific content through existing data assets and reviewed procedures rather than hardcoding equipment behavior.
- Prefer standard Unity APIs and existing architecture. Use the selected Unity AR stack for later AR integration; do not build a competing tracking framework.
- Use standard Unity C# naming conventions. Keep changes focused. Preserve Unity `.meta` files and serialized asset references.
- Update affected documentation and tests alongside code changes.

## Build and test

Follow the README and contribution guidelines for commands and test procedures. The separate GameCI build (`StandaloneLinux64`) and PlayMode test workflows for `Photo Based Interaction/` are operational and reported passing as of December 6, 2026. Keep runtime and PlayMode test assemblies separate; only the test assembly references NUnit. Keep new regression tests in the existing test assembly and preserve `.asmdef` and `.meta` files. Do not bypass failed tests or add test-only dependencies to production builds. GitHub Pages is the selected fall Web distribution channel; see the design for deployment and fallback. Final integration PRs and evidence at the submission SHA are pending. Do not report unverified test runs, build success, merge completion, hosted access or release status. Run relevant tests and record actual results.

## Work and review

GitHub Issues are the source of truth for assignments; GitHub Projects tracks work. Use feature/fix branches and reviewed PRs into `main` as described in CONTRIBUTING.md. Never commit directly to main. Do not assume a project manager owns technical implementation.

Ask before adding dependencies, changing architecture or schemas, altering deployment or major project decisions, or using unapproved AI tools. Record partner decisions and distinguish confirmed requirements from proposals.

## Safety and confidentiality

- Never present unreviewed machine operation instructions or simulated safety behavior as validated guidance. Obtain appropriate human expert review against authorized sources.
- Never implement physical machine control as part of this training-only application.
- Do not send restricted partner data, manuals, SOPs, imagery, notes or recordings to external tools without authorization. Never expose secrets, credentials, signing keys or identifiable learner records.
- Do not publicly publish showcase content without authorization. See the design and risk register for current publication boundaries.
- Approved AI tools: ChatGPT, Claude and Gemini; additional tools require Charley Pan's approval under the recorded team policy. AI-assisted work receives normal human review and testing.

## Ownership

Refer to CONTRIBUTING.md and the team charter for coordination roles. Feature ownership is assigned through GitHub Issues. Charley Pan coordinates AI use and this file; Owen Koster coordinates project decisions and risks; Jun Celvin Malit is the recorded CI/test documentation contact. Confirm any changes to these assignments with the team.
