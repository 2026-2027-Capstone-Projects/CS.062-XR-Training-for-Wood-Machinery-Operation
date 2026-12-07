# Definition of Shipped: XR Training for Wood Machinery Operation

**Team:** CS.062 — Owen Koster, Charley Pan, Jun Celvin Malit  
**Project partner:** Raffaele De Amicis  
**Version:** v0 (draft; not partner-approved)  
**Date:** December 5, 2026

## 1. What Shipped Means Here

**Proposed outcome level:** Someone outside the team runs it in their own environment (90% outcome-ladder level).

By the end of spring, an authorized instructor, lab member or trainee outside the development team can install the delivered mobile trainer on an agreed device in the partner's training environment and independently complete the reviewed Weinig RF Press startup training scenario. This is a training application, not authorization to operate real equipment.

Proposed commitments:

- Deliver the reusable photo-based and machine-registered AR training application, with Exploration, Guided and Assessment modes.
- Implement expert-validated SOP §8.1 startup content and further reviewed operating/safe-state content as prioritized with the partner.
- Provide simulated procedural validation, feedback, session results and retrievable JSON records.
- Deliver a versioned build, installation and usage instructions, maintained source and technical documentation for successors.
- Provide a showcase webpage with project demonstrations and progress; public deployment requires authorization. GitHub Pages is proposed, not an approved public release.
- Full 3D machine reconstruction is optional. The application does not control physical equipment or replace supervised training.

The fall Windows `v0.0.1` release is a separate walking-skeleton milestone, not the final mobile delivery.

## 2. Success Metrics

All targets and collection schedules below are proposals for review; no existing team-approved success metrics were supplied.

| Metric | Proposed target | Measurement and decision rule | Collection start |
| --- | --- | --- | --- |
| Guided procedure completion | At least 90% of first-attempt evaluation sessions (proposed minimum 10 sessions) complete the reviewed SOP §8.1 scenario without developer intervention. | Use session JSON plus observer notes to count completed sessions / all started evaluation sessions, including abandoned sessions; built-in Guided hints are allowed. Below target: investigate blocked steps, revise, and retest. | Winter pilot after expert-approved content and logging verification. |
| AR guidance availability | At least 90% of sampled observations show correctly registered guidance when the approved reference should be visible. | On agreed mobile devices, use a fixed test route and one-second observation intervals; count correct, visible overlays / expected-visible observations. Define alignment tolerance and device conditions with the partner before testing. Below target: address tracking/registration or revise the agreed design and retest. | Winter AR integration testing; manual observation or screen recordings initially. |

## 3. Prerequisites and Lead Times

The following dependencies are tracked in `docs/risks.md`. Exact dates and lead times are not yet confirmed; the start windows below are proposed scheduling actions, not confirmed external commitments.

| Prerequisite | Estimated lead time | Owner | Start by (proposed) | Status |
| --- | --- | --- | --- | --- |
| Equipment expert consultation, authoritative SOP and content validation | Confirm with expert | Owen Koster | Before winter term | Questions prepared; consultation expected in winter |
| Authorized machine photos, references and equipment access | Confirm with partner | Owen Koster | Before winter term | Access dates/permissions pending |
| Authorized showcase/content publication | Confirm with partner | Owen Koster | Before publication; clarify during page development | Public release not authorized |
| Mobile device availability, distribution channel, account/signing access and applicable reviews | Depends on selected platform/channel | Owen Koster | Plan before winter; secure before release work | Channel not decided |
| Evaluation data access, retention and applicable approvals | Confirm with partner/institution | Owen Koster | Before winter pilot | Pending |
| Representative users and instructor/evaluator participation | Confirm recruitment lead time | Owen Koster | Before winter term | Recruitment pending |

Fall-only prerequisites (not final spring delivery commitments): confirm the revised Windows/GitHub Releases target and arrange outside-team installation/run of the tagged build before Checkpoint 2. Owen Koster coordinates both; dates requested and completion evidence are not documented. See `docs/risks.md`.

## 4. User Access Plan

Coordinate through the existing partner meetings and Microsoft Teams channel to identify authorized woodworking instructors, lab members and student trainees for winter evaluation. Owen Koster will coordinate recruitment with the partner, confirm applicable permissions and schedule supervised evaluation sessions on agreed devices. The team will collect permitted session logs and observation notes, address feedback through the issue tracker, and retest before final delivery. Named users, sample size, scheduling and consent arrangements require partner confirmation.

## 5. Partner Agreement

The partner accepted the fall desktop computer and projector demonstrations and requested a showcase webpage for the end of the following week. This is not agreement to the final shipped outcome, metrics or prerequisites above. Present this draft for review; record the date, attendees, agreed scope and evidence link after confirmation. The winter partner-approved version is pending.

## 6. Multi-Team Split (if applicable)

No other project team or agreed division of work has been identified in the supplied context. Confirm whether this section applies; remove it if CS.062 is the only team.
