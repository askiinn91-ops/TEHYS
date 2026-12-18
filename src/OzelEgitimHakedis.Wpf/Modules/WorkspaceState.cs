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
internal interface IContractorsState
{
    bool IsArchiveEditing { get; }
    ArchiveCorrectionSection _archiveCorrectionSection { get; set; }
    ObservableCollection<ContractorDraft> _contractors { get; }
    ObservableCollection<ContractDraftData> _contracts { get; }
    ProgressPaymentArchive? _editingArchiveSnapshot { get; set; }
    string? _editingContractorKey { get; set; }
    HistoryCorrectionSection _historyCorrectionSection { get; set; }
    RouteDraftCache<MultiRoutePaymentDraftRow> _multiRouteDraftCache { get; }
    ObservableCollection<ProgressPaymentHistoryData> _progressHistory { get; }
    ObservableCollection<RouteDraft> _routes { get; }
    bool _suppressArchiveDirtyTracking { get; set; }
    bool _suppressSelectionEvents { get; set; }
}
internal interface IContractsState
{
    bool IsArchiveEditing { get; }
    ArchiveCorrectionSection _archiveCorrectionSection { get; set; }
    ProgressPaymentCalculationConstants _calculationConstants { get; set; }
    ObservableCollection<ContractorDraft> _contractors { get; }
    ObservableCollection<ContractDraftData> _contracts { get; }
    ProgressPaymentArchive? _editingArchiveSnapshot { get; set; }
    string? _editingContractNumber { get; set; }
    TransportationProgramType? _editingContractProgramType { get; set; }
    string? _editingContractTender { get; set; }
    HistoryCorrectionSection _historyCorrectionSection { get; set; }
    Guid? _historyCorrectionTargetId { get; set; }
    Guid? _lastCalculatedHistoryId { get; set; }
    RouteDraftCache<MultiRoutePaymentDraftRow> _multiRouteDraftCache { get; }
    ObservableCollection<ProgressPaymentHistoryData> _progressHistory { get; }
    ObservableCollection<RouteDraft> _routes { get; }
    bool _suppressArchiveDirtyTracking { get; set; }
    bool _suppressSelectionEvents { get; set; }
}
internal interface ICorrectionsState
{
    bool IsArchiveCorrection { get; }
    ArchiveCorrectionSection _archiveCorrectionSection { get; set; }
    ProgressPaymentCalculationConstants _calculationConstants { get; set; }
    ObservableCollection<ContractorDraft> _contractors { get; }
    ObservableCollection<ContractDraftData> _contracts { get; }
    ProgressPaymentArchive? _editingArchiveSnapshot { get; set; }
    string? _editingArchiveSourcePath { get; set; }
    string? _editingContractTender { get; set; }
    string? _editingContractorKey { get; set; }
    Guid? _editingHistoryId { get; set; }
    RouteDraft? _editingRoute { get; set; }
    HistoryCorrectionSection _historyCorrectionSection { get; set; }
    Guid? _historyCorrectionTargetId { get; set; }
    ObservableCollection<ProgressPaymentHistoryData> _progressHistory { get; }
    ObservableCollection<RouteDraft> _routes { get; }
    bool _suppressArchiveDirtyTracking { get; set; }
}
internal interface IDataState
{
    ApplicationSession<RouteDraft, ContractorDraft> Session { get; }
    ProgressPaymentCalculationConstants _calculationConstants { get; set; }
    List<ProgressPaymentCalculationConstantsChange> _calculationConstantsHistory { get; set; }
    ObservableCollection<ContractorDraft> _contractors { get; }
    ObservableCollection<ContractDraftData> _contracts { get; }
    bool _dataLoadFailed { get; set; }
    ObservableCollection<ProgressPaymentHistoryData> _progressHistory { get; }
    ObservableCollection<RouteDraft> _routes { get; }
    List<HybridPaymentDraftData> _savedHybridPaymentDrafts { get; set; }
}
internal interface IHomeState
{
    bool IsArchiveCorrection { get; }
    ProgressPaymentCalculationConstants _calculationConstants { get; set; }
    ObservableCollection<ContractorDraft> _contractors { get; }
    ObservableCollection<ContractDraftData> _contracts { get; }
    string? _editingContractTender { get; set; }
    string? _editingContractorKey { get; set; }
    Guid? _editingHistoryId { get; set; }
    RouteDraft? _editingRoute { get; set; }
    TransportationProgramType? _historyOperationProgram { get; set; }
    ProgressPaymentHistoryData? _homeOutputPayment { get; set; }
    bool _operationsReady { get; set; }
    ObservableCollection<ProgressPaymentHistoryData> _progressHistory { get; }
    ObservableCollection<RouteDraft> _routes { get; }
}
internal interface IInitializationState
{
    ObservableCollection<ArchiveRow> _archiveRows { get; }
    ObservableCollection<ContractorDraft> _contractors { get; }
    ObservableCollection<ContractDraftData> _contracts { get; }
    ObservableCollection<HistoryRow> _historyRows { get; }
    ObservableCollection<MultiRoutePaymentDraftRow> _multiRoutePaymentRows { get; }
    ObservableCollection<ReportRow> _reportRows { get; }
    ObservableCollection<RouteDraft> _routes { get; }
    ObservableCollection<SummaryRow> _summaryRows { get; }
}
internal interface IInputsState
{

}
internal interface IMaintenanceState
{
    bool IsArchiveEditing { get; }
    MaintenanceCoordinator Maintenance { get; }
    ObservableCollection<ContractorDraft> _contractors { get; }
    ObservableCollection<ContractDraftData> _contracts { get; }
    bool _dataLoadFailed { get; set; }
    string? _editingContractTender { get; set; }
    string? _editingContractorKey { get; set; }
    Guid? _editingHistoryId { get; set; }
    RouteDraft? _editingRoute { get; set; }
    Guid? _historyCorrectionTargetId { get; set; }
    ObservableCollection<MultiRoutePaymentDraftRow> _multiRoutePaymentRows { get; }
    ObservableCollection<ProgressPaymentHistoryData> _progressHistory { get; }
    ObservableCollection<RouteDraft> _routes { get; }
}
internal interface IModesState
{

}
internal interface INavigationState
{
    bool IsArchiveCorrection { get; }
    ArchiveCorrectionSection _archiveCorrectionSection { get; set; }
    bool _operationsReady { get; set; }
}
internal interface IOutputsState
{
    OutputWorkspaceViewModel<ReportRow, SummaryRow> OutputWorkspace { get; }
    ApplicationSession<RouteDraft, ContractorDraft> Session { get; }
    OehsProgramScopedApplicationDataStore _dataStore { get; set; }
    ProgressPaymentHistoryData? _homeOutputPayment { get; set; }
    ObservableCollection<ProgressPaymentHistoryData> _progressHistory { get; }
    ObservableCollection<ReportRow> _reportRows { get; }
    ObservableCollection<RouteDraft> _routes { get; }
    ObservableCollection<SummaryRow> _summaryRows { get; }
    bool _suppressSelectionEvents { get; set; }
}
internal interface IPaymentState
{
    bool IsArchiveEditing { get; }
    PaymentWorkspaceViewModel<MultiRoutePaymentDraftRow> PaymentWorkspace { get; }
    ApplicationSession<RouteDraft, ContractorDraft> Session { get; }
    ArchiveCorrectionSection _archiveCorrectionSection { get; set; }
    ProgressPaymentCalculationConstants _calculationConstants { get; set; }
    ObservableCollection<ContractorDraft> _contractors { get; }
    ObservableCollection<ContractDraftData> _contracts { get; }
    ProgressPaymentArchive? _editingArchiveSnapshot { get; set; }
    Guid? _editingHistoryId { get; set; }
    RouteDraft? _editingRoute { get; set; }
    HistoryCorrectionSection _historyCorrectionSection { get; set; }
    Guid? _historyCorrectionTargetId { get; set; }
    TransportationProgramType? _historyOperationProgram { get; set; }
    Guid? _lastCalculatedHistoryId { get; set; }
    string? _lastProgressDefaultsRouteKey { get; set; }
    string? _lastSelectedPaymentMonthKey { get; set; }
    RouteDraftCache<MultiRoutePaymentDraftRow> _multiRouteDraftCache { get; }
    ObservableCollection<MultiRoutePaymentDraftRow> _multiRoutePaymentRows { get; }
    Guid? _periodEditingId { get; set; }
    ProgressPaymentInput? _periodEditingInput { get; set; }
    ObservableCollection<ProgressPaymentHistoryData> _progressHistory { get; }
    ObservableCollection<RouteDraft> _routes { get; }
    List<HybridPaymentDraftData> _savedHybridPaymentDrafts { get; set; }
    bool _suppressArchiveDirtyTracking { get; set; }
    bool _suppressMinimumWageSupportToggle { get; set; }
    bool _suppressSelectionEvents { get; set; }
}
internal interface IRecordsState
{
    RouteDraftCache<MultiRoutePaymentDraftRow> _multiRouteDraftCache { get; }
    ApplicationSession<RouteDraft, ContractorDraft> Session { get; }
    ArchiveCorrectionSection _archiveCorrectionSection { get; set; }
    ObservableCollection<ArchiveRow> _archiveRows { get; }
    ProgressPaymentArchiveStore _archiveStore { get; }
    ObservableCollection<ContractorDraft> _contractors { get; }
    ObservableCollection<ContractDraftData> _contracts { get; }
    ProgressPaymentArchive? _editingArchiveSnapshot { get; set; }
    string? _editingArchiveSourcePath { get; set; }
    Guid? _editingHistoryId { get; set; }
    TransportationProgramType? _historyOperationProgram { get; set; }
    ObservableCollection<HistoryRow> _historyRows { get; }
    Guid? _lastCalculatedHistoryId { get; set; }
    bool _operationsReady { get; set; }
    Guid? _periodEditingId { get; set; }
    ProgressPaymentInput? _periodEditingInput { get; set; }
    ObservableCollection<ProgressPaymentHistoryData> _progressHistory { get; }
    ObservableCollection<RouteDraft> _routes { get; }
}
internal interface IRoutesState
{
    bool IsArchiveEditing { get; }
    ArchiveCorrectionSection _archiveCorrectionSection { get; set; }
    ProgressPaymentCalculationConstants _calculationConstants { get; set; }
    ObservableCollection<ContractorDraft> _contractors { get; }
    ProgressPaymentArchive? _editingArchiveSnapshot { get; set; }
    RouteDraft? _editingRoute { get; set; }
    HistoryCorrectionSection _historyCorrectionSection { get; set; }
    Guid? _historyCorrectionTargetId { get; set; }
    RouteDraftCache<MultiRoutePaymentDraftRow> _multiRouteDraftCache { get; }
    ObservableCollection<ProgressPaymentHistoryData> _progressHistory { get; }
    ObservableCollection<RouteDraft> _routes { get; }
    bool _suppressArchiveDirtyTracking { get; set; }
    bool _suppressSelectionEvents { get; set; }
}
internal interface ISelectionsState
{
    ObservableCollection<ContractDraftData> _contracts { get; }
    bool _suppressSelectionEvents { get; set; }
}
internal interface ISettingsState
{
    ProgressPaymentCalculationConstants _calculationConstants { get; set; }
    List<ProgressPaymentCalculationConstantsChange> _calculationConstantsHistory { get; set; }
}
internal interface IArchiveActionsState
{
    ProgressPaymentArchiveStore _archiveStore {get;}
    ObservableCollection<ContractorDraft> _contractors {get;}
    ObservableCollection<ContractDraftData> _contracts {get;}
    ProgressPaymentArchive? _editingArchiveSnapshot {get;set;}
    string? _editingArchiveSourcePath {get;set;}
    Guid? _lastCalculatedHistoryId {get;set;}
    ObservableCollection<ProgressPaymentHistoryData> _progressHistory {get;}
    ObservableCollection<RouteDraft> _routes {get;}
}
internal sealed class WorkspaceState : IContractorsState, IContractsState, ICorrectionsState, IDataState, IHomeState, IInitializationState, IInputsState, IMaintenanceState, IModesState, INavigationState, IOutputsState, IPaymentState, IRecordsState, IRoutesState, ISelectionsState, ISettingsState, IArchiveActionsState
{
    internal ApplicationSession<RouteDraft, ContractorDraft>? _session;

