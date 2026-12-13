# Independent Screen Modules Implementation Plan

**Goal:** Apply all approved review recommendations using responsibility boundaries, not line-count splitting. Preserve UI layout, calculation semantics/precision, PDF templates, serialized data and pre-existing edits.
**Architecture:** WorkspacePresenter becomes a composition/event facade. Independent screen controllers receive only their scoped view, shared data/session state and explicit cross-screen capabilities. Records/listing, correction/revision, payment, definitions, outputs, home, settings and maintenance have separate owners. Existing pure workflows remain authoritative; identity matching is shared. Concrete screen view models own typed state. Data-change notifications use typed identities rather than method-name strings. Legacy helpers are retained only if reachable.
**Validation:** Characterization tests remain unchanged in financial expectations; test harness routes to actual module owners. Add dependency/control-access constraints and behavioral tests for corrections, selections, notification routing, maintenance and per-screen state. Full solution/CI contract, native isolated shell test, optional sampled original-vs-refactored native render comparison, unchanged protected-source hashes. Graph/code metrics are evidence, not targets.

- [x] Inventory members/calls/control usage and preserve baseline.
- [x] Separate records and correction workflows/coordinators.
- [x] Separate payment UI orchestration from workflows.
- [x] Establish independent scoped screen controllers/view adapters and a thin composition root.
- [x] Strengthen typed form/selection/view-model state.
- [x] Use the single identity/selection policy from all workflows.
- [x] Typed data-change subscriptions and ordered refresh.
- [x] Independent maintenance command orchestration.
- [x] Audit legacy document helper reachability; remove only proven unused methods.
- [x] Architecture and behavioral verification, native UI equivalence, graph refresh and report.

No financial-rule/UI redesign, no new framework, no commits/push/releases during this task. Execute inline on codex/mainwindow-workflows. All baseline edits are preserved.

## Final verification

- Full regression: 303 core + 413 WPF = 716 passed, 0 failed, 0 skipped (`.superpowers/module-boundaries/full-reviewed.log`).
- Native isolated build: 0 errors/warnings. All 12 shell pages passed (`.superpowers/ws-e269664d/evidence/shell-smoke.json`).
- Native image comparison: 11 exact; trace differs only by runtime timestamp, identical after masking that row (`.superpowers/module-boundaries/render-comparison.json`).
- 60 protected XAML/Core/Documents files retain task-start SHA256 values; user’s pre-existing edits preserved.
- CI UI contract script and git diff --check passed.
- Architecture review: scoped view/state ports; no controller fields holding another concrete controller or window/presenter; correction previews use immutable inputs; navigation uses semantic destinations; maintenance obtains foreign form values through owner queries.
- Legacy removal reviewed via original AST reachability. No financial expectations, serialized models or official templates changed.
- Graphify code-only map refreshed without a model. Shared state, WPF adapters and explicit cross-screen callbacks remain deliberate incremental boundaries, not a claim of full MVVM or perfect independence.
- No commit/push/release in this task. See docs/module-boundaries-review-2026-12-13.md.
