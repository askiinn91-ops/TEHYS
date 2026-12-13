# MainWindow Workflow Extraction Implementation Plan

**Goal:** Implement approved recommendations 1–3 without changing UI layout or financial rules.
**Architecture:** Shared application session owns live collections/settings and persistence. Payment creation/correction uses a control-independent workflow calling existing validators/calculator. Official document context preparation and staged PDF publishing leave MainWindow; UI retains confirmation and status rendering.
**Constraints:** Preserve existing uncommitted user edits, serialized schema, program identity, precision, batch grouping, archived data, and rollback/recovery behavior. No real-user data operations, publishing or merging.

- [x] Establish baseline tests and preserve existing edits.
- [x] Extract shared session/snapshot/persistence with failure protection tests.
- [x] Extract payment preparation and transactional history commit; test both programs, period changes, invalid batches, and rollback.
- [x] Extract document context and staged PDF publication; test totals, selected batches, overwrite rollback, and metadata warnings.
- [x] Run full suite, compare XAML/calculator hashes, review integration and update graph.

The design is the three numbered recommendations approved by the user. Execution is inline; no additional approval required.

## Implementation and validation

- Shared `ApplicationSession<TRoute,TContractor>` owns contracts/routes/contractors/payment history, constants, saved drafts, load safety and detached persistence snapshots. Existing presentation row types are retained to preserve bindings. MainWindow keeps UI hydration and status display.
- `PaymentCreationWorkflow` prepares both batch and individual corrections from explicit data, preserving identity/batch/timestamps, existing validators and calculator. History commit restores original records/order if persistence fails or throws.
- `OfficialDocumentContextBuilder` creates single/combined report contexts from snapshots. `OfficialPdfPublicationService` uses the existing four-page factory/writer, stages/validates output, restores originals or preserves recovery copies, and reports metadata failures without removing valid PDFs. Dialogs and status rendering remain in MainWindow.
- Existing uncommitted installer/workspace changes were preserved. Branch: codex/mainwindow-workflows. No commit/push/release performed for this request.
- Baseline: 303 core + 374 WPF = 677 tests passed. New workflow contracts first failed to compile before extraction classes existed (red-tests.log), then 7 initial behavior tests passed.
- Final: `dotnet test TEHYS.sln -c Release --no-restore --nologo -p:RunAnalyzers=false`: 303 core + 390 WPF = 693 passed, 0 failed/skipped. Sixteen added regression cases cover snapshot/load safety, both programs, rejected batches, period splits, commit rollback, metadata warnings, recovery copies, identity preservation, and real four-page PDF generation.
- Existing reflection harnesses now support session-backed properties. Two source-order checks follow the transactional commit boundary; monetary and PDF expectations were unchanged.
- SHA-256 comparison against task-start copies: all 60 XAML/Core/Documents source files unchanged, including pre-existing user edits. No financial formulas, JSON schema or PDF templates changed. `git diff --check` passed.
- Review: checked request/input mapping against original handlers, program scoping, retained precision, existing metadata, save-error rollback, overwrite confirmation, staged cleanup and metadata warnings. No independent review agent is available in this session; review performed inline.