    internal ApplicationSession<RouteDraft, ContractorDraft> Session => _session ??= new();


    internal PaymentWorkspaceViewModel<MultiRoutePaymentDraftRow>? _paymentWorkspace;

    internal PaymentWorkspaceViewModel<MultiRoutePaymentDraftRow> PaymentWorkspace => _paymentWorkspace ??= new();

    internal RecordsWorkspaceViewModel<HistoryRow, ArchiveRow, ArchiveCorrectionSection, HistoryCorrectionSection>? _recordsWorkspace;

    internal RecordsWorkspaceViewModel<HistoryRow, ArchiveRow, ArchiveCorrectionSection, HistoryCorrectionSection> RecordsWorkspace => _recordsWorkspace ??= new();

    internal OutputWorkspaceViewModel<ReportRow, SummaryRow>? _outputWorkspace;

    internal OutputWorkspaceViewModel<ReportRow, SummaryRow> OutputWorkspace => _outputWorkspace ??= new();

    internal MaintenanceCoordinator? _maintenance;

    internal MaintenanceCoordinator Maintenance => _maintenance ??= new();


    // Pencere, ekran çalışma alanını doğrudan kullanır; eski Viewbox tasarım oranı
    // yatay alanı daraltıp metinleri sıkıştırıyordu.

