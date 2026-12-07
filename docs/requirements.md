# Project Requirements — Wood-Processing Machine XR Training System

**Status:** Living document; draft for Fall 2026, Week 10 repository checkpoint; revised December 6, 2026  
**Product owner:** Raffaele De Amicis  
**Initial machine:** Weinig RF Edge-Bonded Press, RH 197  
**Project manager:** Owen Koster

> **Status key:** Implemented in source = functionality present in the supplied December 4 C# scripts or subsequently reported implementation; demonstrated = reported completed and shown to the Product Owner; planned = not yet verified as implemented; pending validation = machine-specific or deployment acceptance remains outstanding. Local Linux build and both CI workflows are reported passing as of December 6, 2026. These results do not establish final-commit verification or deployment acceptance. Acceptance criteria below describe intended behavior, not necessarily passed tests.

## 1. Problem and context

Industrial woodworking and wood-processing machinery has complex controls, operating procedures and safety hazards. Written SOPs and instructor demonstrations are important but provide limited opportunities for learners to practice procedural decisions and receive immediate feedback. Direct practice on physical machinery requires supervision and can expose inexperienced operators to avoidable risks.

The project will provide a training-only application that helps learners identify machine components, interpret simulated machine states, rehearse procedures, recognize incorrect actions and review their results. The application supplements the official SOP, safety training and supervised operation. It does not operate or control the physical machinery.

The Product Owner's November 19 project brief establishes a photo-first approach, followed by mobile AR guidance registered to the physical machine. A fully reconstructed 3D machine is an optional extension, not a prerequisite for the initial trainer or required final AR experience.

### Fall milestone and current scope

The original Week 10 deployment proposal (November 1, 2026) was a mobile AR walking skeleton distributed through Google Play internal testing and Apple TestFlight external beta. The proposal was provisional and was not confirmed by the Product Owner at Checkpoint 1.

The subsequent project brief established a photo-based trainer as the initial vertical slice, with the Weinig SOP §8.1 startup procedure as the first target machine-specific scenario. Expert consultation needed to finalize the machine-specific content will take place during winter term. The relevant questions have been identified and a preliminary machine and procedure definition has been prepared.

The team implemented the shared procedural training system and photo-based interaction module using desktop computer and projector scenarios. The Product Owner reviewed and accepted these demonstrations as substitutes for the Weinig-specific fall prototype. The final Weinig training and machine-registered AR objectives remain unchanged.

The application was demonstrated live to the course professor; a recorded demonstration and working Windows build were provided through GitHub. A Unity Web build has also been produced. As of December 6, GitHub Pages is the selected fall distribution channel, with Windows retained as a fallback. Final integration PRs are pending. Local Linux and GitHub Actions build/test runs are reported passing. The exact hosted URL, authorized access, build-to-commit association and outside-team execution remain to be evidenced. See `docs/design.md`. Acceptance of the demonstrated content does not, by itself, establish deployment.

The Product Owner also requested a project showcase webpage by December 11, 2026. GitHub Pages is the selected host for the Unity Web demo, which can serve as part of the showcase. The full showcase is an additional deliverable, not an agreed Week 10 checkpoint requirement. Its completeness, hosted access and publication permissions remain to be verified. Public publication of restricted partner material is not authorized.

## 2. Stakeholders and users

- **Product Owner:** Provides requirements, reviews progress and prioritizes training content.
- **Primary users:** OSU students, trainee machine operators and new learners.
- **Training stakeholders:** Authorized instructors, woodworking educators and researchers.
- **Equipment expert:** Clarifies and validates machine-specific procedures, component descriptions and safety-related content.
- **Implementation team:** Student developers maintaining the Unity application, technical documentation, tests and release artifacts.
- **Project manager:** Coordinates partner decisions, expert consultation, milestones, dependencies and checkpoint evidence.

## 3. Functional requirements

Requirement IDs from Checkpoint 1 are retained. FR-01 and FR-02 are refined to reflect the partner's photo-first, physical-machine AR scope; FR-14 through FR-17 make the updated brief and subsequent webpage request explicit. Further procedure coverage beyond the first startup scenario is prioritized with the Product Owner.

