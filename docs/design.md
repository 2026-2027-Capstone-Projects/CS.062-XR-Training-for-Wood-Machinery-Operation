# Technical Design — Weinig RF Press Training System

**Project:** OSU CS 461 Capstone, CS.062 — XR Training for Wood Machinery Operation  
**Status:** Revised 2026-12-02 — data-driven photo-training implementation baseline; Unity integration and acceptance tests remain to be verified.  
**Stack:** Unity 6.6 (6000.6.5f1), C#. Existing Unity project reported at `Unity Project Files/Demo Interactive Application/` (**verify in repository**).  
**Primary specifications:** *Mobile Augmented Reality Training for the Weinig RF Edge-Bonded Press — Student Project Brief and Development Roadmap* (November 19, 2026) and *Interactive Photo-Based Training for the Weinig RF Edge-Bonded Press — Detailed Usage Scenario*.  
**Domain authority:** Weinig RF edge-bonded press SOP, revision 3, header dated 03/04/2025; validate approval/current revision and safety-related instructional content with the equipment expert.  
**Project management:** Student team owns implementation, testing, documentation, and backlog; faculty supervisor is Product Owner.

> **Implementation status:** The December 2 rebuild supplies C# source for the shared training system, photo presentation and generic UI. The team is configuring a desktop-PC photo prototype, including fan and GPU interaction points. Compilation, end-to-end training, mobile testing and Weinig acceptance are not established by this document. Earlier editor, AR and VR demos are separate evidence.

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

## 2. Reported starting point (verify before integration)

Earlier prototype work included Unity editor raycast selection (`InputMaster`, `Interactable.OnInteract()`), TextMeshPro translation/rotation controls, Android and iOS AR demonstrations, and a Meta Quest 2 VR button/callback demonstration. These are **not yet evidence of an integrated SOP-driven training product**. The reported `InputMaster` implementation selects via a camera raycast, does not automatically clear selection on a raycast miss, and could repeatedly call `OnInteract()` if input is held; adapt or replace that behavior rather than assuming it is safe for procedural action events.

Existing GitHub Actions reportedly include separate Unity build and PlayMode test workflows (`.github/workflows/ci.yml` and `.github/workflows/unity-tests.yml`). The existing raycast-selection test covers an editor interaction, not the procedural Training Engine. **Verify workflow status, package versions, build paths, and current scene behavior on the integration branch.**

## 3. Proposed System Architecture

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

**UI Engine:** Manages instructions, component information, feedback, progress, hints and session summaries. A reusable action panel generates a button for each configured action. The UI sends actions back through the Interaction Engine and does not determine correctness. A generic menu can select a machine, procedure and training mode.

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

**Assessment:** Users complete the same procedure with restricted assistance. Incorrect actions are logged with their internal error classifications, but the default feedback does not disclose the correct answer. Highlights and hints are disabled. Automatic navigation is optional (`autoNavigateAssessment`); leave it disabled for independent assessment unless the approved assessment design requires otherwise. Completion does not establish operational competence.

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

The Canvas remains active and owns `UIManager`; its instructions, progress, feedback, control title/description, action container, hint button and summary text are reusable. The control panel creates a standard TextMeshPro Button prefab per available action at runtime. Leave prefab `OnClick` empty; configure a layout group and preferred button height. In Assessment mode the action panel suppresses the component description. The baseline produces summary text, not an automatically opened summary panel or a styled results dashboard.

Each `PhotoView` prefab contains a SpriteRenderer, manually positioned BoxCollider anchors with `InteractableObject` and optional highlight children, and optional `PhotoStateVisual` overlays. The `PhotoCatalog` contains the initial view, directional navigation links and optional procedure/step-to-view mappings. `PhotoManager` instantiates the selected prefab, assigns its image to `PhotoInputModule`, refreshes state visuals and highlights, and invalidates selection when changing views. Pan and zoom move the orthographic camera, not the anchors. No photo data is required by the Training Manager.

In Guided mode, `alwaysHighlightGuided` controls whether the expected component is continuously highlighted; a hint request can highlight it until the step changes. Highlights are visible only on the current photo and do not disable other colliders. A configured step-photo mapping navigates automatically in Guided mode; no mapping means the learner navigates independently. Exploration highlights all anchors, and Assessment hides them. The photo input module ignores UI hits and distinguishes taps, single-finger pan and pinch zoom.

## 5. Machine definitions, runtime state and logging

### Machine authoring