    internal ObservableCollection<ContractDraftData> _contracts => Session.Contracts;

    internal ObservableCollection<RouteDraft> _routes => Session.Routes;

    internal ObservableCollection<ContractorDraft> _contractors => Session.Contractors;

    internal ObservableCollection<ProgressPaymentHistoryData> _progressHistory => Session.Payments;

    internal ObservableCollection<MultiRoutePaymentDraftRow> _multiRoutePaymentRows => PaymentWorkspace.Rows;

    // Holds unsaved route drafts even while a route is temporarily deselected.
    // The visible collection remains limited to the current selection.
    internal RouteDraftCache<MultiRoutePaymentDraftRow> _multiRouteDraftCache => PaymentWorkspace.Drafts;

    internal string? _lastProgressDefaultsRouteKey;

    internal ObservableCollection<HistoryRow> _historyRows => RecordsWorkspace.History;

    internal ObservableCollection<SummaryRow> _summaryRows => OutputWorkspace.Summary;

    internal ObservableCollection<ReportRow> _reportRows => OutputWorkspace.Rows;

    internal Guid? _editingHistoryId { get => PaymentWorkspace.EditingId; set => PaymentWorkspace.EditingId=value; }

    internal string? _editingContractTender;

    internal string? _editingContractNumber;

    internal TransportationProgramType? _editingContractProgramType;

