# Technical Design — Weinig RF Press Training System

**Project:** OSU CS 461 Capstone, CS.062 — XR Training for Wood Machinery Operation  
**Status:** Fall Week 10 draft, revised 2026-12-06; based on December 4 scripts and reported demonstrations. Verify against the submission commit.  
**Stack:** Unity 6.6 (6000.6.5f1), C#. Unity project resides in `Photo Based Interaction/` directly under the repository (`Assets/`, `Packages/`, `ProjectSettings/`). Startup scene: `Assets/Scenes/Main Scene.unity` relative to the Unity project.  
**Primary specifications:** *Mobile Augmented Reality Training for the Weinig RF Edge-Bonded Press — Student Project Brief and Development Roadmap* (November 19, 2026) and *Interactive Photo-Based Training for the Weinig RF Edge-Bonded Press — Detailed Usage Scenario*.  
**Domain authority:** Weinig RF edge-bonded press SOP, revision 3, header dated 03/04/2025; validate approval/current revision and safety-related instructional content with the equipment expert.  
**Project management:** Student team owns implementation, testing, documentation, and backlog; faculty supervisor is Product Owner.

> **Implementation status:** The supplied December 4 C# source implements the shared procedural training, photo presentation, menus, UI and local JSON logging. Desktop computer and projector demonstrations were accepted by the Product Owner. The application was demonstrated to the professor, with a recorded demo and working Windows build provided through GitHub. A Unity Web build has also been produced; GitHub Pages is the selected fall distribution channel. As of December 6, the local Linux build and GitHub Actions build and PlayMode test workflows are reported passing. Final integration PRs, final default-branch SHA, serialized asset verification, deployment URL/provenance and outside-team execution remain pending.

## 1. System context and requirements

The product is a **training-only application** that teaches operating and safety procedures for the Weinig RF edge-bonded press, initially through interactive reference photographs on phones/tablets and later through machine-registered mobile AR. Learners first have access to an **exploration mode**, where tapping a labeled or interactive area of a machine photograph explains what it is and what it does. Learners can then practice ordered procedures in guided training, and complete an assessment with fewer hints. The app will help learners identify controls and machine states, practice procedures, recognize incorrect actions, receive feedback, and review logged results.

The first complete scenario is **simulated startup, SOP §8.1**, using the six steps summarized in the project brief and photographs such as SOP Figures 8–12. The SOP, not the brief's paraphrase, governs final training content. Any missing, ambiguous, or safety-critical procedure must be clarified with the designated expert rather than invented by the team.

### Required capabilities

| Requirement | Design response |
| --- | --- |
| Ordered SOP procedures, prerequisites, outcomes, invalid actions | Procedure `ScriptableObject` definitions interpreted by a shared Training Engine |
| Exploration, guided training and assessment modes | Exploration shows feature descriptions without performing machine actions; guided training and assessment share **the same** SOP rules with different hints/feedback |
| Reusable descriptions of machine features | `MachineComponent` assets hold stable IDs, names, descriptions and interaction definitions; spatial anchors reference the same assets |
| Interactive SOP/reference photographs | Photo input module raycasts against prefab-authored BoxColliders and passes their `MachineComponent` references to the Interaction Engine |
| Mobile AR guidance on a selected real-machine reference | Later AR input/tracking module using image/marker registration; same interaction and training contracts |
| Persistent step-level session trace and summary | Session event collection and file export **inside the Training Engine module** |
| Reusability across procedures and environments | Replaceable input modules; shared Interaction, Training, and UI Engines |
| Mobile usability and accessibility | Touch-friendly UI, readable prompts, clear recovery/navigation, testing on supported devices |
| Safety and authorization boundaries | All actions simulated; **no interface to energize, command, or read/control the actual press** |

**Scope boundaries:** A full 3D reconstruction, full VR trainer, continuous recognition of all machine parts, moving-control tracking, and automatic sensing of the physical machine are **not required** for the baseline delivery. Prior 3D scanning and Quest 2 research may remain as optional future work. Training supplements but does not replace approved SOPs, supervision, or machine operation authorization.