| ID | Requirement | Acceptance criterion | Current status |
| --- | --- | --- | --- |
| FR-01 | Represent the selected machine through interactive reference images and, for final delivery, machine-registered mobile AR. | A learner identifies documented training-relevant controls through photographs and receives registered guidance on at least one selected physical reference. A full 3D reconstruction is not required. | Photo framework implemented; Weinig content and integrated AR planned. |
| FR-02 | Represent the machine's relevant working environment. | Learners can navigate the approved views or reference areas necessary to complete a selected procedure. | Photo navigation implemented; machine-specific coverage pending. |
| FR-03 | Provide interactive machine controls and components. | Selecting a component displays information or initiates an explicitly simulated direct or multi-position action, according to its configured type and mode. | Implemented in source; desktop and projector demonstrations reported accepted. |
| FR-04 | Provide a structured startup procedure. | A learner completes the reviewed six-step Weinig SOP §8.1 scenario end to end; correct actions and prerequisites advance each step and the final step reports completion. | Generic procedural engine implemented; Weinig scenario definition drafted, pending expert consultation and integration. |
| FR-05 | Provide structured operating training. | A selected, reviewed operating activity can be completed using defined actions and conditions. | Planned; additional module scope to be prioritized. |
| FR-06 | Provide shutdown or safe-state training. | A learner completes a reviewed shutdown/safe-state activity with an explicit completion condition. | Planned; scope and content to be reviewed. |
| FR-07 | Provide safety checks and warnings. | Reviewed safety-related prerequisites and warnings are represented in the scenario; failing an applicable prerequisite prevents advancement. | Generic prerequisite validation implemented; domain-specific safety feedback pending. |
| FR-08 | Detect procedural errors. | Incorrect component, incorrect action, out-of-sequence action or incomplete verification is recognized where applicable without advancing the current step. A subsequent correct action allows recovery. | Validation implemented in source; scenario-path and expert validation pending. |
| FR-09 | Provide instructional prompts, hints and feedback. | Guided mode displays instructions and corrective feedback and provides hints; assessment uses the same validation with reduced assistance. | Implemented in source; usability review pending. |
| FR-10 | Track task completion, errors and training progress. | A completed session displays step completion, attempts, errors, hints and elapsed time; incomplete sessions can be recorded. | Implemented in source; runtime verification pending. |
| FR-11 | Record session data for later analysis. | A run produces a retrievable structured record of session and step outcomes, user actions, assistance and timing. Review timestamp semantics, retention and export behavior with the Product Owner. | Local JSON export implemented in supplied source; issue #37 in review; retrieval and research-data acceptance pending. |
| FR-12 | Support reusable training architecture. | A second machine or procedure is configured with reusable component/procedure definitions and presentation assets without duplicating the core training logic. | Shared architecture implemented; desktop and projector examples reported accepted; asset-level verification pending. |
| FR-13 | Provide technical and user documentation. | A contributor can run the application using the README from a clean clone, and an outside user can install and operate a delivered build using documented instructions. | Living documentation in progress; clean-clone and external installation verification pending. |
| FR-14 | Provide Exploration, Guided and Assessment modes. | Exploration presents component descriptions without progressing a procedure; Guided supports hints and corrective feedback; Assessment restricts assistance and records performance using the same step validation rules. | Implemented in source; final assessment policy and scoring pending. |
| FR-15 | Support usable photo-based interaction and recovery. | On supported devices, learners can navigate between authored views, pan and zoom, select intended components, retry an incorrect action and restart a procedure. Camera gestures and UI clicks must not accidentally submit machine actions. | Desktop and touch input logic implemented in source; device and interaction tests pending. |
| FR-16 | Provide machine-registered mobile AR guidance. | At least one approved real-machine reference is recognized, guidance is displayed at the intended location, loss of tracking is handled gracefully, and the same procedure logic is reused without duplicating training rules. | Required final milestone; integrated implementation planned. Earlier XR demos are proof of concept only. |
| FR-17 | Provide a project showcase webpage. | Stakeholders can access a webpage that explains the project, shows a demonstration of the application and accurately communicates progress. | Partner-requested for December 11; Unity Web build produced and GitHub Pages selected. Showcase completeness, URL and authorized access are unverified; public publication of restricted materials is not authorized. |

### Current implementation