Create one `MachineDefinition` per machine, a `MachineComponent` per logical control, and one `TrainingProcedure` per ordered exercise. Steps are inline serializable entries with `stepID`, `stepDescription`, `expectedComponent`, `expectedAction`, `requiredStates`, `setStates`, `clearStates`, `verificationStep`, and `hints`. Component actions and state flags use exact, case-sensitive strings. The component holds no procedure links or spatial transforms. Use Unity prefab editing to place anchors and reference shared component assets. Register the machine with `TrainingMenu` and its catalog with `PhotoManager`. Standard machine additions require no new C# or scene.

### Runtime state and session results

`TrainingManager` initializes simulated state flags from the selected procedure. Only validated actions change flags or advance the ordered list. The same control can occur in multiple steps; success is determined against the active step and its prerequisites. Incorrect selections/actions are rejected and recorded without altering the simulation. Asset definitions are not modified during a session. Session data records machine/procedure/session IDs, mode, timestamps, per-step completion, attempts, errors, hints, timing and events. Successful scenario completion calls `SaveSession()` to export local JSON under `Application.persistentDataPath/TrainingSessions`; export failures must be tested. There is no learner account service or centralized analytics. Session retention and privacy requirements remain open.

### PC validation fixture

The PC is a development fixture for generic functionality, not the target product. It uses five independently authored views (front, left, right, rear, top) and an initial front view. Fan and GPU are information-only components. The rear PSU switch is a multi-position component (`off`, `on`), with a two-step startup procedure: confirm the pictured PSU is ON (`psu-on` initial state; `verify-psu` sets `psu-verified`), then press the top power button (`press-power`, action `press`, requires `psu-on` and `psu-verified`, sets `pc-powered-on`). The verification is simulated; the software cannot sense the physical PSU. Test the power button first, the incorrect PSU answer, a correct answer, and completion; test fan/GPU exploration and rejection during unrelated training steps. Empty step-photo mappings allow independent navigation; optional rear/top mappings demonstrate automatic guidance. No machine-specific C# should be required. A separate component-identification exercise can reuse the same anchors if fan/GPU are configured as `DirectAction` with `identify`. The team has reported adding the fan and GPU anchors; remaining configuration and full test results are not confirmed.

## 6. Required initial scenario and content traceability

**Target Weinig vertical slice (after generic PC validation):** A photo-based learner journey with (1) exploration of reviewed press controls and parts and (2) the complete simulated startup procedure from SOP §8.1 in guided training. Assessment reuses that procedure with fewer hints. The six procedural steps in the professor's brief, subject to exact SOP verification, are:

1. Identify rear main-power control and simulate activation.
2. Identify and verify the emergency-stop control and ready state.
3. Identify the blinking green SIMATIC control and simulate activation; recognize steady-green state.
4. Locate RF generator cabinet and simulate its activation.
5. Select SIMATIC RF standby control.
6. Recognize blue indicator and verify simulated status/configuration.

Each step must have a documented **identification or simulated-operation action**, prerequisites, incorrect/out-of-order action handling, and completion rule. Before entering a procedure, learners can tap documented hotspots to see what the corresponding control or part is and what it does. They should then be able to finish the guided startup, make and recover from at least one procedural error, complete an assessment attempt, and obtain a session summary.

**SOP-to-training traceability matrix:** Maintain a separate expanding document linking SOP section/page/figure/step and feature description → learner interaction → engine rule or explanation → expected response → test/verification → expert clarification/status. Build it **concurrently with training content**; it is **not** a runtime dependency and does not block dummy-procedure architecture tests. The startup scenario is the first section to map. Collect and prioritize unresolved questions for the equipment expert before using any ambiguous step as finalized training guidance.

Additional possible modules (prioritized with Product Owner): safety/familiarization, lumber preparation, configuration, adhesive preparation, press operation, unloading/shutdown. Completeness and validated accuracy take priority over superficial broad coverage.

## 7. Mobile photo/AR strategy, platforms and deployment

### Initial photo-based trainer

Implement the first learner journey on mobile screens using SOP or instructor-approved reference photographs with clear interactive hotspots. Each hotspot references a shared `MachineComponent` asset and sends that component to the shared Interaction Engine. In exploration, this displays a feature explanation; in guided training/assessment, it identifies the requested control or initiates an explicitly simulated interaction as appropriate to the step. The photo trainer does **not** require a machine mesh, AR tracking or an active camera. Design for adequate touch targets, legible labels/cards, readable steps, recovery paths and common screen sizes.

