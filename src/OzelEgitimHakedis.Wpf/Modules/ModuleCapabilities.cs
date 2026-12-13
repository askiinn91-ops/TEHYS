using Microsoft.Win32;
using OzelEgitimHakedis.Core.Models;
using OzelEgitimHakedis.Core.Services;
using OzelEgitimHakedis.Wpf.Modules;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows;
using static OzelEgitimHakedis.Wpf.ControlInputRules;
using static OzelEgitimHakedis.Wpf.CorrectionComparison;
using static OzelEgitimHakedis.Wpf.OutputDocumentOperations;
using static OzelEgitimHakedis.Wpf.RecordFormatting;
using static OzelEgitimHakedis.Wpf.WorkspaceIdentity;
using static OzelEgitimHakedis.Wpf.WorkspaceModels;
using static OzelEgitimHakedis.Wpf.WorkspaceMoney;
namespace OzelEgitimHakedis.Wpf.Modules;
internal sealed class ContractorsCapabilities
{
    internal delegate void ClearArchiveCorrectionStateCallback();
    internal required ClearArchiveCorrectionStateCallback ClearArchiveCorrectionState {get;init;}
    internal delegate bool ConfirmLiveHistoryCorrectionCallback(string sectionName, ProgressPaymentHistoryData? proposedPayment = null);
    internal required ConfirmLiveHistoryCorrectionCallback ConfirmLiveHistoryCorrection {get;init;}
    internal delegate ContractorDraft? FindContractorCallback(

        string taxOrIdentityNumber,

        TransportationProgramType? programType = null);
    internal required FindContractorCallback FindContractor {get;init;}
    internal delegate ContractorDraft? FindContractorByKeyCallback(string? key);
    internal required FindContractorByKeyCallback FindContractorByKey {get;init;}
    internal delegate bool IsArchiveCorrectionForCallback(ArchiveCorrectionSection section);
    internal required IsArchiveCorrectionForCallback IsArchiveCorrectionFor {get;init;}
    internal delegate void NavigateToArchivesCallback();
    internal required NavigateToArchivesCallback NavigateToArchives {get;init;}
    internal delegate void RefreshViewsAfterHistoryCorrectionCallback();
    internal required RefreshViewsAfterHistoryCorrectionCallback RefreshViewsAfterHistoryCorrection {get;init;}
    internal delegate void RefreshViewsAfterPersistenceRollbackCallback();
    internal required RefreshViewsAfterPersistenceRollbackCallback RefreshViewsAfterPersistenceRollback {get;init;}
    internal delegate void RekeyHybridDraftsCallback(RouteDraft oldRoute, RouteDraft updatedRoute);
    internal required RekeyHybridDraftsCallback RekeyHybridDrafts {get;init;}
    internal delegate void RestoreHybridDraftIdentitySnapshotCallback(

        IReadOnlyList<HybridPaymentDraftData> saved,

        IReadOnlyList<KeyValuePair<string,MultiRoutePaymentDraftRow>> cache,

        IReadOnlyList<RouteDraft> routes);
    internal required RestoreHybridDraftIdentitySnapshotCallback RestoreHybridDraftIdentitySnapshot {get;init;}
    internal delegate void RestoreLiveDataCollectionsCallback(

        IReadOnlyList<ContractDraftData> contracts,

        IReadOnlyList<ContractorDraft> contractors,

        IReadOnlyList<RouteDraft> routes,

        IReadOnlyList<ProgressPaymentHistoryData> history);
    internal required RestoreLiveDataCollectionsCallback RestoreLiveDataCollections {get;init;}
    internal delegate bool SaveArchiveCorrectionSnapshotCallback(ProgressPaymentArchive updatedArchive, string sectionName);
    internal required SaveArchiveCorrectionSnapshotCallback SaveArchiveCorrectionSnapshot {get;init;}
    internal delegate bool SavePersistedDataCallback(bool showErrorDialog = true);
    internal required SavePersistedDataCallback SavePersistedData {get;init;}
    internal delegate void SetLiveHistoryCorrectionContextCallback(Guid targetId, HistoryCorrectionSection section);
    internal required SetLiveHistoryCorrectionContextCallback SetLiveHistoryCorrectionContext {get;init;}
    internal delegate bool TryGetSelectedTransportationProgramTypeCallback(out TransportationProgramType programType);
    internal required TryGetSelectedTransportationProgramTypeCallback TryGetSelectedTransportationProgramType {get;init;}
    internal required Func<List<HybridPaymentDraftData>> SavedHybridPaymentDrafts {get;init;}
    internal required Action<string> Navigate {get;init;}
    internal required Action<string> ShellText {get;init;}
}
internal sealed class ContractsCapabilities
{
    internal delegate void ClearArchiveCorrectionStateCallback();
    internal required ClearArchiveCorrectionStateCallback ClearArchiveCorrectionState {get;init;}
    internal delegate void ClearProgressEntryFieldsCallback(bool clearTenderSelection = true);
    internal required ClearProgressEntryFieldsCallback ClearProgressEntryFields {get;init;}
    internal delegate bool ConfirmLiveHistoryCorrectionCallback(string sectionName, ProgressPaymentHistoryData? proposedPayment = null);
    internal required ConfirmLiveHistoryCorrectionCallback ConfirmLiveHistoryCorrection {get;init;}
    internal delegate ContractDraftData? FindContractCallback(

        string? tenderNumber,

        string? contractNumber,

        TransportationProgramType? programType = null);
    internal required FindContractCallback FindContract {get;init;}
    internal delegate bool IsArchiveCorrectionForCallback(ArchiveCorrectionSection section);
    internal required IsArchiveCorrectionForCallback IsArchiveCorrectionFor {get;init;}
    internal delegate bool IsHistoryForContractCallback(ProgressPaymentHistoryData item, ContractDraftData contract);
    internal required IsHistoryForContractCallback IsHistoryForContract {get;init;}
    internal delegate bool IsOperationPaymentCallback(ProgressPaymentHistoryData p, Guid id);
    internal required IsOperationPaymentCallback IsOperationPayment {get;init;}
    internal delegate bool IsRouteForContractCallback(RouteDraft route, ContractDraftData contract);
    internal required IsRouteForContractCallback IsRouteForContract {get;init;}
    internal delegate void NavigateToArchivesCallback();
    internal required NavigateToArchivesCallback NavigateToArchives {get;init;}
    internal delegate void RefreshHomeOperationsCallback();
    internal required RefreshHomeOperationsCallback RefreshHomeOperations {get;init;}
    internal delegate void RefreshViewsAfterHistoryCorrectionCallback();
    internal required RefreshViewsAfterHistoryCorrectionCallback RefreshViewsAfterHistoryCorrection {get;init;}
    internal delegate void RefreshViewsAfterPersistenceRollbackCallback();
    internal required RefreshViewsAfterPersistenceRollbackCallback RefreshViewsAfterPersistenceRollback {get;init;}
    internal delegate void RekeyHybridDraftsCallback(RouteDraft oldRoute, RouteDraft updatedRoute);
    internal required RekeyHybridDraftsCallback RekeyHybridDrafts {get;init;}
    internal delegate void RestoreHybridDraftIdentitySnapshotCallback(

        IReadOnlyList<HybridPaymentDraftData> saved,

        IReadOnlyList<KeyValuePair<string,MultiRoutePaymentDraftRow>> cache,

        IReadOnlyList<RouteDraft> routes);
    internal required RestoreHybridDraftIdentitySnapshotCallback RestoreHybridDraftIdentitySnapshot {get;init;}
    internal delegate void RestoreLiveDataCollectionsCallback(

        IReadOnlyList<ContractDraftData> contracts,

        IReadOnlyList<ContractorDraft> contractors,

        IReadOnlyList<RouteDraft> routes,

        IReadOnlyList<ProgressPaymentHistoryData> history);
    internal required RestoreLiveDataCollectionsCallback RestoreLiveDataCollections {get;init;}
    internal delegate bool SaveArchiveCorrectionSnapshotCallback(ProgressPaymentArchive updatedArchive, string sectionName);
    internal required SaveArchiveCorrectionSnapshotCallback SaveArchiveCorrectionSnapshot {get;init;}
    internal delegate bool SavePersistedDataCallback(bool showErrorDialog = true);
    internal required SavePersistedDataCallback SavePersistedData {get;init;}
    internal delegate void SetLiveHistoryCorrectionContextCallback(Guid targetId, HistoryCorrectionSection section);
    internal required SetLiveHistoryCorrectionContextCallback SetLiveHistoryCorrectionContext {get;init;}
    internal delegate void UpdateContractSelectorsCallback();
    internal required UpdateContractSelectorsCallback UpdateContractSelectors {get;init;}
    internal delegate void UpdateHomeTenderSummaryCallback(ContractDraftData? contract);
    internal required UpdateHomeTenderSummaryCallback UpdateHomeTenderSummary {get;init;}
    internal delegate void UpdateProgressContractorAndRoutesCallback(ContractDraftData? contract, bool preserveSelection = true);
    internal required UpdateProgressContractorAndRoutesCallback UpdateProgressContractorAndRoutes {get;init;}
    internal delegate void UpdateRouteContractorSelectorCallback(ContractDraftData? contract);
    internal required UpdateRouteContractorSelectorCallback UpdateRouteContractorSelector {get;init;}
    internal delegate void UpdateRouteListViewCallback();
    internal required UpdateRouteListViewCallback UpdateRouteListView {get;init;}
    internal delegate void UpdateRouteSummaryCallback();
    internal required UpdateRouteSummaryCallback UpdateRouteSummary {get;init;}
    internal required Func<List<HybridPaymentDraftData>> SavedHybridPaymentDrafts {get;init;}
    internal required Action<string> Navigate {get;init;}
    internal required Action<string> ShellText {get;init;}
}
internal sealed class CorrectionsCapabilities
{
    internal required Action ClearArchivedContractInputs {get;init;}
    internal required Action ClearArchivedContractorInputs {get;init;}
    internal required Action ClearArchivedRouteInputs {get;init;}
    internal required Action ClearArchivedPaymentInputs {get;init;}