The December 4 source snapshot includes the following data-driven flow:

1. `UIEngine` selects a machine, training mode and, when applicable, a procedure.
2. `PhotoManager` loads a photo prefab from a machine-specific `PhotoCatalog`. `PhotoInputModule` handles mouse/touch input and resolves spatial anchors to `MachineComponent` references.
3. `InteractionModule` routes selections to the Training Engine and requests component information or a reusable control panel when needed.
4. `TrainingManager` checks the current step, expected action and required simulated states, rejects incorrect interactions, and applies state changes when an action succeeds.
5. `UIManager` displays instructions, feedback, progress, hints and a completion summary. Photo visuals respond to state changes.
6. Session records are saved as JSON in `Application.persistentDataPath/TrainingSessions`. The record contains session-level UTC start/end times and relative elapsed seconds on events; it does not contain a separate absolute timestamp on every event.

Machine, procedure and component definitions use Unity ScriptableObjects. Procedure steps are ordered, serializable entries within a `TrainingProcedure`, and action/state identifiers are case-sensitive. Information-only components are intended for familiarization, not for completing an actionable procedure step.

The desktop and projector scenarios are development fixtures accepted by the Product Owner; they do not establish the correctness or completion of Weinig-specific procedures. The supplied source snapshot does not include scenes, configured assets or tests, so their contents and execution must be checked in the full repository.

## 4. Non-functional requirements

| ID | Requirement | Verification approach / remaining decision |
| --- | --- | --- |
| NFR-01 | Architecture is modular, maintainable and suitable for future training and research. | Confirm a new procedure or input module reuses common validation, interaction and session logic. |
| NFR-02 | Machine-specific instructions and simulated safety behavior are accurate and reviewed. | Trace each implemented training step and warning to an authorized SOP reference; obtain equipment expert review before release. |
| NFR-03 | Instructions, feedback, layouts and navigation are understandable and accessible to learners. | Evaluate legibility, contrast, touch-target size, navigation, error recovery and comprehension on supported devices with representative users. |
| NFR-04 | Builds and automated tests are reproducible. | CI builds the current project and runs meaningful tests on every PR; both pass at the named commit. Demonstrate a production-code regression that causes an unchanged test to fail. Current status: dedicated PlayMode regression suite implemented; local Linux build and both GitHub Actions workflows reported passing. Prior failed CI runs demonstrate configuration-failure detection and recovery. Final PRs, required-check verification at submission SHA and deliberate regression evidence remain pending. |
| NFR-05 | Builds can be delivered through a documented distribution channel and run on supported outside-team devices. | Confirm the course walking-skeleton channel in `docs/design.md`; an outside-team user exercises the authorized hosted Web build or installs and runs the versioned Windows alternative, as agreed with the partner/mentor and course requirements. Retain URL, source SHA and run evidence. Final AR release must identify supported phones/tablets, operating systems and installation steps. |
| NFR-06 | Session data is suitable for analysis without unnecessary personal information. | Inspect exported records, verify save/retrieval behavior, and agree access, retention, anonymization and any applicable institutional review requirements before research data collection. |
| NFR-07 | AR tracking is sufficiently reliable for contextual guidance. | Test visibility, alignment and acquisition/loss/recovery of the approved reference on stated devices; agree a measurable tracking threshold and test protocol. |
| NFR-08 | The showcase does not disclose restricted project material. | Verify permission and attribution before publishing machine photographs, SOP-derived content or other restricted materials. |

## 5. Constraints (externally imposed, not team choices)

- The project must train the selected Weinig RF Edge-Bonded Press in RH 197 using authorized, accurate SOP-derived content. The brief identifies SOP revision 3 (header dated 03/04/2025); confirm that this remains the authoritative revision with the expert.
- A functional mobile AR experience contextualized to the physical equipment is a required final outcome. The target users use compatible smartphones/tablets; exact supported models and operating systems must be documented.
- The application is training-only: it must not energize, command, connect to or control the real press. Simulated completion does not authorize real machine operation or replace required supervision.
- Machine-related procedural details and potentially safety-critical content must be reviewed with the designated equipment expert before release. Consultation for outstanding SOP §8.1 questions is expected during winter term.
- Permission and appropriate attribution govern use and publication of partner-provided reference material. Public publication of the showcase webpage has not been authorized.
- Avoid collecting unnecessary personal information. Human-participant research, if undertaken, is subject to applicable institutional review requirements.
- The project uses Unity and C# under the previously stated partner development direction. The current partner brief recommends this technology baseline and leaves exact implementation details to the team.
- The Product Owner requested a showcase webpage by the end of next week; it is not part of the formally agreed fall content milestone.
- Course checkpoint requirements include maintained living documents, reviewed pull requests, meaningful CI, a deployed walking skeleton and a draft Definition of Shipped.

