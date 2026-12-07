# Wood-Processing Machine XR Training System

**OSU CS 461 Capstone — CS.062 | Fall 2026**  
**Engine:** Unity 6.6 (6000.6.5f1), C#

An extensible training application for learning to operate woodworking machinery, initially the Weinig RF Press. The system uses a shared procedural training engine with replaceable interaction environments. The fall prototype uses photographs; physical-machine mobile AR guidance is planned for subsequent development.

The desktop computer and projector training scenarios were accepted by the project partner as substitutes for the Weinig-specific fall scenario. A live demonstration, recorded video, Windows build and Unity Web build are available as reported by the team. GitHub Pages is the selected fall distribution channel. As of December 6, 2026, the local Linux build and GitHub Actions build and PlayMode test workflows have passed; final integration PRs are awaiting completion. Machine-specific training awaits winter expert consultation. The application does not control real machinery or replace supervised instruction.

## Current functionality

- Machine, training mode and procedure selection.
- Exploration, Guided and Assessment modes.
- Photo viewpoint navigation, mouse/touch input, pan and zoom.
- Configurable machine components, actions and procedures.
- Ordered step and simulated state validation, feedback and training summaries.
- Local JSON session recording implemented in source; issue #37 is in review.

The source supports these behaviors; scene setup and acceptance tests must be verified at the release commit. See [requirements](docs/requirements.md) and [design](docs/design.md) for scope and status.

## Run the prototype

### Browser demo (fall delivery)

GitHub Pages hosts the intended Unity Web distribution. **Demo URL:** [INSERT EXACT GITHUB PAGES URL]. Open the recorded link in a supported desktop browser, wait for the player to load, choose a training mode and machine (and a procedure for Guided or Assessment), exercise a scenario and review the results. No Unity installation is needed.

The Windows standalone build is retained for local development and as a fallback, not the selected fall delivery channel. Public publication of restricted partner material is not authorized; verify hosting visibility and content permissions.

Before checkpoint submission, record the exact deployed URL, source commit SHA and successful outside-team browser run. Confirm the hosted artifact corresponds to the final merged version and the applicable course deployment criterion.

## Development quickstart

Requirements: Git, repository access, Unity Hub and Unity Editor **6000.6.5f1**. Install Web Build Support for the browser player, Windows Build Support as needed for the Windows player, and Linux Build Support for local Linux builds. Package versions are managed through `Packages/manifest.json` and `Packages/packages-lock.json`.

```bash
git clone https://github.com/2026-2027-Capstone-Projects/CS.062-XR-Training-for-Wood-Machinery-Operation.git
cd CS.062-XR-Training-for-Wood-Machinery-Operation
```

1. Check out the reviewed integration branch until it is merged; for checkpoint reproduction, use the named submission commit. In Unity Hub, select **Add project from disk** and choose the `Photo Based Interaction/` folder directly inside the cloned repository (containing `Assets`, `Packages` and `ProjectSettings`). The old prototype project path is no longer used.
2. Open using Unity 6000.6.5f1 and wait for package resolution and asset import.
3. Open `Assets/Scenes/Main Scene.unity` within the Unity project (repository-relative path: `Photo Based Interaction/Assets/Scenes/Main Scene.unity`). The application uses this single scene for normal training and menu navigation.
4. Press Play. The main menu should allow selection of the training mode and machine, and a procedure where required.
5. Run a desktop or projector scenario; test a correct action, an incorrect action and completion in Guided mode. Stop Play mode when finished.

## Build

Use **File → Build Profiles** and select the intended platform. Confirm `Assets/Scenes/Main Scene.unity` is enabled as the startup scene. Do not substitute `DUPESampleScene.unity`.

- **Web:** select the Web platform with Web Build Support installed; build the complete player output and test with Unity's Build and Run or a local web preview. Use the repository’s authorized Pages publishing method; verify file loading, compression, input and session behavior in the hosted environment. Record the source commit and URL. Do not enable public hosting without permission.
- **Windows:** build the standalone player, exercise the executable outside the editor, and ZIP the entire output directory for versioned distribution.
- **CI:** StandaloneLinux64 remains the build-health target, not the Web or Windows distribution artifact.

See [design](docs/design.md) for deployment and rollback.