    internal string? _editingContractorKey;

    internal RouteDraft? _editingRoute;

    internal bool _suppressSelectionEvents;

    internal bool _suppressMinimumWageSupportToggle;

    internal bool _suppressArchiveDirtyTracking;

    internal Guid? _historyCorrectionTargetId { get => RecordsWorkspace.Corrections.HistoryTargetId; set => RecordsWorkspace.Corrections.HistoryTargetId=value; }

    internal HistoryCorrectionSection _historyCorrectionSection { get => RecordsWorkspace.Corrections.HistorySection; set => RecordsWorkspace.Corrections.HistorySection=value; }

    internal OehsProgramScopedApplicationDataStore _dataStore { get => Session.Store; set => Session.Store = value; }

    internal ProgressPaymentCalculationConstants _calculationConstants { get => Session.Constants; set => Session.Constants = value; }

    internal List<ProgressPaymentCalculationConstantsChange> _calculationConstantsHistory { get => Session.ConstantsHistory; set => Session.ConstantsHistory = value; }

    internal readonly ProgressPaymentArchiveStore _archiveStore = new();

    internal ObservableCollection<ArchiveRow> _archiveRows => RecordsWorkspace.Archives;

    internal Guid? _lastCalculatedHistoryId { get => PaymentWorkspace.LastCalculatedId; set => PaymentWorkspace.LastCalculatedId=value; }

    internal string? _lastSelectedPaymentMonthKey;

    internal string? _editingArchiveSourcePath { get => RecordsWorkspace.Corrections.ArchivePath; set => RecordsWorkspace.Corrections.ArchivePath=value; }

    internal ProgressPaymentArchive? _editingArchiveSnapshot { get => RecordsWorkspace.Corrections.ArchiveSnapshot; set => RecordsWorkspace.Corrections.ArchiveSnapshot=value; }

    internal ArchiveCorrectionSection _archiveCorrectionSection { get => RecordsWorkspace.Corrections.ArchiveSection; set => RecordsWorkspace.Corrections.ArchiveSection=value; }

    internal bool _dataLoadFailed { get => Session.LoadFailed; set => Session.LoadFailed = value; }


    // Arşiv düzeltme işlemi başladıysa bölüm durumu yanlışlıkla sıfırlansa bile
    // canlı kayıt oluşturma akışına düşülmemelidir. Bu bayrak kayıt kaynağını kilitler.
    internal bool IsArchiveEditing =>
        RecordsWorkspace.Corrections.IsArchiveLocked;


    internal bool IsArchiveCorrection =>
        IsArchiveEditing &&
        _archiveCorrectionSection != ArchiveCorrectionSection.None;


    internal ProgressPaymentInput? _periodEditingInput;

    internal Guid? _periodEditingId;

    internal List<HybridPaymentDraftData> _savedHybridPaymentDrafts { get => Session.SavedDrafts; set => Session.SavedDrafts = value; }

    internal TransportationProgramType? _historyOperationProgram;

    internal bool _operationsReady;

    internal ProgressPaymentHistoryData? _homeOutputPayment { get => OutputWorkspace.HomePayment; set => OutputWorkspace.HomePayment=value; }