### Team implementation decisions (not external constraints)

- Unity 6.6 (6000.6.5f1) remains the selected editor version. The Unity project resides in `Photo Based Interaction/` directly under the repository; verify `Photo Based Interaction/ProjectSettings/ProjectVersion.txt` at the submission commit. Startup scene: `Assets/Scenes/Main Scene.unity` relative to the project. Normal use does not transition between Unity scenes.
- Use reusable Training, Interaction and UI Engines, ScriptableObject content definitions, prefab-authored photo anchors, a photo catalog and local JSON session logging.
- Use Unity's standard AR Foundation/ARCore/ARKit/XR Plug-in Management/XR Interaction Toolkit stack where appropriate rather than a custom tracking framework. Verify actual package versions and provider configuration.
- Use GitHub for source control, issue tracking and CI; GitHub Pages is the selected Web demo distribution channel, subject to authorization.
- Deliver the fall walking skeleton through an authorized Unity Web build on GitHub Pages; retain the Windows standalone build as a fallback. Confirm the applicable course criterion and authorized access. The November 1 Google Play internal testing and TestFlight external beta proposal is historical; neither mobile channel is a current commitment. See `docs/design.md`.

## 6. Success measures and milestone distinction

### Full-project success

The following acceptance measures follow the Product Owner's project brief and detailed startup usage scenario. Final quantitative thresholds and the evaluation protocol require agreement in the separate Definition of Shipped.

| Measure | Success condition | Evidence |
| --- | --- | --- |
| Startup coverage | All six reviewed SOP §8.1 steps can be completed in Guided mode and attempted in Assessment mode, with explicit success/failure conditions. | Reviewed SOP traceability matrix and end-to-end scenario tests. |
| Procedural validation | Known incorrect, out-of-sequence and incomplete-verification interactions are detected without incorrectly advancing the procedure; retry/reset paths work. | Positive and negative scenario-path tests. |
| Recorded results | A completed session produces a comprehensible summary and retrievable step-level event trace. | Example JSON record and export/retrieval test. |
| Reusability | A second procedure can be configured without duplicating core engine logic. | Second scenario configuration and code review. |
| AR guidance | Guidance is correctly associated with at least one approved physical reference and handles tracking loss gracefully. | Device-based AR demonstration and tracking evaluation. |
| Expert review | All safety-critical content included in the final demo has been reviewed by the appropriate domain expert. | Dated review and traceability evidence. |
| Device delivery and usability | The app runs on documented target phones/tablets; representative learners can attempt the selected training and provide actionable usability feedback. | Release/install records and user evaluation of completion, time, errors, assistance and feedback. |

### Fall Week 10 walking skeleton

The implemented photo-based training system exercises the end-to-end interaction, procedure validation, simulated states, feedback and results workflow. The desktop and projector scenarios are the partner-accepted substitutes for the planned Weinig-specific fall scenario.

Course deployment acceptance is separate: the build must be tied to the named checkpoint commit and meet the documented channel and applicable course criterion. The selected fall channel is GitHub Pages. Record the hosted URL, exact build commit and successful outside-team browser run; confirm authorization and that browser delivery satisfies the applicable checkpoint category. Windows is a fallback only if the selected channel cannot be used. The showcase request alone is not deployment approval.

### Proposed Definition of Shipped success metrics

No team-approved success metrics have been established. The following are draft targets for partner review; the existing acceptance criteria above remain technical verification conditions, not additional outcome metrics.