    internal required Func<CorrectionInputSnapshot> ReadInputs {get;init;}
    internal required Func<ProgressPaymentInput?> ReadEditingPeriods {get;init;}
    internal delegate ProgressCorrectionTarget? AskHistoryEditTargetCallback(ProgressPaymentHistoryData item);
    internal required AskHistoryEditTargetCallback AskHistoryEditTarget {get;init;}
    internal delegate ProgressPaymentInput AttachEditingPeriodsCallback(ProgressPaymentInput input);
    internal required AttachEditingPeriodsCallback AttachEditingPeriods {get;init;}
    internal delegate void BeginContractHistoryEditCallback(ProgressPaymentHistoryData item);
    internal required BeginContractHistoryEditCallback BeginContractHistoryEdit {get;init;}
    internal delegate void BeginContractorHistoryEditCallback(ProgressPaymentHistoryData item);
    internal required BeginContractorHistoryEditCallback BeginContractorHistoryEdit {get;init;}
    internal delegate void BeginHistoryOrArchiveCorrectionCallback(ProgressPaymentHistoryData item);
    internal required BeginHistoryOrArchiveCorrectionCallback BeginHistoryOrArchiveCorrection {get;init;}
    internal delegate void BeginProgressHistoryEditCallback(ProgressPaymentHistoryData item);
    internal required BeginProgressHistoryEditCallback BeginProgressHistoryEdit {get;init;}
    internal delegate void BeginRouteHistoryEditCallback(ProgressPaymentHistoryData item);
    internal required BeginRouteHistoryEditCallback BeginRouteHistoryEdit {get;init;}
    internal delegate void ClearContractFormOnlyCallback();
    internal required ClearContractFormOnlyCallback ClearContractFormOnly {get;init;}
    internal delegate void ClearContractValidationVisualsCallback();
    internal required ClearContractValidationVisualsCallback ClearContractValidationVisuals {get;init;}
    internal delegate void ClearProgressEntryFieldsCallback(bool clearTenderSelection = true);
    internal required ClearProgressEntryFieldsCallback ClearProgressEntryFields {get;init;}
    internal delegate void ClearRouteValidationVisualsCallback();
    internal required ClearRouteValidationVisualsCallback ClearRouteValidationVisuals {get;init;}
    internal delegate ContractDraftData? FindContractCallback(

        string? tenderNumber,

        string? contractNumber,

        TransportationProgramType? programType = null);
    internal required FindContractCallback FindContract {get;init;}
    internal delegate ContractorDraft? FindContractorCallback(

        string taxOrIdentityNumber,

        TransportationProgramType? programType = null);
    internal required FindContractorCallback FindContractor {get;init;}
    internal delegate ProgressPaymentHistoryData? GetLastCalculatedProgressCallback();
    internal required GetLastCalculatedProgressCallback GetLastCalculatedProgress {get;init;}
    internal delegate bool IsOperationPaymentCallback(ProgressPaymentHistoryData p, Guid id);
    internal required IsOperationPaymentCallback IsOperationPayment {get;init;}
    internal delegate void NavigateToArchivesCallback();
    internal required NavigateToArchivesCallback NavigateToArchives {get;init;}
    internal delegate void ResetEditorUiToCreateModeCallback();
    internal required ResetEditorUiToCreateModeCallback ResetEditorUiToCreateMode {get;init;}
    internal delegate void RestoreLiveProgressEditorSelectorContextCallback();
    internal required RestoreLiveProgressEditorSelectorContextCallback RestoreLiveProgressEditorSelectorContext {get;init;}
    internal delegate bool SavePersistedDataCallback(bool showErrorDialog = true);
    internal required SavePersistedDataCallback SavePersistedData {get;init;}
    internal delegate void SetProgressEditorModeCallback(bool editing, bool archiveCorrection = false);
    internal required SetProgressEditorModeCallback SetProgressEditorMode {get;init;}
    internal delegate void UpdateArchiveViewCallback();
    internal required UpdateArchiveViewCallback UpdateArchiveView {get;init;}
    internal delegate void UpdateProgressCalculationDisplayCallback(ProgressPaymentCalculation result, decimal workDays);
    internal required UpdateProgressCalculationDisplayCallback UpdateProgressCalculationDisplay {get;init;}
    internal required Action<string> Navigate {get;init;}
    internal required Action<string> ShellText {get;init;}
}
internal sealed class DataCapabilities
{
    internal delegate void ClearContractFormOnlyCallback();
    internal required ClearContractFormOnlyCallback ClearContractFormOnly {get;init;}
    internal delegate ContractDraftData? GetSelectedContractCallback();
    internal required GetSelectedContractCallback GetSelectedContract {get;init;}
    internal delegate bool HasLegacyContractVatExemptionCallback(string taxOrIdentityNumber, TransportationProgramType programType);
    internal required HasLegacyContractVatExemptionCallback HasLegacyContractVatExemption {get;init;}
    internal required Func<List<HybridPaymentDraftData>> SavedHybridPaymentDrafts {get;init;}
    internal required Action<string> Navigate {get;init;}
    internal required Action<string> ShellText {get;init;}
}
internal sealed class HomeCapabilities
{
    internal delegate void BeginHistoryOrArchiveCorrectionCallback(ProgressPaymentHistoryData item);
    internal required BeginHistoryOrArchiveCorrectionCallback BeginHistoryOrArchiveCorrection {get;init;}
    internal delegate OehsOfficialDocumentContext? BuildOfficialDocumentContextForPaymentCallback(ProgressPaymentHistoryData latest);
    internal required BuildOfficialDocumentContextForPaymentCallback BuildOfficialDocumentContextForPayment {get;init;}
    internal delegate void CreateSaveAllRouteDocumentsButton_ClickCallback(object sender, RoutedEventArgs e);
    internal required CreateSaveAllRouteDocumentsButton_ClickCallback CreateSaveAllRouteDocumentsButton_Click {get;init;}
    internal delegate void EditContractButton_ClickCallback(object sender, RoutedEventArgs e);
    internal required EditContractButton_ClickCallback EditContractButton_Click {get;init;}
    internal delegate void EditContractorButton_ClickCallback(object sender, RoutedEventArgs e);
    internal required EditContractorButton_ClickCallback EditContractorButton_Click {get;init;}
    internal delegate void EditRouteButton_ClickCallback(object sender, RoutedEventArgs e);
    internal required EditRouteButton_ClickCallback EditRouteButton_Click {get;init;}
    internal delegate bool EnsurePaymentPreflightCallback(ProgressPaymentHistoryData payment);
    internal required EnsurePaymentPreflightCallback EnsurePaymentPreflight {get;init;}
    internal delegate bool HasCurrentOutputCallback(ProgressPaymentHistoryData payment);
    internal required HasCurrentOutputCallback HasCurrentOutput {get;init;}
    internal delegate bool HasOpenWorkForRestoreCallback();
    internal required HasOpenWorkForRestoreCallback HasOpenWorkForRestore {get;init;}
    internal delegate bool IsRouteForContractCallback(RouteDraft route, ContractDraftData contract);
    internal required IsRouteForContractCallback IsRouteForContract {get;init;}
    internal delegate List<ProgressPaymentArchive> ReadOperationArchivesCallback();
    internal required ReadOperationArchivesCallback ReadOperationArchives {get;init;}
    internal delegate void RefreshRecordFiltersCallback();
    internal required RefreshRecordFiltersCallback RefreshRecordFilters {get;init;}
    internal delegate void SelectProgressPeriodCallback(DateOnly? periodDate);
    internal required SelectProgressPeriodCallback SelectProgressPeriod {get;init;}
    internal delegate OehsApplicationData SnapshotDataCallback();
    internal required SnapshotDataCallback SnapshotData {get;init;}
    internal delegate bool TryGetSelectedTransportationProgramTypeCallback(out TransportationProgramType programType);
    internal required TryGetSelectedTransportationProgramTypeCallback TryGetSelectedTransportationProgramType {get;init;}
    internal required Action<string> Navigate {get;init;}
    internal required Action<string> ShellText {get;init;}
}
internal sealed class InitializationCapabilities
{
    internal delegate void ClearContractFormOnlyCallback();
    internal required ClearContractFormOnlyCallback ClearContractFormOnly {get;init;}
    internal delegate void ClearProgressEntryFieldsCallback(bool clearTenderSelection = true);
    internal required ClearProgressEntryFieldsCallback ClearProgressEntryFields {get;init;}
    internal delegate void ConfigureArchiveCorrectionChangeTrackingCallback();
    internal required ConfigureArchiveCorrectionChangeTrackingCallback ConfigureArchiveCorrectionChangeTracking {get;init;}
    internal delegate void ConfigureContractDisplayCallback();
    internal required ConfigureContractDisplayCallback ConfigureContractDisplay {get;init;}
    internal delegate void ConfigureContractValidationInputsCallback();
    internal required ConfigureContractValidationInputsCallback ConfigureContractValidationInputs {get;init;}
    internal delegate void ConfigureLiveCalculationTraceCallback();
    internal required ConfigureLiveCalculationTraceCallback ConfigureLiveCalculationTrace {get;init;}
    internal delegate void ConfigureZeroValueInputsCallback();
    internal required ConfigureZeroValueInputsCallback ConfigureZeroValueInputs {get;init;}
    internal delegate void InitializeOperationsCallback();
    internal required InitializeOperationsCallback InitializeOperations {get;init;}
    internal delegate void LoadPersistedDataCallback();
    internal required LoadPersistedDataCallback LoadPersistedData {get;init;}
    internal delegate void PopulateCalculationConstantsPanelCallback();
    internal required PopulateCalculationConstantsPanelCallback PopulateCalculationConstantsPanel {get;init;}
    internal delegate void RefreshPeriodManagementStatusCallback();
    internal required RefreshPeriodManagementStatusCallback RefreshPeriodManagementStatus {get;init;}
    internal delegate void ResetEditorUiToCreateModeCallback();
    internal required ResetEditorUiToCreateModeCallback ResetEditorUiToCreateMode {get;init;}
    internal delegate void SetMinimumWageSupportInputModeCallback(

        TransportationProgramType? programType,

        bool restoreSavedValue = false,

        decimal savedAmount = 0m);
    internal required SetMinimumWageSupportInputModeCallback SetMinimumWageSupportInputMode {get;init;}
    internal delegate void UpdateContractSelectorsCallback();
    internal required UpdateContractSelectorsCallback UpdateContractSelectors {get;init;}
    internal delegate void UpdateProgressRouteDefaultsCallback();
    internal required UpdateProgressRouteDefaultsCallback UpdateProgressRouteDefaults {get;init;}
    internal required Action<string> Navigate {get;init;}
    internal required Action<string> ShellText {get;init;}
}
internal sealed class InputsCapabilities
{
    internal required Action InputChanged {get;init;}
    internal required Action<string> Navigate {get;init;}
    internal required Action<string> ShellText {get;init;}
}
internal sealed class MaintenanceCapabilities
{
    internal required Func<IEnumerable<string?>> ReadPaymentAmounts {get;init;}
    internal required Func<IEnumerable<string?>> ReadDefinitionFields {get;init;}
    internal required Func<IWorkspaceWindowHandle> CreateFreshWindow {get;init;}
    internal delegate void LoadPersistedDataCallback();
    internal required LoadPersistedDataCallback LoadPersistedData {get;init;}
    internal delegate void LoadSignatoriesIntoFieldsCallback();
    internal required LoadSignatoriesIntoFieldsCallback LoadSignatoriesIntoFields {get;init;}
    internal delegate void PopulateCalculationConstantsPanelCallback();
    internal required PopulateCalculationConstantsPanelCallback PopulateCalculationConstantsPanel {get;init;}
    internal delegate void SetHeaderSaveStatusCallback(string status, bool isError);
    internal required SetHeaderSaveStatusCallback SetHeaderSaveStatus {get;init;}
    internal delegate void UpdateContractSelectorsCallback();
    internal required UpdateContractSelectorsCallback UpdateContractSelectors {get;init;}
    internal delegate void UpdateRouteSummaryCallback();
    internal required UpdateRouteSummaryCallback UpdateRouteSummary {get;init;}
    internal required Action<string> Navigate {get;init;}
    internal required Action<string> ShellText {get;init;}
    internal required Action<WindowLayoutPreference> ApplyWindowPreference {get;init;}
}
internal sealed class ModesCapabilities
{
    internal delegate void ResetContractPresentationCallback();
    internal required ResetContractPresentationCallback ResetContractPresentation {get;init;}
    internal delegate void ResetPaymentPresentationCallback();
    internal required ResetPaymentPresentationCallback ResetPaymentPresentation {get;init;}
    internal delegate void ResetRoutePresentationCallback();
    internal required ResetRoutePresentationCallback ResetRoutePresentation {get;init;}
    internal delegate void SetContractorEditorModeCallback(bool editing);
    internal required SetContractorEditorModeCallback SetContractorEditorMode {get;init;}
    internal required Action<string> Navigate {get;init;}
    internal required Action<string> ShellText {get;init;}
}
internal sealed class NavigationCapabilities
{
    internal delegate void LoadSignatoriesIntoFieldsCallback();
    internal required LoadSignatoriesIntoFieldsCallback LoadSignatoriesIntoFields {get;init;}
    internal delegate void RefreshCalculationTraceLiveCallback();
    internal required RefreshCalculationTraceLiveCallback RefreshCalculationTraceLive {get;init;}
    internal delegate void SelectRecordsSectionCallback(string page);
    internal required SelectRecordsSectionCallback SelectRecordsSection {get;init;}
    internal required Action<string> Navigate {get;init;}
    internal required Action<string> ShellText {get;init;}
}
internal sealed class OutputsCapabilities
{
    internal delegate TransportationProgramType GetSelectedTransportationProgramTypeCallback();
    internal required GetSelectedTransportationProgramTypeCallback GetSelectedTransportationProgramType {get;init;}
    internal delegate bool IsRouteForContractCallback(RouteDraft route, ContractDraftData contract);
    internal required IsRouteForContractCallback IsRouteForContract {get;init;}
    internal delegate IReadOnlyList<PaymentIssue> PaymentIssuesCallback(ProgressPaymentHistoryData payment);
    internal required PaymentIssuesCallback PaymentIssues {get;init;}
    internal delegate void RefreshHomeOperationsCallback();
    internal required RefreshHomeOperationsCallback RefreshHomeOperations {get;init;}
    internal required Action<string> Navigate {get;init;}
    internal required Action<string> ShellText {get;init;}
}
internal sealed class PaymentCapabilities
{
    internal required Action<Action> ObserveDefinitionTraceChanges {get;init;}
    internal required Action ClearContractAmountValidation {get;init;}
    internal delegate IReadOnlyList<ProgressPaymentHistoryData> BuildRoutePropagationCallback(RouteDraft oldRoute, RouteDraft updatedRoute);
    internal required BuildRoutePropagationCallback BuildRoutePropagation {get;init;}
    internal delegate ProgressPaymentHistoryData? ChooseHistoryMemberCallback(object? tag);
    internal required ChooseHistoryMemberCallback ChooseHistoryMember {get;init;}
    internal delegate void ClearArchiveCorrectionStateCallback();
    internal required ClearArchiveCorrectionStateCallback ClearArchiveCorrectionState {get;init;}
    internal delegate void ClearLiveHistoryCorrectionContextCallback();
    internal required ClearLiveHistoryCorrectionContextCallback ClearLiveHistoryCorrectionContext {get;init;}
    internal delegate bool ConfirmLiveHistoryCorrectionCallback(string sectionName, ProgressPaymentHistoryData? proposedPayment = null);
    internal required ConfirmLiveHistoryCorrectionCallback ConfirmLiveHistoryCorrection {get;init;}
    internal delegate ContractDraftData? FindContractCallback(

        string? tenderNumber,

        string? contractNumber,

        TransportationProgramType? programType = null);
    internal required FindContractCallback FindContract {get;init;}
    internal delegate ContractorDraft? FindContractorCallback(

        string taxOrIdentityNumber,

        TransportationProgramType? programType = null);
    internal required FindContractorCallback FindContractor {get;init;}
    internal delegate ProgressPaymentHistoryData? GetSelectedProgressLatestPaymentCallback();
    internal required GetSelectedProgressLatestPaymentCallback GetSelectedProgressLatestPayment {get;init;}
    internal delegate TransportationProgramType GetSelectedTransportationProgramTypeCallback();
    internal required GetSelectedTransportationProgramTypeCallback GetSelectedTransportationProgramType {get;init;}
    internal delegate bool IsArchiveCorrectionForCallback(ArchiveCorrectionSection section);
    internal required IsArchiveCorrectionForCallback IsArchiveCorrectionFor {get;init;}
    internal delegate bool IsOperationPaymentCallback(ProgressPaymentHistoryData p, Guid id);
    internal required IsOperationPaymentCallback IsOperationPayment {get;init;}
    internal delegate bool IsRouteForContractCallback(RouteDraft route, ContractDraftData contract);
    internal required IsRouteForContractCallback IsRouteForContract {get;init;}
    internal delegate bool IsVatExemptForCurrentFirmCallback(ContractDraftData? contract);
    internal required IsVatExemptForCurrentFirmCallback IsVatExemptForCurrentFirm {get;init;}
    internal delegate void NavigateToArchivesCallback();
    internal required NavigateToArchivesCallback NavigateToArchives {get;init;}
    internal delegate void ReconcileSavedHybridSourcesCallback();
    internal required ReconcileSavedHybridSourcesCallback ReconcileSavedHybridSources {get;init;}
    internal delegate bool SaveArchiveCorrectionSnapshotCallback(ProgressPaymentArchive updatedArchive, string sectionName);
    internal required SaveArchiveCorrectionSnapshotCallback SaveArchiveCorrectionSnapshot {get;init;}
    internal delegate bool SavePersistedDataCallback(bool showErrorDialog = true);
    internal required SavePersistedDataCallback SavePersistedData {get;init;}
    internal delegate void SetLiveHistoryCorrectionContextCallback(Guid targetId, HistoryCorrectionSection section);
    internal required SetLiveHistoryCorrectionContextCallback SetLiveHistoryCorrectionContext {get;init;}
    internal delegate void UpdateArchiveViewCallback();
    internal required UpdateArchiveViewCallback UpdateArchiveView {get;init;}
    internal delegate void UpdateOfficialTemplateLabelsCallback(TransportationProgramType programType);
    internal required UpdateOfficialTemplateLabelsCallback UpdateOfficialTemplateLabels {get;init;}
    internal delegate void UpdateOutputRoutesForContractCallback(ContractDraftData? contract);
    internal required UpdateOutputRoutesForContractCallback UpdateOutputRoutesForContract {get;init;}
    internal required Action<string> Navigate {get;init;}
    internal required Action<string> ShellText {get;init;}
}
internal sealed class RecordsCapabilities
{
    internal delegate void BeginProgressHistoryEditCallback(ProgressPaymentHistoryData item);
    internal required BeginProgressHistoryEditCallback BeginProgressHistoryEdit {get;init;}
    internal delegate void ClearArchiveCorrectionStateCallback();
    internal required ClearArchiveCorrectionStateCallback ClearArchiveCorrectionState {get;init;}
    internal delegate void ClearLiveHistoryCorrectionContextCallback();
    internal required ClearLiveHistoryCorrectionContextCallback ClearLiveHistoryCorrectionContext {get;init;}
    internal delegate void ClearProgressEntryFieldsCallback(bool clearTenderSelection = true);
    internal required ClearProgressEntryFieldsCallback ClearProgressEntryFields {get;init;}
    internal delegate void EditProgressWithTargetCallback(ProgressPaymentHistoryData item);
    internal required EditProgressWithTargetCallback EditProgressWithTarget {get;init;}
    internal delegate ContractDraftData? FindContractCallback(

        string? tenderNumber,

        string? contractNumber,

        TransportationProgramType? programType = null);
    internal required FindContractCallback FindContract {get;init;}
    internal delegate ContractorDraft? FindContractorCallback(

        string taxOrIdentityNumber,

        TransportationProgramType? programType = null);
    internal required FindContractorCallback FindContractor {get;init;}
    internal delegate ProgressPaymentHistoryData? GetLastCalculatedProgressCallback();
    internal required GetLastCalculatedProgressCallback GetLastCalculatedProgress {get;init;}
    internal delegate ProgressPaymentHistoryData[] GetOutputBatchPaymentsCallback(ProgressPaymentHistoryData selected);
    internal required GetOutputBatchPaymentsCallback GetOutputBatchPayments {get;init;}
    internal delegate TransportationProgramType GetSelectedTransportationProgramTypeCallback();
    internal required GetSelectedTransportationProgramTypeCallback GetSelectedTransportationProgramType {get;init;}
    internal delegate bool HasLegacyContractVatExemptionCallback(string taxOrIdentityNumber, TransportationProgramType programType);
    internal required HasLegacyContractVatExemptionCallback HasLegacyContractVatExemption {get;init;}
    internal delegate bool IsArchiveCorrectionForCallback(ArchiveCorrectionSection section);
    internal required IsArchiveCorrectionForCallback IsArchiveCorrectionFor {get;init;}
    internal delegate void RefreshViewsAfterPersistenceRollbackCallback();
    internal required RefreshViewsAfterPersistenceRollbackCallback RefreshViewsAfterPersistenceRollback {get;init;}
    internal delegate void RestoreLiveDataCollectionsCallback(

        IReadOnlyList<ContractDraftData> contracts,

        IReadOnlyList<ContractorDraft> contractors,

        IReadOnlyList<RouteDraft> routes,

        IReadOnlyList<ProgressPaymentHistoryData> history);
    internal required RestoreLiveDataCollectionsCallback RestoreLiveDataCollections {get;init;}
    internal delegate bool SaveArchiveCorrectionSnapshotCallback(ProgressPaymentArchive updatedArchive, string sectionName);
    internal required SaveArchiveCorrectionSnapshotCallback SaveArchiveCorrectionSnapshot {get;init;}
    internal delegate bool SavePersistedDataCallback(bool showErrorDialog = true);
    internal required SavePersistedDataCallback SavePersistedData {get;init;}
    internal delegate void SetProgressEditorModeCallback(bool editing, bool archiveCorrection = false);
    internal required SetProgressEditorModeCallback SetProgressEditorMode {get;init;}
    internal required Func<TransportationProgramType?> HomeProgram {get;init;}
    internal required Action<string> Navigate {get;init;}
    internal required Action<string> ShellText {get;init;}
}
internal sealed class RoutesCapabilities
{
    internal delegate void ClearArchiveCorrectionStateCallback();
    internal required ClearArchiveCorrectionStateCallback ClearArchiveCorrectionState {get;init;}
    internal delegate bool ConfirmLiveHistoryCorrectionCallback(string sectionName, ProgressPaymentHistoryData? proposedPayment = null);
    internal required ConfirmLiveHistoryCorrectionCallback ConfirmLiveHistoryCorrection {get;init;}
    internal delegate ContractDraftData? FindContractCallback(

        string? tenderNumber,

        string? contractNumber,

        TransportationProgramType? programType = null);
    internal required FindContractCallback FindContract {get;init;}
    internal delegate ContractorDraft? FindContractorCallback(

        string taxOrIdentityNumber,

        TransportationProgramType? programType = null);
    internal required FindContractorCallback FindContractor {get;init;}
    internal delegate TransportationProgramType GetSelectedTransportationProgramTypeCallback();
    internal required GetSelectedTransportationProgramTypeCallback GetSelectedTransportationProgramType {get;init;}
    internal delegate bool IsArchiveCorrectionForCallback(ArchiveCorrectionSection section);
    internal required IsArchiveCorrectionForCallback IsArchiveCorrectionFor {get;init;}
    internal delegate bool IsOperationPaymentCallback(ProgressPaymentHistoryData p, Guid id);
    internal required IsOperationPaymentCallback IsOperationPayment {get;init;}
    internal delegate bool IsRouteForContractCallback(RouteDraft route, ContractDraftData contract);
    internal required IsRouteForContractCallback IsRouteForContract {get;init;}
    internal delegate void NavigateToArchivesCallback();
    internal required NavigateToArchivesCallback NavigateToArchives {get;init;}
    internal delegate void RefreshContractWorkNameDisplaysCallback();
    internal required RefreshContractWorkNameDisplaysCallback RefreshContractWorkNameDisplays {get;init;}
    internal delegate void RefreshViewsAfterHistoryCorrectionCallback();
    internal required RefreshViewsAfterHistoryCorrectionCallback RefreshViewsAfterHistoryCorrection {get;init;}
    internal delegate void RefreshViewsAfterPersistenceRollbackCallback();
    internal required RefreshViewsAfterPersistenceRollbackCallback RefreshViewsAfterPersistenceRollback {get;init;}
    internal delegate void RekeyHybridDraftsCallback(RouteDraft oldRoute, RouteDraft updatedRoute);
    internal required RekeyHybridDraftsCallback RekeyHybridDrafts {get;init;}
    internal delegate void RestoreHybridDraftIdentitySnapshotCallback(

        IReadOnlyList<HybridPaymentDraftData> saved,

        IReadOnlyList<KeyValuePair<string,MultiRoutePaymentDraftRow>> cache,

        IReadOnlyList<RouteDraft> routes);
    internal required RestoreHybridDraftIdentitySnapshotCallback RestoreHybridDraftIdentitySnapshot {get;init;}
    internal delegate bool SaveArchiveCorrectionSnapshotCallback(ProgressPaymentArchive updatedArchive, string sectionName);
    internal required SaveArchiveCorrectionSnapshotCallback SaveArchiveCorrectionSnapshot {get;init;}
    internal delegate bool SavePersistedDataCallback(bool showErrorDialog = true);
    internal required SavePersistedDataCallback SavePersistedData {get;init;}
    internal delegate void SetLiveHistoryCorrectionContextCallback(Guid targetId, HistoryCorrectionSection section);
    internal required SetLiveHistoryCorrectionContextCallback SetLiveHistoryCorrectionContext {get;init;}
    internal delegate void UpdateHomeSummaryViewCallback();
    internal required UpdateHomeSummaryViewCallback UpdateHomeSummaryView {get;init;}
    internal delegate void UpdateOutputRoutesForContractCallback(ContractDraftData? contract);
    internal required UpdateOutputRoutesForContractCallback UpdateOutputRoutesForContract {get;init;}
    internal delegate void UpdateProgressContractorAndRoutesCallback(ContractDraftData? contract, bool preserveSelection = true);
    internal required UpdateProgressContractorAndRoutesCallback UpdateProgressContractorAndRoutes {get;init;}
    internal required Func<List<HybridPaymentDraftData>> SavedHybridPaymentDrafts {get;init;}
    internal required Action<string> Navigate {get;init;}
    internal required Action<string> ShellText {get;init;}
}
internal sealed class SelectionsCapabilities
{
    internal delegate ContractDraftData? FindContractCallback(

        string? tenderNumber,

        string? contractNumber,

        TransportationProgramType? programType = null);
    internal required FindContractCallback FindContract {get;init;}
    internal delegate TransportationProgramType GetSelectedTransportationProgramTypeCallback();
    internal required GetSelectedTransportationProgramTypeCallback GetSelectedTransportationProgramType {get;init;}
    internal delegate void RefreshContractWorkNameDisplaysCallback();
    internal required RefreshContractWorkNameDisplaysCallback RefreshContractWorkNameDisplays {get;init;}
    internal delegate void RefreshContractorListCallback();
    internal required RefreshContractorListCallback RefreshContractorList {get;init;}
    internal delegate void RefreshTenderListCallback();
    internal required RefreshTenderListCallback RefreshTenderList {get;init;}
    internal delegate void UpdateContractorSummaryCallback();
    internal required UpdateContractorSummaryCallback UpdateContractorSummary {get;init;}
    internal delegate void UpdateHomeTenderSummaryCallback(ContractDraftData? contract);
    internal required UpdateHomeTenderSummaryCallback UpdateHomeTenderSummary {get;init;}
    internal delegate void UpdateOutputRoutesForContractCallback(ContractDraftData? contract);
    internal required UpdateOutputRoutesForContractCallback UpdateOutputRoutesForContract {get;init;}
    internal delegate void UpdateProgressContractorAndRoutesCallback(ContractDraftData? contract, bool preserveSelection = true);
    internal required UpdateProgressContractorAndRoutesCallback UpdateProgressContractorAndRoutes {get;init;}
    internal delegate void UpdateRouteContractorSelectorCallback(ContractDraftData? contract);
    internal required UpdateRouteContractorSelectorCallback UpdateRouteContractorSelector {get;init;}
    internal required Action<string> Navigate {get;init;}
    internal required Action<string> ShellText {get;init;}
}
internal sealed class SettingsCapabilities
{
    internal delegate void RefreshCalculationTraceLiveCallback();
    internal required RefreshCalculationTraceLiveCallback RefreshCalculationTraceLive {get;init;}
    internal delegate bool SavePersistedDataCallback(bool showErrorDialog = true);
    internal required SavePersistedDataCallback SavePersistedData {get;init;}
    internal required Action<string> Navigate {get;init;}
    internal required Action<string> ShellText {get;init;}
}

