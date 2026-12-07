# Wood-Processing Machine XR Training System

**OSU CS 461 Capstone — CS.062 | Fall 2026**  
**Engine:** Unity 6.6 (6000.6.5f1), C#

An extensible training application for learning to operate woodworking machinery, initially the Weinig RF Press. The system uses a shared procedural training engine with replaceable interaction environments. The fall prototype uses photographs; physical-machine mobile AR guidance is planned for subsequent development.

The desktop computer and projector training scenarios were accepted by the project partner as substitutes for the Weinig-specific fall scenario. A live demonstration, recorded video and working Windows build are available as reported by the team. Machine-specific training awaits winter expert consultation. The application does not control real machinery or replace supervised instruction.

## Current functionality

- Machine, training mode and procedure selection.
- Exploration, Guided and Assessment modes.
- Photo viewpoint navigation, mouse/touch input, pan and zoom.
- Configurable machine components, actions and procedures.
- Ordered step and simulated state validation, feedback and training summaries.
- Local JSON session recording implemented in source; issue #37 is in review.

The source supports these behaviors; scene setup and acceptance tests must be verified at the release commit. See [requirements](docs/requirements.md) and [design](docs/design.md) for scope and status.

## Run the Windows prototype

A Windows standalone build has been produced. The proposed versioned distribution is GitHub Releases, `v0.0.1` (pre-release).

1. Open the [repository releases page](https://github.com/2026-2027-Capstone-Projects/CS.062-XR-Training-for-Wood-Machinery-Operation/releases).
2. Once the release is published, download its Windows build ZIP and extract the entire archive into a local directory.
3. Launch the included application executable. Keep the executable and companion build files together. Unity is not required.
4. Choose a mode and machine; select a procedure for Guided or Assessment mode. In Exploration, inspect components; in Guided or Assessment, follow the procedure and review results.

**Before submission:** confirm the exact release URL, executable name, source commit, Windows architecture and successful outside-team download/run. Do not claim the proposed release is live until published.

## Development quickstart

Requirements: Git, repository access, Unity Hub and Unity Editor **6000.6.5f1**. Install Windows Build Support as needed for the Windows player and Linux Build Support for local Linux builds. Package versions are managed through `Packages/manifest.json` and `Packages/packages-lock.json`.

```bash
git clone https://github.com/2026-2027-Capstone-Projects/CS.062-XR-Training-for-Wood-Machinery-Operation.git
cd CS.062-XR-Training-for-Wood-Machinery-Operation
```

1. In Unity Hub, select **Add project from disk** and choose the `Photo Based Interaction/` folder directly inside the cloned repository (containing `Assets`, `Packages` and `ProjectSettings`). The old prototype project path is no longer used.
2. Open using Unity 6000.6.5f1 and wait for package resolution and asset import.
3. Open `Assets/Scenes/Main Scene.unity` within the Unity project (repository-relative path: `Photo Based Interaction/Assets/Scenes/Main Scene.unity`). The application uses this single scene for normal training and menu navigation.
4. Press Play. The main menu should allow selection of the training mode and machine, and a procedure where required.
5. Run a desktop or projector scenario; test a correct action, an incorrect action and completion in Guided mode. Stop Play mode when finished.

## Build

Use **File → Build Profiles** and select the desired standalone target. Confirm `Assets/Scenes/Main Scene.unity` is enabled as the startup scene in the build profile. Do not substitute `DUPESampleScene.unity` for the startup scene. For distribution, build the Windows player, exercise the resulting executable outside the editor, and ZIP the entire output directory. Record the source commit and follow the release process in [design](docs/design.md).

The CI build target remains **StandaloneLinux64**. It is a build-health check, not the Windows release artifact.

Future mobile AR development uses Unity's standard AR Foundation, ARCore/ARKit providers, XR Plug-in Management and XR Interaction Toolkit as appropriate. Install the necessary platform modules and verify package/provider configuration before mobile development. Mobile distribution is deferred.

## Testing

The earlier prototype used `RaycastHit_SelectsCorrectObject`. That test is historical evidence, not verification of the present training application. New tests are needed for the current system.

Use **Window → General → Test Runner → PlayMode** to run the training integration tests once implemented. Planned initial coverage: valid step advancement and state changes, incorrect and out-of-order actions, invalid definitions, reset, mode-specific hints and session output. See [design](docs/design.md) for further coverage.

Reuse the Checkpoint 1 CI approach: `.github/workflows/ci.yml` uses GameCI Unity Builder (`game-ci/unity-builder@v4`) for `StandaloneLinux64`, and `.github/workflows/unity-tests.yml` uses GameCI Unity Test Runner (`game-ci/unity-test-runner@v4`) for PlayMode tests and test-result artifacts. Update both workflows for the current Unity project (set `projectPath` to `Photo Based Interaction` in both GameCI workflows). Keep independent jobs/workflows and run build and tests on every pull request to `main`. The exact updated configuration remains to be verified. Verify the workflow names, required checks and passing results at the named commit. No current training test success is claimed.

## Session data

The supplied Training Engine source writes JSON under `Application.persistentDataPath/TrainingSessions`. Records include session identifiers, timestamps, step results and interaction events. Check the relevant platform's persistent data directory when reviewing a run. Issue #37 remains in review; validate actual save/retrieval at the release commit. Access, retention and research-data handling remain to be agreed; do not commit real learner records.

## Documentation

- [Requirements](docs/requirements.md)
- [Technical design](docs/design.md)
- [Risk register](docs/risks.md)
- [Contribution guidelines](CONTRIBUTING.md)
- [AI context](AGENTS.md)
- [Project board](https://github.com/orgs/2026-2027-Capstone-Projects/projects/6/views/1)

A showcase webpage is requested for December 11, 2026; GitHub Pages is proposed. Public publication is not authorized. Keep partner materials within authorized access boundaries.

Code and asset licensing: no current licensing agreement was recorded at Checkpoint 1; verify before redistribution beyond the authorized audience.