| Metric | Proposed target | Measurement and decision rule | Collection start |
| --- | --- | --- | --- |
| Guided procedure completion | At least 90% of first-attempt evaluation sessions (proposed minimum 10 sessions) complete the reviewed SOP §8.1 scenario without developer intervention. | Use session JSON plus observer notes to count completed sessions / all started evaluation sessions, including abandoned sessions; built-in Guided hints are allowed. Below target: investigate blocked steps, revise, and retest. | Winter pilot after expert-approved content and logging verification. |
| AR guidance availability | At least 90% of sampled observations show correctly registered guidance when the approved reference should be visible. | On agreed mobile devices, use a fixed test route and one-second observation intervals; count correct, visible overlays / expected-visible observations. Define alignment tolerance and device conditions with the partner before testing. Below target: address tracking/registration or revise the agreed design and retest. | Winter AR integration testing; manual observation or screen recordings initially. |

## 7. Non-goals and scope boundaries

- Sending commands to, sensing the state of, or controlling the physical press.
- Replacing the official SOP, supervised training, safety authorization or operator certification.
- Complete 3D reconstruction, a full virtual-reality machine simulator, continuous tracking of every machine component or registration to moving controls in the minimum required product.
- Engineering-grade simulation of mechanical, material or RF processes.
- A production learning-management or learner-account system. Session logging remains required.
- Supporting every XR device or mobile OS version; supported devices must be specified.

## 8. Open questions and responsibilities

| Open question | Responsible coordination | Evidence of resolution |
| --- | --- | --- |
| In SOP §8.1 step 1, does the learner need to operate the key labeled VPN Connection as well as the main power control, or only main power? | Owen Koster / equipment expert | Reviewed SOP mapping and updated component/action definition. |
| What is the official description and function of the green SIMATIC control/indicator used in multiple startup steps? | Owen Koster / equipment expert | Reviewed component description and verification conditions. |
| What is the official description of the step 6 RF verification light? | Owen Koster / equipment expert | Reviewed component description and verification conditions. |
| What initial emergency-stop state should the simulation represent? | Owen Koster / equipment expert | Approved initial state, action and state transition. |
| Which additional procedures and safety/familiarization content should be included beyond §8.1? | Product Owner; Owen Koster coordinates | Prioritized and reviewed backlog. |
| What constitutes an assessment pass, what assistance is allowed, and what timing and logging details are needed? | Product Owner and technical team | Approved acceptance and data requirements. |
| What current scene, configured machine assets, package versions, test coverage and CI results correspond to the checkpoint commit? | Technical owners via GitHub Issues | Verified source, scene, build and test evidence. |
| Does the selected GitHub Pages channel satisfy the course deployment criterion, is access authorized, and has an outside-team user run the hosted build? | Owen Koster | Authorized URL, deployment provenance, source SHA and external run evidence. |
| Which devices, OS versions, reference targets and tracking metrics support the final AR delivery? | Product Owner and AR technical owner | Supported device list and agreed tracking test protocol. |
| What authorization is required for public publication of the showcase, and what remaining showcase content is required beyond the Web demo? | Owen Koster / Product Owner | Recorded permission and webpage scope. |
| What are the session data access, retention and user evaluation requirements? | Owen Koster / Product Owner | Agreed data-handling and evaluation plan. |

## 9. Sources of truth and change management

- *Mobile Augmented Reality Training for the Weinig RF Edge-Bonded Press — Student Project Brief and Development Roadmap* (November 19, 2026).
- *Interactive Photo-Based Training for the Weinig RF Edge-Bonded Press — Detailed Usage Scenario*.
- *Standard Operating Procedure: RF Edge-bonded Press (RH 197)*, revision 3, header dated 03/04/2025, as identified by the partner brief; exact authority and current revision to be verified.
- Preliminary SOP §8.1 machine and procedure definition, expert clarification questions, and the separate SOP-to-training traceability matrix.
- Product Owner discussions accepting the desktop and projector fall demonstrations and requesting the showcase webpage; add dated decision references when available.
- Repository source, assets, tests, reviewed PRs and CI at the full commit SHA on the checkpoint cover. The supplied December 4 script snapshot is the basis for current implementation statements in this draft; match it to the final commit before submission.

Update requirements and the corresponding technical design when code, scope or decisions change. Keep the single ranked risk register in `docs/risks.md` and the Definition of Shipped in the team's designated documents. Do not describe a proposed or unverified feature as completed.