internal sealed class ArchiveActionsCapabilities
{
    internal delegate void BeginProgressHistoryEditCallback(ProgressPaymentHistoryData item);
    internal required BeginProgressHistoryEditCallback BeginProgressHistoryEdit {get;init;}
    internal delegate ArchiveRow? ChooseArchiveMemberCallback(ArchiveRow row);
    internal required ChooseArchiveMemberCallback ChooseArchiveMember {get;init;}
    internal delegate void ClearArchiveCorrectionStateCallback();
    internal required ClearArchiveCorrectionStateCallback ClearArchiveCorrectionState {get;init;}
    internal delegate void ClearProgressEntryFieldsCallback(bool clearTenderSelection = true);
    internal required ClearProgressEntryFieldsCallback ClearProgressEntryFields {get;init;}
    internal delegate ContractDraftData? FindContractCallback(

        string? tenderNumber,

        string? contractNumber,

        TransportationProgramType? programType = null);
    internal required FindContractCallback FindContract {get;init;}
    internal delegate ContractorDraft? FindContractorCallback(

        string taxOrIdentityNumber,

        TransportationProgramType? programType = null);
    internal required FindContractorCallback FindContractor {get;init;}
    internal delegate ProgressPaymentHistoryData? GetLastCalculatedProgressCallback();
    internal required GetLastCalculatedProgressCallback GetLastCalculatedProgress {get;init;}
    internal delegate bool HasLegacyContractVatExemptionCallback(string taxOrIdentityNumber, TransportationProgramType programType);
    internal required HasLegacyContractVatExemptionCallback HasLegacyContractVatExemption {get;init;}
    internal delegate bool IsArchiveCorrectionForCallback(ArchiveCorrectionSection section);
    internal required IsArchiveCorrectionForCallback IsArchiveCorrectionFor {get;init;}
    internal delegate void NavigateToArchivesCallback();
    internal required NavigateToArchivesCallback NavigateToArchives {get;init;}
    internal delegate void OpenRecordsFolderCallback(string? folder, bool archive);
    internal required OpenRecordsFolderCallback OpenRecordsFolder {get;init;}
    internal delegate void RefreshViewsAfterPersistenceRollbackCallback();
    internal required RefreshViewsAfterPersistenceRollbackCallback RefreshViewsAfterPersistenceRollback {get;init;}
    internal delegate void RestoreLiveDataCollectionsCallback(

        IReadOnlyList<ContractDraftData> contracts,

        IReadOnlyList<ContractorDraft> contractors,

        IReadOnlyList<RouteDraft> routes,

        IReadOnlyList<ProgressPaymentHistoryData> history);
    internal required RestoreLiveDataCollectionsCallback RestoreLiveDataCollections {get;init;}
    internal delegate bool SaveArchiveCorrectionSnapshotCallback(ProgressPaymentArchive updatedArchive, string sectionName);
    internal required SaveArchiveCorrectionSnapshotCallback SaveArchiveCorrectionSnapshot {get;init;}
    internal delegate bool SavePersistedDataCallback(bool showErrorDialog = true);
    internal required SavePersistedDataCallback SavePersistedData {get;init;}
    internal delegate void SetProgressEditorModeCallback(bool editing, bool archiveCorrection = false);
    internal required SetProgressEditorModeCallback SetProgressEditorMode {get;init;}
    internal delegate void UpdateArchiveViewCallback();
    internal required UpdateArchiveViewCallback UpdateArchiveView {get;init;}
}