## 2. Current implementation and earlier prototypes

The current photo-based application replaces the earlier object-selection and transform-editing prototype as the fall training deliverable. Earlier editor, mobile AR and Quest 2 demonstrations are proof-of-concept work, not integrated Weinig training or AR acceptance evidence.

The December 4 script snapshot contains `TrainingManager`, `InteractionModule`, `UIEngine`, `UIManager`, `PhotoManager`, `PhotoInputModule`, and their data definitions. The desktop and projector scenarios demonstrate reuse of the training architecture. The snapshot does not contain serialized scene/asset configuration or tests; verify those against the checkpoint commit. The team confirms that `Main Scene.unity` is the startup scene and normal use does not change Unity scenes; the menu, training panels and photo views are managed within this scene. `DUPESampleScene.unity` is also present but is not the specified startup scene. Session logging is implemented in the supplied scripts and remains in review (issue #37).

Project board snapshot (December 5): architecture review [#32](https://github.com/2026-2027-Capstone-Projects/CS.062-XR-Training-for-Wood-Machinery-Operation/issues/32), training modes [#34](https://github.com/2026-2027-Capstone-Projects/CS.062-XR-Training-for-Wood-Machinery-Operation/issues/34), Training Engine [#35](https://github.com/2026-2027-Capstone-Projects/CS.062-XR-Training-for-Wood-Machinery-Operation/issues/35) and Interaction System [#36](https://github.com/2026-2027-Capstone-Projects/CS.062-XR-Training-for-Wood-Machinery-Operation/issues/36) are marked Done. Android/iOS QR-anchor demonstrations [#29](https://github.com/2026-2027-Capstone-Projects/CS.062-XR-Training-for-Wood-Machinery-Operation/issues/29) and [#28](https://github.com/2026-2027-Capstone-Projects/CS.062-XR-Training-for-Wood-Machinery-Operation/issues/28) are also marked Done; these are standalone XR proofs of concept. Session logging [#37](https://github.com/2026-2027-Capstone-Projects/CS.062-XR-Training-for-Wood-Machinery-Operation/issues/37) is in review, and CI tests [#26](https://github.com/2026-2027-Capstone-Projects/CS.062-XR-Training-for-Wood-Machinery-Operation/issues/26) were in the backlog at that snapshot; the December 6 update reports the regression suite and CI workflows passing. Verify the issue/PR status after final integration. Board status is not a substitute for verifying the submission commit.

The Checkpoint 1 CI build and PlayMode workflows are the historical baseline. The current `Photo Based Interaction` project has a dedicated PlayMode suite, separate runtime/test assemblies and successful reported Linux build and CI test runs. Retain `StandaloneLinux64` as the CI build target; verify both workflows at the submission commit after final PRs merge.

## 3. System Architecture

The application uses a modular, data-driven architecture to support different training environments while keeping core logic reusable. Three core modules remain: Training Engine, Interaction Engine and UI Engine. Photo presentation is the first replaceable environment; AR is a later integration. Machine-specific information is configured in Unity assets rather than implemented in machine-specific scripts.

### Module overview

```mermaid
flowchart TD
    D[Machine and procedure assets] --> T[Training Engine]
    P[Photo Input Module] --> I[Interaction Engine]
    A[Future AR Input Module] --> I
    V[Future VR Input Module] --> I
    I -->|Component and action| T
    I <-->|Control interface and action| U[UI Engine]
    T -->|Step, state and feedback events| U
    T -->|Step and state events| E[Photo Manager]
    C[Photo catalog and prefabs] --> E
    E -->|Current photo and anchors| P
    T --> L[Session records and JSON export]
```

*Figure 1. Interchangeable input modules supply logical machine components to the shared Interaction Engine. The Training Engine owns progression and simulated state; environment modules respond to its events.*

**Training Engine:** Manages procedures, progress, state validation, training modes, hints, feedback and session results. Procedure definitions are Unity ScriptableObjects with ordered, inline step entries. The engine compares an attempted component and action with the active step, checks required state flags, applies configured state changes on success and advances the procedure. It records actions and session results and exports them to JSON. It does not reference photographs, camera input, colliders or AR tracking.

**Interaction Engine:** Processes a logical `MachineComponent` independently of its representation or input source. Direct actions are passed to the Training Engine; multi-position controls request the UI Engine to present available actions. UI callbacks are routed through the Interaction Engine. Exploration requests information and does not modify training state. The engine tracks a temporary component selection, not the state of the physical or simulated machine.

**UI Engine:** Manages instructions, component information, feedback, progress, hints and session summaries. A reusable action panel generates a button for each configured action. The UI sends actions back through the Interaction Engine and does not determine correctness. `UIEngine` handles the main menu, builds the mode dropdown and machine/procedure buttons, starts sessions, and switches between menu and training panels. `UIManager` handles the training interface, including instructions, feedback, hints, progress, control panels and summaries. `TrainingMenu` also exists in the supplied source; its scene usage has not been verified.

**Input Modules:** Replaceable modules capture photo-based, AR or VR input and forward a logical component reference through a common method. The photo input module handles tap detection, UI filtering, collider raycasts, single-finger pan and pinch zoom. Future AR modules will resolve tracked interaction points to the same component assets.

**Environment Presentation:** Loads representations of machine components and updates them from the current training state. The photo manager loads authored prefabs and displays highlights or state overlays as appropriate. A separate photo catalog maps procedure steps to recommended views and stores photo navigation links. Future AR implementations will have their own presentation assets, not modifications to core procedure data.

### Machine and procedure definitions

| Definition | Responsibility |
|---|---|
| MachineDefinition | Machine identity, description and available procedures. |
| MachineComponent | Stable identity, description, interaction type and supported actions. |
| TrainingProcedure | Procedure identity, initial simulated state flags and ordered steps. |
| TrainingStep | Stable step ID, instruction, expected component/action, prerequisites, state changes, verification flag and optional hints. Inline data, not a separate asset. |
| PhotoCatalog | Photo IDs, prefab references, neighboring view IDs and optional step-to-view mappings for one machine. |
| PhotoView prefab | Photo sprite, visually positioned BoxColliders, component references and optional visual indicators. |
| TrainingSession | Runtime session identity, mode, timing, results and events; not stored on reusable authoring assets. |

Machine components do not reference procedures or contain collider placement coordinates. Multiple steps, procedures and environment prefabs can reference the same component. Action identifiers and state flags are configurable strings, so new selector positions and standard state changes do not require changes to source code. A procedure's list order is the execution order. The first release does not support branching or unrestricted simulation.

### Interaction flow

```mermaid
sequenceDiagram
    participant P as Input Module
    participant I as Interaction Engine
    participant U as UI Engine
    participant T as Training Engine
    participant E as Environment
    P->>I: Interact(component)
    I->>T: Validate selection
    alt Incorrect selection
        T-->>U: Feedback
    else Multi-position control
        I->>U: Display available actions
        U->>I: Selected action
        I->>T: Submit action
    else Direct control
        I->>T: Submit configured action
    end
    opt Valid action
        T->>T: Update state and advance step
        T-->>U: Feedback and next instruction
        T-->>E: State and step changed
    end
```

*Figure 2. UI-assisted component interaction. In Exploration Mode, the Interaction Engine instead requests component information without attempting a procedural action.*

A neutral tap, drag or pinch does not submit an action. An incorrect selection is counted once and does not open a control panel. An incorrect action leaves the current step and simulated state unchanged. Stale control-panel callbacks are ignored after selection, photo or step changes. The training engine distinguishes wrong component, wrong action, later-step control, missing prerequisites and incomplete verification. The current verification flag classifies a wrong answer as incomplete verification; it does not independently sense a machine condition. More complex verification remains to be designed with the equipment expert.

### Training modes

**Exploration:** Users navigate photographs and select available components to read descriptions. No procedure progression or grading takes place.

**Guided:** Users complete an ordered procedure with instructions, retries, feedback and configurable hints. The environment may navigate to the relevant photograph. Highlights are available on hint request (or may be configured to remain on).

**Assessment:** Users complete the same procedure with restricted assistance. The current UI still displays step instructions and progress. Incorrect actions are logged with their internal error classifications, but the default feedback does not disclose the correct answer. Highlights and hints are disabled. Automatic navigation is optional (`autoNavigateAssessment`); leave it disabled for independent assessment unless the approved assessment design requires otherwise. Completion does not establish operational competence.

### Simulated state and presentation

The Training Engine maintains a set of active logical state flags. A step may require, set or clear flags. This is a lightweight instructional state model, not a physical simulation or machine controller. The same logical button can appear in multiple steps and produce different configured state changes. State overlays query the active flags, so returning to an earlier view does not reset the machine state. The photo manager may optionally choose a different photo when the current step changes.



## 4. Shared interfaces and interaction contract

| Source | Contract in the rebuild | Responsibility |
| --- | --- | --- |
| Photo/AR/VR input | `InteractionModule.Interact(MachineComponent component)` | Resolve a spatial target; do not validate procedure rules. |
| Interaction Engine | `TrainingManager.ValidateSelection(component)` | Reject incorrect selections before opening a control panel. |
| Interaction Engine | `InformationRequested(component)` / `ControlInterfaceRequested(component, version)` | Ask the UI to render descriptions or available actions. |
| UI action button | `InteractionModule.SubmitAction(component, action, version)` | Route the selected action through the shared interaction gateway; ignore stale selections. |
| Interaction Engine | `TrainingManager.SubmitAction(component, action)` | Validate action and prerequisites, apply state changes and advance on success. |
| Menu | `TrainingManager.BeginTraining(machine, procedure, mode)` | Start or replace a session. Exploration does not require a procedure. |
| Training Engine | `SessionStarted`, `StepChanged`, `StateChanged`, `StepCompleted`, `FeedbackReceived`, `HintRequested`, `ScenarioCompleted` | Notify presentation, UI and session consumers. |
| Presentation | `TrainingManager.HasState(state)` | Read simulated state for visual overlays. |
| Results | `IsStepCompleted(stepID)`, `SaveSession()` | Read completion and export session results. |

The shared contract uses a Unity asset reference at runtime and stable string IDs for session records. `TrainingStep.expectedComponent` and an anchor's `machineComponent` must reference the same asset, not merely assets with identical IDs. Direct actions submit a configured string; multi-position controls use one generic UI button prefab. `Information` components do not complete procedure steps: use a `DirectAction` component with an `identify` action for identification exercises. Exploration displays descriptions for all three interaction types and does not change simulated state.

### Generic UI and photo authoring

The Canvas remains active and owns `UIManager`; its instructions, progress, feedback, control title/description, action container, hint button and summary text are reusable. The control panel creates a standard TextMeshPro Button prefab per available action at runtime. Leave prefab `OnClick` empty; configure a layout group and preferred button height. In Assessment mode the action panel suppresses the component description. The summary text is hidden and cleared on session start and shown on scenario completion. The UI closes previous controls, removes obsolete action buttons, and brings the control panel to the front when opening it.

Each `PhotoView` prefab contains a SpriteRenderer, manually positioned BoxCollider anchors with `InteractableObject` and optional highlight children, and optional `PhotoStateVisual` overlays. The `PhotoCatalog` contains the initial view, directional navigation links and optional procedure/step-to-view mappings. `PhotoManager` instantiates the selected prefab, assigns its image to `PhotoInputModule`, refreshes state visuals and highlights, and invalidates selection when changing views. Pan and zoom move the orthographic camera, not the anchors. No photo data is required by the Training Manager.

In Guided mode, `alwaysHighlightGuided` controls whether the expected component is continuously highlighted; a hint request can highlight it until the step changes. Highlights are visible only on the current photo and do not disable other colliders. A configured step-photo mapping navigates automatically in Guided mode; no mapping means the learner navigates independently. Exploration highlights all anchors, and Assessment hides them. The photo input module ignores UI hits and distinguishes taps, single-finger pan and pinch zoom.

## 5. Machine definitions, runtime state and logging

### Machine authoring

Create one `MachineDefinition` per machine, a `MachineComponent` per logical control, and one `TrainingProcedure` per ordered exercise. Steps are inline serializable entries with `stepID`, `stepDescription`, `expectedComponent`, `expectedAction`, `requiredStates`, `setStates`, `clearStates`, `verificationStep`, and `hints`. Component actions and state flags use exact, case-sensitive strings. The component holds no procedure links or spatial transforms. Use Unity prefab editing to place anchors and reference shared component assets. Register the machine in the active menu (`UIEngine` handles the main menu; verify serialized scene wiring) and its catalog with `PhotoManager`. Standard machine additions are designed to require asset configuration rather than new machine-specific C# or scenes.

### Runtime state and session results

`TrainingManager` initializes simulated state flags from the selected procedure. Only validated actions change flags or advance the ordered list. The same control can occur in multiple steps; success is determined against the active step and its prerequisites. Incorrect selections/actions are rejected and recorded without altering the simulation. Asset definitions are not modified during a session. Session data records machine/procedure/session IDs, mode, UTC session start/end timestamps, per-step completion, attempts, errors, hints, timing and events. Events include expected and actual component/action IDs, event type, outcome and relative elapsed seconds. Exploration selections are also logged. Successful scenario completion and explicit session end call `SaveSession()` to export local JSON under `Application.persistentDataPath/TrainingSessions`. Manual saves and application pause can also save an in-progress session; quit ends a running session. Save errors are logged and the save method returns null. Verify export and retrieval in actual builds. There is no learner account service or centralized analytics. Session retention and privacy requirements remain open.

### Desktop and projector validation fixtures

The desktop computer and projector scenarios were accepted by the Product Owner as alternatives to the Weinig-specific fall scenario. They exercise the shared training architecture without requiring reviewed press-specific behavior. The PC authoring plan uses front, left, right, rear and top views, fan/GPU familiarization, and a startup exercise involving the rear PSU control and top power button. Exact configured component IDs, steps, photo mappings and projector content must be checked against the serialized assets; the source snapshot alone does not establish them.

## 6. Required initial scenario and content traceability

**Target Weinig vertical slice (winter development following the accepted desktop and projector demonstrations):** A photo-based learner journey with (1) exploration of reviewed press controls and parts and (2) the complete simulated startup procedure from SOP §8.1 in guided training. Assessment reuses that procedure with fewer hints. The six procedural steps in the professor's brief, subject to exact SOP verification, are:

1. Identify rear main-power control and simulate activation.
2. Identify and verify the emergency-stop control and ready state.
3. Identify the blinking green SIMATIC control and simulate activation; recognize steady-green state.
4. Locate RF generator cabinet and simulate its activation.
5. Select SIMATIC RF standby control.
6. Recognize blue indicator and verify simulated status/configuration.

Each step must have a documented **identification or simulated-operation action**, prerequisites, incorrect/out-of-order action handling, and completion rule. Before entering a procedure, learners can tap documented hotspots to see what the corresponding control or part is and what it does. They should then be able to finish the guided startup, make and recover from at least one procedural error, complete an assessment attempt, and obtain a session summary.

**SOP-to-training traceability matrix:** Maintain a separate expanding document linking SOP section/page/figure/step and feature description → learner interaction → engine rule or explanation → expected response → test/verification → expert clarification/status. Build it **concurrently with training content**; it is **not** a runtime dependency and does not block dummy-procedure architecture tests. The startup scenario is the first section to map. Collect and prioritize unresolved questions for the equipment expert before using any ambiguous step as finalized training guidance.

The preliminary SOP §8.1 definition maps five logical components to six ordered steps using required, set and cleared states. Finalize the definitions after winter expert consultation. Outstanding questions concern the VPN Connection key in step 1, the green SIMATIC control description, the step 6 blue RF verification indicator description, and the initial emergency-stop state. Do not treat draft definitions as reviewed machine instructions.

Additional possible modules (prioritized with Product Owner): safety/familiarization, lumber preparation, configuration, adhesive preparation, press operation, unloading/shutdown. Completeness and validated accuracy take priority over superficial broad coverage.

## 7. Mobile photo/AR strategy, platforms and deployment

### Initial photo-based trainer

Implement the first learner journey on mobile screens using SOP or instructor-approved reference photographs with clear interactive hotspots. Each hotspot references a shared `MachineComponent` asset and sends that component to the shared Interaction Engine. In exploration, this displays a feature explanation; in guided training/assessment, it identifies the requested control or initiates an explicitly simulated interaction as appropriate to the step. The photo trainer does **not** require a machine mesh, AR tracking or an active camera. Design for adequate touch targets, legible labels/cards, readable steps, recovery paths and common screen sizes.

### Required later machine-registered AR milestone

Use **marker/image-target anchoring first** on a safe designated reference near the real press. Display contextual labels, feature explanations, highlights and procedural guidance for at least one approved reference area on the press. Measure target tracking reliability, illumination/distance constraints, camera alignment, occlusion and loss/recovery of tracking. Use the **same procedure state and interaction contracts** as the photo trainer; the AR module replaces input/tracking, not Training Engine logic.

For platform AR, use the team's selected Unity tooling as appropriate: AR Foundation, ARCore XR Plug-in (Android), ARKit XR Plug-in (iOS), XR Plug-in Management and XR Interaction Toolkit. Confirm the installed compatible package versions and enabled providers in the project. Avoid creating a custom replacement XR tracking framework.

### Fall walking skeleton deployment

The November 1, 2026 proposal for Google Play internal testing and TestFlight external beta was provisional and not approved at Checkpoint 1. The photo-first development direction and accepted desktop/projector scenarios supersede that working fall scope. On December 6 the project manager confirmed GitHub Pages as the fall distribution channel for the Unity Web build. The working Windows standalone build is a fallback, not the selected channel. Confirm the applicable course deployment category and publication authorization; acceptance of the demonstrated content does not establish either.

| Target | Distribution | Status |
| --- | --- | --- |
| Unity Web | GitHub Pages (selected) | Web build produced; exact deployed URL, source SHA, access and outside-team execution pending evidence. |
| Windows standalone | Local build / fallback distribution if needed | Working build reported; no versioned release or external installation claimed. |
| StandaloneLinux64 | GitHub Actions / GameCI | Retained CI build target, not a user delivery channel. |
| Mobile photo and AR | To be agreed | Future final-product delivery. |

The browser player uses the existing photo-based Unity application and single-scene training workflow, not a separate training engine. The selected deployment consists of the generated Web player files served by GitHub Pages; the browser executes the player. Confirm the actual Pages source or workflow, Web build settings, asset loading/compression compatibility, supported browsers, input and local session-record persistence/retrieval on the hosted build. These implementation details are not yet verified. No backend or server-side session storage is established by the Web build report.

Build from the exact named source commit using Unity's Web Build Profile. Test the complete generated output in an authorized preview environment. Publish only after verifying site visibility and authorization; repository visibility alone must not be assumed to restrict Pages access. Record the deployed URL, source SHA, deployment run or equivalent provenance, and an outside-team browser run exercising a training scenario. Rebuild from the named commit if the candidate predates the final integration. If using Windows instead, package the entire player output as a ZIP, tag the source commit, and record the release URL and outside-team download/extraction/launch/run. A recorded video and the live professor demonstration remain supporting evidence, not independent deployment verification.

### Project showcase webpage

The Product Owner requested a webpage showing the project, demonstrations and progress by December 11, 2026. GitHub Pages is the selected host for the Unity Web demo. The interactive player can serve as the demo portion of the showcase; verify that the page also communicates project objectives and progress. The full showcase was not an original fall checkpoint requirement. Public publication of restricted partner material has not been authorized; confirm appropriate content permissions and visibility before publication.

### Final mobile delivery and device support

The final product requires mobile photo training and machine-registered AR on supported smartphones/tablets. The final release channel, device/OS list, package versions, provider settings and installation instructions remain to be agreed. Google Play and TestFlight are possible future channels, not current commitments. Use Unity Build Profiles and appropriate platform build modules; iOS signing requires authorized credentials and macOS/Xcode. Full 3D and VR remain optional.

### Build health, staging and rollback

The current CI uses `.github/workflows/ci.yml` for a `StandaloneLinux64` build (`game-ci/unity-builder@v4`) and `.github/workflows/unity-tests.yml` for PlayMode tests (`game-ci/unity-test-runner@v4`). Both target `Photo Based Interaction/`; the test workflow runs on pushes to `main`, pull requests targeting `main`, and manual dispatch. It uploads test results from `artifacts/playmode` using an explicit path. Local Linux and both CI workflows are reported passing as of December 6, 2026. Verify the final PRs, required checks and green runs at the named submission SHA. The earlier raycast test is historical evidence only.

**Assembly separation.** Application scripts are compiled into a runtime assembly independent of NUnit. The dedicated PlayMode test assembly references the runtime assembly and Unity Test Framework/NUnit, and is excluded from ordinary player builds. A prior local Linux linker failure involving `nunit.framework` was resolved by rebuilding the test configuration; the smoke test and a normal Linux build with tests present then succeeded. The test runner artifact upload was corrected to use the explicit configured path rather than an output that may be missing on failure.

**Failure evidence.** Retain earlier failed build/test configuration runs and subsequent successful runs as CI recovery evidence. Separately capture an unchanged regression test failing after an intentional production-code defect on an isolated branch, restore the code, and record the passing run. Do not merge the broken version. Final regression evidence is pending.

Use the Unity Editor, local Web previews and standalone development builds to exercise changes before release. Verify the exact authorized hosted build or Windows ZIP outside the development environment. Require reviewed PRs for changes, particularly procedural rules, logging schema, dependencies, Pages configuration and release access. Safety content additionally needs expert review. Proposed rollback: preserve known-good Web build artifacts and source SHAs; redeploy the last verified authorized Web artifact using the documented Pages publishing mechanism, or revert the faulty change through a reviewed PR and rebuild. If no known-good deployment exists, disable faulty or unauthorized hosting and correct before republishing. For Windows, retain known-good tagged ZIPs and mark or withdraw a faulty release; redistribute the previous working version when available. Never silently replace a release tag. Verify actual rollback steps once the Pages deployment method is confirmed.

## 8. Implementation progression and verification plan

### Architecture implementation sequence (completed foundation and future work)

1. Integrate the shared data and runtime scripts; migrate obsolete standalone `TrainingStep` assets into inline procedure steps and remove duplicate class definitions.
2. Wire the reusable scene, generic UI and one photo prefab; verify exploration and direct actions.
3. Configure the PC fixture with all five views, fan/GPU descriptions, PSU selector and power button; run Guided and Assessment modes without new machine-specific C#.
4. Add the Weinig assets, reviewed instructions and six-step procedure; maintain the SOP traceability matrix concurrently.
5. Validate mobile touch behavior, visual state, logging, accessibility and domain-approved evaluation rules.
6. Integrate machine-registered AR input using the same component references and training procedure, without modifying shared validation rules.

### Verification

- **Training validation (implemented PlayMode suite):** `PlayModeIsActive`, `CorrectInteraction_AdvancesTraining`, `IncorrectInteraction_DoesNotAdvanceTraining`, and `OutOfSequenceInteraction_IsRejected`. The three component tests exercise `TrainingManager` directly using in-memory machine/component/procedure definitions; they verify valid progression, state updates, rejection/error recording and sequence enforcement. The suite is reported passing. It does not validate the complete Interaction Engine, UI, photo gestures, or actual Weinig procedures.
- **Additional Training Engine coverage (planned):** invalid/duplicate step IDs, unreachable prerequisites, invalid components, reset/restart, mode-specific hints, complete session and JSON export/retrieval.
- **PlayMode/integration (planned):** collider to component reference, information panel, runtime action-button creation, callback version invalidation, highlights, photo switching, state overlay persistence, UI filtering and no tap on pan/pinch.
- **PC fixture:** complete the two-step startup and verify that adding its components, photos and procedure required only assets; inspect the exported JSON. Verify exploration of unrelated components and assessment restrictions.
- **Weinig scenario:** validate the full reviewed six-step flow and recover from errors; review content with equipment expert; verify acceptance criteria and summary independent of the PC test.
- **Mobile and AR:** verify portrait/landscape alignment, supported device builds, tracking acquisition/loss recovery, and reuse of procedural logic. AR tracking is future work.
- **CI (implemented; final evidence pending):** independent Linux build and PlayMode test workflows reported passing for the current project. Capture final green runs at the submission SHA and an unchanged-test production regression failure; confirm required checks and reviewed PRs. EditMode coverage may be added later if useful.

**Initial integration exit criterion:** the PC fixture completes both steps and exports a result without machine-specific scripts. **Photo-training exit criterion:** the reviewed Weinig scenario meets its acceptance criteria. **AR reuse exit criterion:** at least one feature and procedure step work with registered AR input using the same core rules.

## 9. Decisions, open questions and maintenance

### Architecture decisions (current baseline)

- Retain three core engines and replaceable input/presentation modules.
- Use reusable logical component assets, ordered inline steps and configurable action/state strings; no component-to-step reverse links.
- Use Unity prefabs for spatial placement, not custom coordinate reconstruction. Keep photo catalogs outside core procedure data.
- Separate Exploration, Guided and Assessment; use the same validator in both procedural modes.
- Use a generic action-button prefab and event-driven UI. Keep validation and simulated state in Training Engine.
- Validate the PC fixture before implementing the reviewed Weinig scenario; no new machine-specific code for standard controls.
- Preserve the photo-first, AR-later roadmap. Do not claim a validated release or real-machine operating competency.

### Open decisions / Product Owner and equipment-expert questions

- Which specific press features should have exploration descriptions at first release, and who reviews their names, functions and safety notes against the current approved SOP?
- Should learners freely skip exploration, or must they explore a minimum set of features before guided training?
- Which training steps are **identification tasks** (tap the correct control), and which require **explicit simulated operation**? Which operations need a control panel versus a direct action?
- What hints, retries, scoring, error-handling and delayed feedback should assessment allow?
- What photo hotspot indicators, information-card layout and accessibility behaviors are preferred on mobile?
- Does the implemented local JSON schema (including exploration events and relative event timing) meet partner needs, and what access, retention and export requirements apply?
- Which mobile devices/OS versions and safe real-machine AR references are supported? What delivery channel and timeline does the Product Owner approve?
- Is the supplied SOP revision current, and what permissions/attributions are needed for press photographs and training material? Public webpage publication is not authorized. What approval is needed?
- Does the selected GitHub Pages channel satisfy the course criterion, and what authorized URL, build settings, publishing method, source SHA and outside-team execution evidence establish deployment?

### Maintenance

Update this living document as reviewed pull requests establish real interfaces, tests, state transition rules, SOP references or deployment decisions. Replace *proposed* wording with verified code paths and commit/PR evidence after integration. Keep the separate SOP-to-training traceability matrix and clarification log current as training content is added; avoid asserting unreviewed machine instructions as authoritative.