Future mobile AR development uses Unity's standard AR Foundation, ARCore/ARKit providers, XR Plug-in Management and XR Interaction Toolkit as appropriate. Install the necessary platform modules and verify package/provider configuration before mobile development. Mobile distribution is deferred.

## Testing

The current project uses the Unity Test Framework with a dedicated PlayMode test assembly and a separate application runtime assembly. The test assembly references the runtime assembly and NUnit; production code does not reference NUnit or the test assembly. A normal Linux player build succeeds with the tests present.

Open **Window → General → Test Runner → PlayMode** and select **Run All**. The current suite includes the smoke test and three Training Engine regression tests:

| Test | Behavior checked |
| --- | --- |
| `PlayModeIsActive` | PlayMode is active. |
| `CorrectInteraction_AdvancesTraining` | Correct action advances the procedure and updates simulated state. |
| `IncorrectInteraction_DoesNotAdvanceTraining` | Incorrect action is rejected without advancing; an error is recorded. |
| `OutOfSequenceInteraction_IsRejected` | Later-step action is rejected without advancing or setting the corresponding state. |

The component tests use in-memory definitions and exercise `TrainingManager` directly. They do not verify raycasting, UI callbacks, real-machine safety or AR tracking. The earlier `RaycastHit_SelectsCorrectObject` test is historical prototype evidence.

Two independent GitHub Actions workflows target `Photo Based Interaction/`:

- [Build workflow](https://github.com/2026-2027-Capstone-Projects/CS.062-XR-Training-for-Wood-Machinery-Operation/actions/workflows/ci.yml): GameCI Unity Builder (`game-ci/unity-builder@v4`), `StandaloneLinux64`.
- [Test workflow](https://github.com/2026-2027-Capstone-Projects/CS.062-XR-Training-for-Wood-Machinery-Operation/actions/workflows/unity-tests.yml): GameCI Unity Test Runner (`game-ci/unity-test-runner@v4`), `testMode: playmode`. Test results are uploaded from `artifacts/playmode` using the explicit path.

Both CI workflows are reported passing as of December 6, 2026. Final PRs remain open; record green runs at the final submission commit. Earlier failed CI runs document build/test configuration failures and recovery; an unchanged-test failure caused by a deliberate production-code regression remains to be captured separately. See [design](docs/design.md) for remaining coverage.

## Checkpoint 2 evidence

The following items are tracked for the final submission, after the remaining PRs are merged. Do not replace missing evidence with historical Checkpoint 1 links.

| Item | Status / reference |
| --- | --- |
| Final submission commit | Pending final PRs; [INSERT FULL SHA] |
| Reviewed integration PRs | Pending; [INSERT MERGED PR LINKS] |
| Successful CI Linux build | Reported passed; [INSERT RUN URL AT FINAL SHA] |
| Successful CI PlayMode tests | Reported passed; [INSERT RUN URL AT FINAL SHA] |
| Earlier CI configuration failure | Available; [INSERT FAILED RUN URL] |
| Deliberate production regression | Pending; [INSERT FAILING ASSERTION RUN AND RESTORED PASS URLS] |
| GitHub Pages distribution | Selected; [INSERT EXACT PAGES URL AND DEPLOYED SHA] |
| Outside-team browser execution | Pending evidence; [INSERT TEST RECORD] |

## Session data

The supplied Training Engine source writes JSON under `Application.persistentDataPath/TrainingSessions`. Records include session identifiers, timestamps, step results and interaction events. Check the relevant platform's persistent data location when reviewing a run; Web browser storage and export/retrieval behavior require separate validation, and a directly accessible JSON file on the host is not established. Issue #37 remains in review; validate actual save/retrieval at the release commit. Access, retention and research-data handling remain to be agreed; do not commit real learner records.

## Documentation

- [Requirements](docs/requirements.md)
- [Technical design](docs/design.md)
- [Risk register](docs/risks.md)
- [Contribution guidelines](CONTRIBUTING.md)
- [AI context](AGENTS.md)
- [Project board](https://github.com/orgs/2026-2027-Capstone-Projects/projects/6/views/1)

A showcase webpage is requested for December 11, 2026; GitHub Pages is the selected Web demo channel. The complete showcase and deployed build still require verification. Public publication is not authorized. Keep partner materials within authorized access boundaries.

Code and asset licensing: no current licensing agreement was recorded at Checkpoint 1; verify before redistribution beyond the authorized audience.
