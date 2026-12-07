# Project Risk Register — Weinig RF Press Training System

**Status:** Living draft — Fall Week 10, December 5, 2026  
**Register owner:** Owen Koster (project management)  
**Next review:** Before Checkpoint 2 submission and at winter sprint planning.

This is the single project risk register. Rank 1 is highest priority; likelihood and impact are High (H), Medium (M), or Low (L). Team responsibilities are unchanged from Checkpoint 1; existing named risk owners are carried forward. New individual risk assignments and rankings are proposed for team review. Risks describe project conditions, not individual blame. Private interpersonal issues go through the team/TA process.

| Rank | ID | Category | Risk and consequence | Likelihood / impact | Owner | Mitigation and trigger |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | R-03 | Delivery | The working Windows build is available, but the revised GitHub Releases channel, release-to-commit association and outside-team run have not been evidenced. Checkpoint deployment may not satisfy the rubric. | H / H | Owen Koster | Confirm channel with partner/mentor, publish `v0.0.1` for authorized users, record exact build commit and external run. Trigger: no agreement or external run before submission. |
| 2 | R-01 | Product | The preliminary SOP §8.1 definition has unresolved questions; expert consultation is expected in winter. Machine-specific implementation and acceptance could be delayed. | M / H | Owen Koster | Schedule expert review, retain the four prepared questions and use generic fixtures until content is clarified. Trigger: review slips or unreviewed content is scheduled for release. |
| 3 | R-02 | Technical / safety | SOP, manual and operational notes may differ, or draft actions may misrepresent actual equipment. Training could teach inaccurate behavior. | M / H | Owen Koster | Confirm current authoritative revision and equipment expert; review traceability and every safety-critical step before release. Trigger: conflicting source or unapproved safety content. |
| 4 | R-10 | Build quality | Prior CI passed for the earlier prototype, but the active Unity project is now `Photo Based Interaction/`, new training tests (issue #26, backlog) are still needed, and current build/test runs and production-regression evidence have not been verified. Integration regressions may reach main. | M / H | Jun Celvin Malit | Update workflow paths to `Photo Based Interaction`; retain StandaloneLinux64; verify required checks and green runs at submission SHA; implement meaningful procedural PlayMode tests using the prior GameCI approach and capture an unchanged test failing after a deliberate production regression. Trigger: missing or failing required checks, or stale test target. |
| 5 | R-08 | Product / licensing | Public webpage publication is not authorized and asset-sharing permissions remain unclear. Hosting could expose restricted project material. | M / H | Owen Koster | Develop and test locally or within confirmed access controls; obtain authorization before public deployment and validate visibility/content. Trigger: any proposed public deployment or restricted material upload. |
| 6 | R-05 | Technical | The shared photo trainer is implemented, but integrated machine-registered AR remains future work. Tracking and mobile input could reduce usability or require adapter changes. | M / H | Charley Pan | Prototype approved image/marker tracking and reuse the logical component contract; test real devices, tracking loss and recovery. Trigger: inability to register guidance or interact with the intended component. |
| 7 | R-11 | Technical / research data | Local JSON logging exists in supplied source (issue #37 in review), but actual export/retrieval and partner data requirements are unverified. Logs may be unsuitable for evaluation or handled inappropriately. | M / H | Charley Pan | Test save and retrieval, confirm event fields, relative timing, access, retention and privacy rules before research collection. Trigger: missing export or incompatible data requirements. |
| 8 | R-12 | Delivery / team | The partner-requested showcase webpage is due December 11; format and hosting access remain open. Work may exceed available time or conflict with checkpoint tasks. | M / M | Owen Koster | Prioritize a minimal authorized showcase with existing demo materials; agree demo format and scope. Trigger: no working local page by target date or hosting requires unavailable authorization. |
| 9 | R-09 | Team / capacity | Expert availability, equipment access and representative user scheduling depend on external coordination. Winter validation could slip. | M / M | Owen Koster | Request dates early and track commitments on the project board. Trigger: review, device access or user evaluation is delayed. |
| 10 | R-06 | Delivery / team | Documentation and code may diverge as training assets and scenes change. | M / M | Owen Koster | Review living docs alongside affected changes and run clean-clone quickstart before submission. Trigger: a document describes absent or unverified functionality as completed. |
| 11 | R-07 | Technical | Unity scene/prefab/asset merges can break references or overwrite configuration. | M / M | Charley Pan | Coordinate scene changes, preserve `.meta` files, review conflicts and smoke-test merged scenes. Trigger: missing references or scene/build failure after merge. |
| 12 | R-04 | Technical | Optional 3D reconstruction could divert time from required photo and AR milestones. | L / M | Charley Pan | Defer full reconstruction unless prioritized; evaluate only assets necessary for agreed work. Trigger: optional reconstruction blocks required content or AR work. |

## External prerequisites and approvals

Dates not supplied are explicitly marked unknown rather than reconstructed. The PM coordinates requests; technical publishing and feature execution are assigned through GitHub Issues. Confirm individual owners and request history before submission.

| Prerequisite | Who asks / accountable owner | Date requested | Needed by | Status |
| --- | --- | --- | --- | --- |
| Partner/mentor agreement to Windows build via GitHub Releases as revised fall channel | Owen Koster | Not documented | Checkpoint 2 submission | Proposed `v0.0.1`; partner accepted demo content, not verified channel approval. |
| Outside-team Windows install/run of tagged build | Owen Koster | Not documented | Checkpoint 2 submission | Working build and demo available; external run not confirmed. |
| Equipment expert consultation and authoritative SOP §8.1 review | Owen Koster | Date not supplied | Winter term, before finalizing press-specific content | Four clarification questions and preliminary definition prepared; consultation expected winter; issues #13 and #31 in progress. |
| Authorized machine photographs/reference assets and equipment access | Owen Koster | Date not supplied | Winter implementation | Exact asset availability and access dates to confirm. |
| Permission and scope for public webpage/partner-content publication | Owen Koster | Date not supplied | Before public deployment | Public publication not authorized; webpage development requested for December 11. |
| Final mobile supported devices, release channel, signing/account access and any required approvals | Owen Koster | Deferred; not documented | Before mobile release | Google Play/TestFlight are historical provisional options, not immediate fall prerequisites. |
| Session data access/retention and research evaluation requirements | Owen Koster | Date not supplied | Before collecting evaluation data | Pending partner agreement. |
| Representative learner/instructor access for testing | Owen Koster | Date not supplied | Before formal user evaluation | Pending scheduling. |

## CI, staging and rollback

See `docs/design.md` for the authoritative deployment, staging and rollback plan and `CONTRIBUTING.md` for review gates. Previous CI evidence and the earlier raycast integration test do not establish current training-project CI coverage. Retain verified run URLs and exact commit associations with checkpoint evidence. The Windows release is proposed; retain versioned known-good artifacts when available. Safety-related content requires human validation in addition to automated checks.

## Update process

At sprint planning, review rankings, named owners, triggers and prerequisite dates. Link triggered risks to issues on the project board, update status through reviewed PRs, and retire resolved items without maintaining a duplicate register. Keep request history and evidence references current. The Checkpoint 1 risks retain their IDs; R-12 records the newly requested webpage schedule.