    bool IContractorsState.IsArchiveEditing { get=>IsArchiveEditing; }
    ArchiveCorrectionSection IContractorsState._archiveCorrectionSection { get=>_archiveCorrectionSection; set=>_archiveCorrectionSection=value; }
    ObservableCollection<ContractorDraft> IContractorsState._contractors { get=>_contractors; }
    ObservableCollection<ContractDraftData> IContractorsState._contracts { get=>_contracts; }
    ProgressPaymentArchive? IContractorsState._editingArchiveSnapshot { get=>_editingArchiveSnapshot; set=>_editingArchiveSnapshot=value; }
    string? IContractorsState._editingContractorKey { get=>_editingContractorKey; set=>_editingContractorKey=value; }
    HistoryCorrectionSection IContractorsState._historyCorrectionSection { get=>_historyCorrectionSection; set=>_historyCorrectionSection=value; }
    RouteDraftCache<MultiRoutePaymentDraftRow> IContractorsState._multiRouteDraftCache { get=>_multiRouteDraftCache; }
    ObservableCollection<ProgressPaymentHistoryData> IContractorsState._progressHistory { get=>_progressHistory; }
    ObservableCollection<RouteDraft> IContractorsState._routes { get=>_routes; }
    bool IContractorsState._suppressArchiveDirtyTracking { get=>_suppressArchiveDirtyTracking; set=>_suppressArchiveDirtyTracking=value; }
    bool IContractorsState._suppressSelectionEvents { get=>_suppressSelectionEvents; set=>_suppressSelectionEvents=value; }
    bool IContractsState.IsArchiveEditing { get=>IsArchiveEditing; }
    ArchiveCorrectionSection IContractsState._archiveCorrectionSection { get=>_archiveCorrectionSection; set=>_archiveCorrectionSection=value; }
    ProgressPaymentCalculationConstants IContractsState._calculationConstants { get=>_calculationConstants; set=>_calculationConstants=value; }
    ObservableCollection<ContractorDraft> IContractsState._contractors { get=>_contractors; }
    ObservableCollection<ContractDraftData> IContractsState._contracts { get=>_contracts; }
    ProgressPaymentArchive? IContractsState._editingArchiveSnapshot { get=>_editingArchiveSnapshot; set=>_editingArchiveSnapshot=value; }
    string? IContractsState._editingContractNumber { get=>_editingContractNumber; set=>_editingContractNumber=value; }
    TransportationProgramType? IContractsState._editingContractProgramType { get=>_editingContractProgramType; set=>_editingContractProgramType=value; }
    string? IContractsState._editingContractTender { get=>_editingContractTender; set=>_editingContractTender=value; }
    HistoryCorrectionSection IContractsState._historyCorrectionSection { get=>_historyCorrectionSection; set=>_historyCorrectionSection=value; }
    Guid? IContractsState._historyCorrectionTargetId { get=>_historyCorrectionTargetId; set=>_historyCorrectionTargetId=value; }
    Guid? IContractsState._lastCalculatedHistoryId { get=>_lastCalculatedHistoryId; set=>_lastCalculatedHistoryId=value; }
    RouteDraftCache<MultiRoutePaymentDraftRow> IContractsState._multiRouteDraftCache { get=>_multiRouteDraftCache; }
    ObservableCollection<ProgressPaymentHistoryData> IContractsState._progressHistory { get=>_progressHistory; }
    ObservableCollection<RouteDraft> IContractsState._routes { get=>_routes; }
    bool IContractsState._suppressArchiveDirtyTracking { get=>_suppressArchiveDirtyTracking; set=>_suppressArchiveDirtyTracking=value; }
    bool IContractsState._suppressSelectionEvents { get=>_suppressSelectionEvents; set=>_suppressSelectionEvents=value; }
    bool ICorrectionsState.IsArchiveCorrection { get=>IsArchiveCorrection; }
    ArchiveCorrectionSection ICorrectionsState._archiveCorrectionSection { get=>_archiveCorrectionSection; set=>_archiveCorrectionSection=value; }
    ProgressPaymentCalculationConstants ICorrectionsState._calculationConstants { get=>_calculationConstants; set=>_calculationConstants=value; }
    ObservableCollection<ContractorDraft> ICorrectionsState._contractors { get=>_contractors; }
    ObservableCollection<ContractDraftData> ICorrectionsState._contracts { get=>_contracts; }
    ProgressPaymentArchive? ICorrectionsState._editingArchiveSnapshot { get=>_editingArchiveSnapshot; set=>_editingArchiveSnapshot=value; }
    string? ICorrectionsState._editingArchiveSourcePath { get=>_editingArchiveSourcePath; set=>_editingArchiveSourcePath=value; }
    string? ICorrectionsState._editingContractTender { get=>_editingContractTender; set=>_editingContractTender=value; }
    string? ICorrectionsState._editingContractorKey { get=>_editingContractorKey; set=>_editingContractorKey=value; }
    Guid? ICorrectionsState._editingHistoryId { get=>_editingHistoryId; set=>_editingHistoryId=value; }
    RouteDraft? ICorrectionsState._editingRoute { get=>_editingRoute; set=>_editingRoute=value; }
    HistoryCorrectionSection ICorrectionsState._historyCorrectionSection { get=>_historyCorrectionSection; set=>_historyCorrectionSection=value; }
    Guid? ICorrectionsState._historyCorrectionTargetId { get=>_historyCorrectionTargetId; set=>_historyCorrectionTargetId=value; }
    ObservableCollection<ProgressPaymentHistoryData> ICorrectionsState._progressHistory { get=>_progressHistory; }
    ObservableCollection<RouteDraft> ICorrectionsState._routes { get=>_routes; }
    bool ICorrectionsState._suppressArchiveDirtyTracking { get=>_suppressArchiveDirtyTracking; set=>_suppressArchiveDirtyTracking=value; }
    ApplicationSession<RouteDraft, ContractorDraft> IDataState.Session { get=>Session; }
    ProgressPaymentCalculationConstants IDataState._calculationConstants { get=>_calculationConstants; set=>_calculationConstants=value; }
    List<ProgressPaymentCalculationConstantsChange> IDataState._calculationConstantsHistory { get=>_calculationConstantsHistory; set=>_calculationConstantsHistory=value; }
    ObservableCollection<ContractorDraft> IDataState._contractors { get=>_contractors; }
    ObservableCollection<ContractDraftData> IDataState._contracts { get=>_contracts; }
    bool IDataState._dataLoadFailed { get=>_dataLoadFailed; set=>_dataLoadFailed=value; }
    ObservableCollection<ProgressPaymentHistoryData> IDataState._progressHistory { get=>_progressHistory; }
    ObservableCollection<RouteDraft> IDataState._routes { get=>_routes; }
    List<HybridPaymentDraftData> IDataState._savedHybridPaymentDrafts { get=>_savedHybridPaymentDrafts; set=>_savedHybridPaymentDrafts=value; }
    bool IHomeState.IsArchiveCorrection { get=>IsArchiveCorrection; }
    ProgressPaymentCalculationConstants IHomeState._calculationConstants { get=>_calculationConstants; set=>_calculationConstants=value; }
    ObservableCollection<ContractorDraft> IHomeState._contractors { get=>_contractors; }
    ObservableCollection<ContractDraftData> IHomeState._contracts { get=>_contracts; }
    string? IHomeState._editingContractTender { get=>_editingContractTender; set=>_editingContractTender=value; }
    string? IHomeState._editingContractorKey { get=>_editingContractorKey; set=>_editingContractorKey=value; }
    Guid? IHomeState._editingHistoryId { get=>_editingHistoryId; set=>_editingHistoryId=value; }
    RouteDraft? IHomeState._editingRoute { get=>_editingRoute; set=>_editingRoute=value; }
    TransportationProgramType? IHomeState._historyOperationProgram { get=>_historyOperationProgram; set=>_historyOperationProgram=value; }
    ProgressPaymentHistoryData? IHomeState._homeOutputPayment { get=>_homeOutputPayment; set=>_homeOutputPayment=value; }
    bool IHomeState._operationsReady { get=>_operationsReady; set=>_operationsReady=value; }
    ObservableCollection<ProgressPaymentHistoryData> IHomeState._progressHistory { get=>_progressHistory; }
    ObservableCollection<RouteDraft> IHomeState._routes { get=>_routes; }
    ObservableCollection<ArchiveRow> IInitializationState._archiveRows { get=>_archiveRows; }
    ObservableCollection<ContractorDraft> IInitializationState._contractors { get=>_contractors; }
    ObservableCollection<ContractDraftData> IInitializationState._contracts { get=>_contracts; }
    ObservableCollection<HistoryRow> IInitializationState._historyRows { get=>_historyRows; }
    ObservableCollection<MultiRoutePaymentDraftRow> IInitializationState._multiRoutePaymentRows { get=>_multiRoutePaymentRows; }
    ObservableCollection<ReportRow> IInitializationState._reportRows { get=>_reportRows; }
    ObservableCollection<RouteDraft> IInitializationState._routes { get=>_routes; }
    ObservableCollection<SummaryRow> IInitializationState._summaryRows { get=>_summaryRows; }
    bool IMaintenanceState.IsArchiveEditing { get=>IsArchiveEditing; }
    MaintenanceCoordinator IMaintenanceState.Maintenance { get=>Maintenance; }
    ObservableCollection<ContractorDraft> IMaintenanceState._contractors { get=>_contractors; }
    ObservableCollection<ContractDraftData> IMaintenanceState._contracts { get=>_contracts; }
    bool IMaintenanceState._dataLoadFailed { get=>_dataLoadFailed; set=>_dataLoadFailed=value; }
    string? IMaintenanceState._editingContractTender { get=>_editingContractTender; set=>_editingContractTender=value; }
    string? IMaintenanceState._editingContractorKey { get=>_editingContractorKey; set=>_editingContractorKey=value; }
    Guid? IMaintenanceState._editingHistoryId { get=>_editingHistoryId; set=>_editingHistoryId=value; }
    RouteDraft? IMaintenanceState._editingRoute { get=>_editingRoute; set=>_editingRoute=value; }
    Guid? IMaintenanceState._historyCorrectionTargetId { get=>_historyCorrectionTargetId; set=>_historyCorrectionTargetId=value; }
    ObservableCollection<MultiRoutePaymentDraftRow> IMaintenanceState._multiRoutePaymentRows { get=>_multiRoutePaymentRows; }
    ObservableCollection<ProgressPaymentHistoryData> IMaintenanceState._progressHistory { get=>_progressHistory; }
    ObservableCollection<RouteDraft> IMaintenanceState._routes { get=>_routes; }
    bool INavigationState.IsArchiveCorrection { get=>IsArchiveCorrection; }
    ArchiveCorrectionSection INavigationState._archiveCorrectionSection { get=>_archiveCorrectionSection; set=>_archiveCorrectionSection=value; }
    bool INavigationState._operationsReady { get=>_operationsReady; set=>_operationsReady=value; }
    OutputWorkspaceViewModel<ReportRow, SummaryRow> IOutputsState.OutputWorkspace { get=>OutputWorkspace; }
    ApplicationSession<RouteDraft, ContractorDraft> IOutputsState.Session { get=>Session; }
    OehsProgramScopedApplicationDataStore IOutputsState._dataStore { get=>_dataStore; set=>_dataStore=value; }
    ProgressPaymentHistoryData? IOutputsState._homeOutputPayment { get=>_homeOutputPayment; set=>_homeOutputPayment=value; }
    ObservableCollection<ProgressPaymentHistoryData> IOutputsState._progressHistory { get=>_progressHistory; }
    ObservableCollection<ReportRow> IOutputsState._reportRows { get=>_reportRows; }
    ObservableCollection<RouteDraft> IOutputsState._routes { get=>_routes; }
    ObservableCollection<SummaryRow> IOutputsState._summaryRows { get=>_summaryRows; }
    bool IOutputsState._suppressSelectionEvents { get=>_suppressSelectionEvents; set=>_suppressSelectionEvents=value; }
    bool IPaymentState.IsArchiveEditing { get=>IsArchiveEditing; }
    PaymentWorkspaceViewModel<MultiRoutePaymentDraftRow> IPaymentState.PaymentWorkspace { get=>PaymentWorkspace; }
    ApplicationSession<RouteDraft, ContractorDraft> IPaymentState.Session { get=>Session; }
    ArchiveCorrectionSection IPaymentState._archiveCorrectionSection { get=>_archiveCorrectionSection; set=>_archiveCorrectionSection=value; }
    ProgressPaymentCalculationConstants IPaymentState._calculationConstants { get=>_calculationConstants; set=>_calculationConstants=value; }
    ObservableCollection<ContractorDraft> IPaymentState._contractors { get=>_contractors; }
    ObservableCollection<ContractDraftData> IPaymentState._contracts { get=>_contracts; }
    ProgressPaymentArchive? IPaymentState._editingArchiveSnapshot { get=>_editingArchiveSnapshot; set=>_editingArchiveSnapshot=value; }
    Guid? IPaymentState._editingHistoryId { get=>_editingHistoryId; set=>_editingHistoryId=value; }
    RouteDraft? IPaymentState._editingRoute { get=>_editingRoute; set=>_editingRoute=value; }
    HistoryCorrectionSection IPaymentState._historyCorrectionSection { get=>_historyCorrectionSection; set=>_historyCorrectionSection=value; }
    Guid? IPaymentState._historyCorrectionTargetId { get=>_historyCorrectionTargetId; set=>_historyCorrectionTargetId=value; }
    TransportationProgramType? IPaymentState._historyOperationProgram { get=>_historyOperationProgram; set=>_historyOperationProgram=value; }
    Guid? IPaymentState._lastCalculatedHistoryId { get=>_lastCalculatedHistoryId; set=>_lastCalculatedHistoryId=value; }
    string? IPaymentState._lastProgressDefaultsRouteKey { get=>_lastProgressDefaultsRouteKey; set=>_lastProgressDefaultsRouteKey=value; }
    string? IPaymentState._lastSelectedPaymentMonthKey { get=>_lastSelectedPaymentMonthKey; set=>_lastSelectedPaymentMonthKey=value; }
    RouteDraftCache<MultiRoutePaymentDraftRow> IPaymentState._multiRouteDraftCache { get=>_multiRouteDraftCache; }
    ObservableCollection<MultiRoutePaymentDraftRow> IPaymentState._multiRoutePaymentRows { get=>_multiRoutePaymentRows; }
    Guid? IPaymentState._periodEditingId { get=>_periodEditingId; set=>_periodEditingId=value; }
    ProgressPaymentInput? IPaymentState._periodEditingInput { get=>_periodEditingInput; set=>_periodEditingInput=value; }
    ObservableCollection<ProgressPaymentHistoryData> IPaymentState._progressHistory { get=>_progressHistory; }
    ObservableCollection<RouteDraft> IPaymentState._routes { get=>_routes; }
    List<HybridPaymentDraftData> IPaymentState._savedHybridPaymentDrafts { get=>_savedHybridPaymentDrafts; set=>_savedHybridPaymentDrafts=value; }
    bool IPaymentState._suppressArchiveDirtyTracking { get=>_suppressArchiveDirtyTracking; set=>_suppressArchiveDirtyTracking=value; }
    bool IPaymentState._suppressMinimumWageSupportToggle { get=>_suppressMinimumWageSupportToggle; set=>_suppressMinimumWageSupportToggle=value; }
    bool IPaymentState._suppressSelectionEvents { get=>_suppressSelectionEvents; set=>_suppressSelectionEvents=value; }
    RouteDraftCache<MultiRoutePaymentDraftRow> IRecordsState._multiRouteDraftCache => _multiRouteDraftCache;
    ApplicationSession<RouteDraft, ContractorDraft> IRecordsState.Session => Session;
    ArchiveCorrectionSection IRecordsState._archiveCorrectionSection { get=>_archiveCorrectionSection; set=>_archiveCorrectionSection=value; }
    ObservableCollection<ArchiveRow> IRecordsState._archiveRows { get=>_archiveRows; }
    ProgressPaymentArchiveStore IRecordsState._archiveStore { get=>_archiveStore; }
    ObservableCollection<ContractorDraft> IRecordsState._contractors { get=>_contractors; }
    ObservableCollection<ContractDraftData> IRecordsState._contracts { get=>_contracts; }
    ProgressPaymentArchive? IRecordsState._editingArchiveSnapshot { get=>_editingArchiveSnapshot; set=>_editingArchiveSnapshot=value; }
    string? IRecordsState._editingArchiveSourcePath { get=>_editingArchiveSourcePath; set=>_editingArchiveSourcePath=value; }
    Guid? IRecordsState._editingHistoryId { get=>_editingHistoryId; set=>_editingHistoryId=value; }
    TransportationProgramType? IRecordsState._historyOperationProgram { get=>_historyOperationProgram; set=>_historyOperationProgram=value; }
    ObservableCollection<HistoryRow> IRecordsState._historyRows { get=>_historyRows; }
    Guid? IRecordsState._lastCalculatedHistoryId { get=>_lastCalculatedHistoryId; set=>_lastCalculatedHistoryId=value; }
    bool IRecordsState._operationsReady { get=>_operationsReady; set=>_operationsReady=value; }
    Guid? IRecordsState._periodEditingId { get=>_periodEditingId; set=>_periodEditingId=value; }
    ProgressPaymentInput? IRecordsState._periodEditingInput { get=>_periodEditingInput; set=>_periodEditingInput=value; }
    ObservableCollection<ProgressPaymentHistoryData> IRecordsState._progressHistory { get=>_progressHistory; }
    ObservableCollection<RouteDraft> IRecordsState._routes { get=>_routes; }
    bool IRoutesState.IsArchiveEditing { get=>IsArchiveEditing; }
    ArchiveCorrectionSection IRoutesState._archiveCorrectionSection { get=>_archiveCorrectionSection; set=>_archiveCorrectionSection=value; }
    ProgressPaymentCalculationConstants IRoutesState._calculationConstants { get=>_calculationConstants; set=>_calculationConstants=value; }
    ObservableCollection<ContractorDraft> IRoutesState._contractors { get=>_contractors; }
    ProgressPaymentArchive? IRoutesState._editingArchiveSnapshot { get=>_editingArchiveSnapshot; set=>_editingArchiveSnapshot=value; }
    RouteDraft? IRoutesState._editingRoute { get=>_editingRoute; set=>_editingRoute=value; }
    HistoryCorrectionSection IRoutesState._historyCorrectionSection { get=>_historyCorrectionSection; set=>_historyCorrectionSection=value; }
    Guid? IRoutesState._historyCorrectionTargetId { get=>_historyCorrectionTargetId; set=>_historyCorrectionTargetId=value; }
    RouteDraftCache<MultiRoutePaymentDraftRow> IRoutesState._multiRouteDraftCache { get=>_multiRouteDraftCache; }
    ObservableCollection<ProgressPaymentHistoryData> IRoutesState._progressHistory { get=>_progressHistory; }
    ObservableCollection<RouteDraft> IRoutesState._routes { get=>_routes; }
    bool IRoutesState._suppressArchiveDirtyTracking { get=>_suppressArchiveDirtyTracking; set=>_suppressArchiveDirtyTracking=value; }
    bool IRoutesState._suppressSelectionEvents { get=>_suppressSelectionEvents; set=>_suppressSelectionEvents=value; }
    ObservableCollection<ContractDraftData> ISelectionsState._contracts { get=>_contracts; }
    bool ISelectionsState._suppressSelectionEvents { get=>_suppressSelectionEvents; set=>_suppressSelectionEvents=value; }
    ProgressPaymentCalculationConstants ISettingsState._calculationConstants { get=>_calculationConstants; set=>_calculationConstants=value; }
    List<ProgressPaymentCalculationConstantsChange> ISettingsState._calculationConstantsHistory { get=>_calculationConstantsHistory; set=>_calculationConstantsHistory=value; }
    ProgressPaymentArchiveStore IArchiveActionsState._archiveStore {get=>_archiveStore;}
    ObservableCollection<ContractorDraft> IArchiveActionsState._contractors {get=>_contractors;}
    ObservableCollection<ContractDraftData> IArchiveActionsState._contracts {get=>_contracts;}
    ProgressPaymentArchive? IArchiveActionsState._editingArchiveSnapshot {get=>_editingArchiveSnapshot;set=>_editingArchiveSnapshot=value;}
    string? IArchiveActionsState._editingArchiveSourcePath {get=>_editingArchiveSourcePath;set=>_editingArchiveSourcePath=value;}
    Guid? IArchiveActionsState._lastCalculatedHistoryId {get=>_lastCalculatedHistoryId;set=>_lastCalculatedHistoryId=value;}
    ObservableCollection<ProgressPaymentHistoryData> IArchiveActionsState._progressHistory {get=>_progressHistory;}
    ObservableCollection<RouteDraft> IArchiveActionsState._routes {get=>_routes;}
}
