# Workspace Separation Implementation Plan

**Goal:** Complete approved recommendations 4–9 while preserving visual layout, calculations, storage schema and existing edits.
**Architecture:** CorrectionSession separates edit identity/source from record projections. Shared identity selection policies are used by independent screen selections. ScreenRefreshCoordinator centralizes subscriptions and ordered refresh. MaintenanceCoordinator serializes backup/restore/period work. Screen state belongs to view models; a workspace presenter routes view events while MainWindow owns window lifecycle/navigation.
**Execution:** Inline on existing codex/mainwindow-workflows branch, preserving completed 1–3 and all pre-existing user changes. No push/release without request. Tests use isolated temporary directories.

- [x] Add regression tests for archive source locking, program-scoped selections, refresh coalescing, maintenance locking, independent view models.
- [x] Separate correction state and record list projection.
- [x] Centralize contract/contractor/route selection policy.
- [x] Centralize ordered view refresh without changing call order.
- [x] Share maintenance guard and operation lock.
- [x] Move screen state into independent view models.
- [x] Extract screen presentation/event logic from MainWindow; preserve XAML handlers through thin forwarding.
- [x] Full regression suite, unchanged XAML/calculator/template hashes, review, graph update.

## Results and review

- CorrectionSession is the authoritative archive/live source lock and holds correction identity separately from RecordListProjection's read-only list grouping.
- ContractSelectionPolicy supplies shared program-qualified identity/uniqueness rules; payment/output/record screen selections remain independent.
- ScreenRefreshCoordinator owns ordered subscriptions, deduplicates pending/reentrant requests and clears its queue on failure. Existing refresh sequences route through it.
- MaintenanceCoordinator supplies one backup/restore/period lock and the common unsaved-work guard. Existing confirmations, recovery checks and period-commit enable/disable behavior are preserved.
- Independent payment/records/output view models own draft collections, selected/edit IDs, results, form snapshots, validation state and editor presentation. XAML remains unchanged; presenter adapters render the existing controls.
- MainWindow owns window lifecycle/native geometry and navigation; 81 thin XAML-event bridges delegate to WorkspacePresenter. Screen presentation remains organized by responsibility across WorkspacePresenter partial files and consumes the extracted models/services. This is incremental presentation separation, not a new UI framework or rewritten calculator.
- Reflection-based test harnesses attach an uninitialized presenter to an uninitialized view, preserving the original no-startup/no-user-data guarantees. Monetary/PDF fixtures and expected financial results are unchanged.
- CI UI-contract check updated to inspect the presenter and four-page publication service. The check ran successfully locally. No production persistence schema or runtime paths changed in this work.

### Verification

- Full solution: `dotnet test TEHYS.sln -c Release --no-restore -p:RunAnalyzers=false`: **303 core + 405 WPF = 708 passed**, 0 failed/skipped. Fifteen new regression cases cover correction locking, independent selections, identity ambiguity/program scope, refresh reentrancy/failure, operation overlap/unlock, unsaved work, record projection, editor button states and shell responsibilities.
- SHA-256 of all **60 XAML/Core/Documents source files** matches the start of this work, including pre-existing user edits. `git diff --check` passed.
- Native shell smoke: real MainWindow constructor, view resources and twelve panel transitions/layouts passed; screenshots rendered without showing a desktop window. Home/Progress screenshots inspected. Evidence: `.superpowers/ws-3ec8e2ad/evidence`.
- The initial native run stopped at its data-root safety check before creating a window. Production runtime intentionally ignores isolated-package markers. `scripts/Test-WorkspaceShell.ps1` therefore copies source into a fresh ignored staging directory, enables the existing isolated path resolver **only in the copied core source**, builds and runs there. It never calls App.OnStartup, so no real-profile migration runs. UI code/XAML are byte-identical to production sources. All smoke data remains beneath that staging directory.
- Native acceptance project compiles with 0 warnings/errors. Existing native harness reflection follows WorkspacePresenter; a friend assembly permits its typed draft access.
- Inline review checked source-lock preservation, program identity, raw-input precision, refresh order/reentrancy, maintenance lock release, event signature forwarding, window ownership, runtime isolation and retained user changes. No independent reviewer agent is available in this session.
- No commit, push, merge or release performed. Existing work stays on codex/mainwindow-workflows.