### Required later machine-registered AR milestone

Use **marker/image-target anchoring first** on a safe designated reference near the real press. Display contextual labels, feature explanations, highlights and procedural guidance for at least one approved reference area on the press. Measure target tracking reliability, illumination/distance constraints, camera alignment, occlusion and loss/recovery of tracking. Use the **same procedure state and interaction contracts** as the photo trainer; the AR module replaces input/tracking, not Training Engine logic.

For platform AR, use the team's selected Unity tooling as appropriate: AR Foundation, ARCore XR Plug-in (Android), ARKit XR Plug-in (iOS), XR Plug-in Management and XR Interaction Toolkit. Confirm the installed compatible package versions and enabled providers in the project. Avoid creating a custom replacement XR tracking framework.

### Delivery and device support

**Supported target device models/OS versions and distribution channels remain to be confirmed.** The brief requires compatible smartphones/tablets and documented, reproducible installation/test steps; it does not prescribe Google Play, TestFlight, or a Quest build. The previous (2026-11-01) proposal for Google Play internal testing and TestFlight external beta is a **historical provisional distribution plan**, not an approved product requirement. Reassess it with the Product Owner against the photo-first milestone, actual term calendar, signing/account availability and external-tester expectations. No store release is claimed as completed.

Original project build choices: Unity 6.6 (6000.6.5f1), C#, Unity Build Profiles, Android/iOS Build Support, and a macOS/Xcode system for signed iOS player builds. Record confirmed devices, package versions, provider settings, exact build steps and distribution path after verification. Quest 2/VR and full 3D content remain optional extensions, not dependencies.

## 8. Implementation sequence and verification plan

### Architecture implementation sequence

1. Integrate the shared data and runtime scripts; migrate obsolete standalone `TrainingStep` assets into inline procedure steps and remove duplicate class definitions.
2. Wire the reusable scene, generic UI and one photo prefab; verify exploration and direct actions.
3. Configure the PC fixture with all five views, fan/GPU descriptions, PSU selector and power button; run Guided and Assessment modes without new machine-specific C#.
4. Add the Weinig assets, reviewed instructions and six-step procedure; maintain the SOP traceability matrix concurrently.
5. Validate mobile touch behavior, visual state, logging, accessibility and domain-approved evaluation rules.
6. Integrate machine-registered AR input using the same component references and training procedure, without modifying shared validation rules.

### Verification

- **EditMode/unit (planned):** validate exact action IDs, invalid/duplicate step IDs, unreachable state prerequisites, correct/incorrect component and action, later-step selection, state transitions, session reset and mode-specific hint policy.
- **PlayMode/integration (planned):** collider to component reference, information panel, runtime action-button creation, callback version invalidation, highlights, photo switching, state overlay persistence, UI filtering and no tap on pan/pinch.
- **PC fixture:** complete the two-step startup and verify that adding its components, photos and procedure required only assets; inspect the exported JSON. Verify exploration of unrelated components and assessment restrictions.
- **Weinig scenario:** validate the full reviewed six-step flow and recover from errors; review content with equipment expert; verify acceptance criteria and summary independent of the PC test.
- **Mobile and AR:** verify portrait/landscape alignment, supported device builds, tracking acquisition/loss recovery, and reuse of procedural logic. AR tracking is future work.
- **CI:** maintain the existing build and PlayMode workflows; update regression coverage for the new architecture and verify current required status checks. Prior demo test results are not new-system results.

**Initial integration exit criterion:** the PC fixture completes both steps and exports a result without machine-specific scripts. **Photo-training exit criterion:** the reviewed Weinig scenario meets its acceptance criteria. **AR reuse exit criterion:** at least one feature and procedure step work with registered AR input using the same core rules.

## 9. Decisions, open questions and maintenance

### Architecture decisions (rebuild baseline; team review pending)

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
- What session summary/JSON schema, storage path and data retention should be used? Should exploration visits be logged at all?
- Which mobile devices/OS versions and safe real-machine AR references are supported? What delivery channel and timeline does the Product Owner approve?
- Is the supplied SOP revision current, and what permissions/attributions are needed for press photographs and training material?

### Maintenance

Update this living document as reviewed pull requests establish real interfaces, tests, state transition rules, SOP references or deployment decisions. Replace *proposed* wording with verified code paths and commit/PR evidence after integration. Keep the separate SOP-to-training traceability matrix and clarification log current as training content is added; avoid asserting unreviewed machine instructions as authoritative.
