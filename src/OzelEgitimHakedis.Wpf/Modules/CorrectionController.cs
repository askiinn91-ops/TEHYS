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
internal sealed class CorrectionController
{
    private readonly ICorrectionsView _view;
    private readonly ICorrectionsState _state;
    private readonly WorkspaceNotifications _notifications;
    internal CorrectionsCapabilities Capabilities {private get;set;}=null!;
    internal CorrectionController(ICorrectionsView view,ICorrectionsState state,WorkspaceNotifications notifications) {_view=view;_state=state;_notifications=notifications;}
    private Window View=>_view.Owner;
    private bool IsInitialized=>View.IsInitialized;
    private bool IsEnabled {get=>View.IsEnabled;set=>View.IsEnabled=value;}
    private System.Windows.Threading.Dispatcher Dispatcher=>View.Dispatcher;
    private ResourceDictionary Resources=>View.Resources;
    private object FindResource(object key)=>View.FindResource(key);
    private void Close()=>View.Close();
    private void NavigateTo(string page)=>Capabilities.Navigate(page);
    private void UpdateShellText(string module)=>Capabilities.ShellText(module);
    private void RefreshViews(params ScreenRegion[] views)=>_notifications.Refresh(views);
    private System.Windows.Controls.TextBlock ArchiveStatusTextBlock => _view.ArchiveStatusTextBlock;
    private System.Windows.Controls.TextBlock CalculationStatusTextBlock => _view.CalculationStatusTextBlock;
    private System.Windows.Controls.TextBlock ContractStatusTextBlock => _view.ContractStatusTextBlock;
    private System.Windows.Controls.TextBlock ContractorStatusTextBlock => _view.ContractorStatusTextBlock;
    private System.Windows.Controls.TextBlock ProgressCalculationSummaryTextBlock => _view.ProgressCalculationSummaryTextBlock;
    private System.Windows.Controls.TextBlock RouteStatusTextBlock => _view.RouteStatusTextBlock;
    private bool IsArchiveCorrection {get=>_state.IsArchiveCorrection;}
    private ArchiveCorrectionSection _archiveCorrectionSection {get=>_state._archiveCorrectionSection;set=>_state._archiveCorrectionSection=value;}
    private ProgressPaymentCalculationConstants _calculationConstants {get=>_state._calculationConstants;set=>_state._calculationConstants=value;}
    private ObservableCollection<ContractorDraft> _contractors {get=>_state._contractors;}
    private ObservableCollection<ContractDraftData> _contracts {get=>_state._contracts;}
    private ProgressPaymentArchive? _editingArchiveSnapshot {get=>_state._editingArchiveSnapshot;set=>_state._editingArchiveSnapshot=value;}
    private string? _editingArchiveSourcePath {get=>_state._editingArchiveSourcePath;set=>_state._editingArchiveSourcePath=value;}
    private string? _editingContractTender {get=>_state._editingContractTender;set=>_state._editingContractTender=value;}
    private string? _editingContractorKey {get=>_state._editingContractorKey;set=>_state._editingContractorKey=value;}
    private Guid? _editingHistoryId {get=>_state._editingHistoryId;set=>_state._editingHistoryId=value;}
    private RouteDraft? _editingRoute {get=>_state._editingRoute;set=>_state._editingRoute=value;}
    private HistoryCorrectionSection _historyCorrectionSection {get=>_state._historyCorrectionSection;set=>_state._historyCorrectionSection=value;}
    private Guid? _historyCorrectionTargetId {get=>_state._historyCorrectionTargetId;set=>_state._historyCorrectionTargetId=value;}
    private ObservableCollection<ProgressPaymentHistoryData> _progressHistory {get=>_state._progressHistory;}
    private ObservableCollection<RouteDraft> _routes {get=>_state._routes;}
    private bool _suppressArchiveDirtyTracking {get=>_state._suppressArchiveDirtyTracking;set=>_state._suppressArchiveDirtyTracking=value;}
    private ProgressCorrectionTarget? AskHistoryEditTarget(ProgressPaymentHistoryData item) => Capabilities.AskHistoryEditTarget(item);
    private ProgressPaymentInput AttachEditingPeriods(ProgressPaymentInput input) => Capabilities.AttachEditingPeriods(input);
    private void BeginContractHistoryEdit(ProgressPaymentHistoryData item) => Capabilities.BeginContractHistoryEdit(item);
    private void BeginContractorHistoryEdit(ProgressPaymentHistoryData item) => Capabilities.BeginContractorHistoryEdit(item);
    private void BeginHistoryOrArchiveCorrection(ProgressPaymentHistoryData item) => Capabilities.BeginHistoryOrArchiveCorrection(item);
    private void BeginProgressHistoryEdit(ProgressPaymentHistoryData item) => Capabilities.BeginProgressHistoryEdit(item);
    private void BeginRouteHistoryEdit(ProgressPaymentHistoryData item) => Capabilities.BeginRouteHistoryEdit(item);
    private void ClearContractFormOnly() => Capabilities.ClearContractFormOnly();
    private void ClearContractValidationVisuals() => Capabilities.ClearContractValidationVisuals();
    private void ClearProgressEntryFields(bool clearTenderSelection = true) => Capabilities.ClearProgressEntryFields(clearTenderSelection);
    private void ClearRouteValidationVisuals() => Capabilities.ClearRouteValidationVisuals();
    private ContractDraftData? FindContract(

        string? tenderNumber,

        string? contractNumber,

        TransportationProgramType? programType = null) => Capabilities.FindContract(tenderNumber, contractNumber, programType);
    private ContractorDraft? FindContractor(

        string taxOrIdentityNumber,

        TransportationProgramType? programType = null) => Capabilities.FindContractor(taxOrIdentityNumber, programType);
    private ProgressPaymentHistoryData? GetLastCalculatedProgress() => Capabilities.GetLastCalculatedProgress();
    private bool IsOperationPayment(ProgressPaymentHistoryData p, Guid id) => Capabilities.IsOperationPayment(p, id);
    private void NavigateToArchives() => Capabilities.NavigateToArchives();
    private void ResetEditorUiToCreateMode() => Capabilities.ResetEditorUiToCreateMode();
    private void RestoreLiveProgressEditorSelectorContext() => Capabilities.RestoreLiveProgressEditorSelectorContext();
    private bool SavePersistedData(bool showErrorDialog = true) => Capabilities.SavePersistedData(showErrorDialog);
    private void SetProgressEditorMode(bool editing, bool archiveCorrection = false) => Capabilities.SetProgressEditorMode(editing, archiveCorrection);
    private void UpdateArchiveView() => Capabilities.UpdateArchiveView();
    private void UpdateProgressCalculationDisplay(ProgressPaymentCalculation result, decimal workDays) => Capabilities.UpdateProgressCalculationDisplay(result, workDays);

    internal bool SaveArchiveCorrectionSnapshot(ProgressPaymentArchive updatedArchive, string sectionName)
    {
        var correctionSection = _archiveCorrectionSection;

        if (IsArchiveCorrection && !ArchiveCorrectionInputsDiffer())
        {
            SetArchiveCorrectionStatus("Herhangi bir değişiklik algılanmadı; arşiv kaydı değiştirilmedi.", warning: false);
            return false;
        }

        try
        {
            // Recalculate from saved inputs before asking permission to replace the archive.
            var recalculatedPayment = updatedArchive.ProgressPayment with
            {
                Calculation = PaymentScreenModel.Calculate(updatedArchive.ProgressPayment.Input, _calculationConstants)
            };
            updatedArchive = updatedArchive with
            {
                ProgressPayment = recalculatedPayment,
                PdfFileName = BuildArchivePdfFileName(recalculatedPayment)
            };

            var originalArchive = _editingArchiveSnapshot!;
            var newNetPayable = recalculatedPayment.Calculation.NetPayable;
            var differences = PaymentOperationsService.CompareFields(originalArchive.Contract, updatedArchive.Contract, "Sözleşme")
                .Concat(CompareContractorFields(originalArchive.Contractor, updatedArchive.Contractor))
                .Concat(PaymentOperationsService.CompareFields(originalArchive.Route, updatedArchive.Route, "Hat")).ToArray();
            var confirmation = ShowPaymentComparison("OEHS — Değişiklik Onayı",
                $"{sectionName} değişiklikleri uygulansın mı? Yeni revizyon oluşturulacak; v{originalArchive.Revision:00} korunacak.",
                originalArchive.ProgressPayment, recalculatedPayment, differences);

            if (confirmation != MessageBoxResult.Yes)
            {
                CalculationStatusTextBlock.Text = "Değişiklikler uygulanmadı; arşiv kaydı korunuyor.";
                ArchiveStatusTextBlock.Text = "DEĞİŞİKLİK İPTAL EDİLDİ";
                SetArchiveCorrectionStatus("Değişiklikler iptal edildi; arşiv kaydı korunuyor. Alanlarınızı gözden geçirip yeniden onaylayabilirsiniz.", warning: true);
                return false;
            }

            if (string.IsNullOrWhiteSpace(_editingArchiveSourcePath))
                throw new ProgressPaymentArchiveException("Güncellenecek arşiv dosyası belirlenemedi.");

            updatedArchive = updatedArchive with
            {
                ArchivedAt = DateTime.UtcNow,
                Source = "ArchiveCorrection"
            };
            var finalPath = ProgressPaymentArchiveStore.SaveRevision(_editingArchiveSourcePath, updatedArchive);
            updatedArchive = ProgressPaymentArchiveStore.Load(finalPath);
            recalculatedPayment = updatedArchive.ProgressPayment;

            var historyMirrorUpdated = false;
            var historyMirrorSaved = true;
            var matchingHistoryIndex = _progressHistory
                .Select((item, index) => (item, index))
                .Where(pair => pair.item.Id == recalculatedPayment.Id && pair.item.Input.ProgramType == recalculatedPayment.Input.ProgramType)
                .Select(pair => pair.index)
                .DefaultIfEmpty(-1)
                .First();

            if (matchingHistoryIndex >= 0)
            {
                // Keep the editable history row synchronized with its authoritative archive snapshot.
                // If the secondary JSON save fails, roll the in-memory mirror back instead of
                // displaying unsaved data as though it were persisted. The archive revision remains
                // authoritative and the warning below reports that the mirror could not be saved.
                var previousHistoryItem = _progressHistory[matchingHistoryIndex];
                _progressHistory[matchingHistoryIndex] = recalculatedPayment;
                historyMirrorUpdated = true;
                historyMirrorSaved = SavePersistedData();
                if (!historyMirrorSaved)
                {
                    _progressHistory[matchingHistoryIndex] = previousHistoryItem;
                    historyMirrorUpdated = false;
                }
                RefreshViews(ScreenRegion.History, ScreenRegion.Summary, ScreenRegion.Reports, ScreenRegion.HomeSummary, ScreenRegion.Acceptance);
                }

            ArchiveStatusTextBlock.Text = $"YENİ ARŞİV REVİZYONU v{updatedArchive.Revision:00} OLUŞTURULDU";
            CalculationStatusTextBlock.Text =
                !historyMirrorSaved
                    ? $"{sectionName} düzeltmesi yeni arşiv revision'ı olarak kaydedildi; ancak ana hakediş geçmişi diske yazılamadı. Kayıt durumunu kontrol edin."
                    : historyMirrorUpdated
                        ? $"{sectionName} değişiklikleri yeni arşiv revision'ı ve ana hakediş geçmişine kaydedildi. Önceki revisionlar korundu."
                        : $"{sectionName} değişiklikleri yeni arşiv revision'ı v{updatedArchive.Revision:00} olarak kaydedildi. Önceki revisionlar korundu.";

            _suppressArchiveDirtyTracking = true;
            try
            {
                ClearArchivedEditorFields(correctionSection);
                ClearArchiveCorrectionState();
            }
            finally
            {
                _suppressArchiveDirtyTracking = false;
            }
            UpdateArchiveView();
            NavigateToArchives();

            // Panel navigation and selection refreshes can restore previous payment
            // editor values. Clear the hakediş inputs after navigation as a final guard.
            if (correctionSection == ArchiveCorrectionSection.ProgressPayment)
            {
                ClearProgressEntryFields();
                SetProgressEditorMode(false);
            }

            NightMessageBox.Show(
                $"{sectionName} değişiklikleri başarıyla uygulandı.\n\n" +
                $"Yeni hesaplanan net tutar: {FormatMoney(newNetPayable)}\n" +
                $"Yeni arşiv revision'ı: v{updatedArchive.Revision:00}. Önceki revisionlar korunmuştur.\n" +
                (!historyMirrorSaved
                    ? "DİKKAT: Arşiv güncellendi ancak ana hakediş geçmişi diske yazılamadı. Üstteki kayıt durumunu kontrol edin.\n\n"
                    : historyMirrorUpdated
                        ? "Ana hakediş geçmişi de güncellendi.\n\n"
                        : "Bu arşiv için ana hakediş geçmişinde eşleşen satır yoktu; arşiv dosyası güncellendi.\n\n") +
                $"Dosya: {Path.GetFileName(finalPath)}",
                "OEHS — Arşiv Güncellendi",
                MessageBoxButton.OK,
                historyMirrorSaved ? MessageBoxImage.Information : MessageBoxImage.Warning);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ProgressPaymentArchiveException or ArgumentOutOfRangeException)
        {
            ArchiveStatusTextBlock.Text = "ARŞİV HATASI";
            CalculationStatusTextBlock.Text = ex.Message;
            NightMessageBox.Show(
                $"Arşiv güncellenemedi.\n\n{ex.Message}",
                "OEHS — Arşiv Hatası",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            return false;
        }
    }



    internal void ClearArchivedEditorFields(ArchiveCorrectionSection section)
    {
        switch(section)
        {
            case ArchiveCorrectionSection.Contract:Capabilities.ClearArchivedContractInputs();break;
            case ArchiveCorrectionSection.Contractor:Capabilities.ClearArchivedContractorInputs();break;
            case ArchiveCorrectionSection.Route:Capabilities.ClearArchivedRouteInputs();break;
            case ArchiveCorrectionSection.ProgressPayment:Capabilities.ClearArchivedPaymentInputs();break;
        }
    }


    internal decimal ComparisonReportNet(ProgressPaymentHistoryData payment)
    {
        var history=_progressHistory.Where(p=>p.Id!=payment.Id).Append(payment).ToArray();
        return ProgressPaymentReportService.CalculateReportNetPayable(payment,ProgressPaymentReportService.Calculate(payment,history));
    }


    internal MessageBoxResult ShowPaymentComparison(string title,string scope,ProgressPaymentHistoryData original,
        ProgressPaymentHistoryData proposed,IReadOnlyList<PaymentDifference>? extra=null)
    {
        var differences=PaymentOperationsService.Compare(original,proposed).ToList();
        if(extra is not null) differences.AddRange(extra);
        var oldReport=ComparisonReportNet(original);var newReport=ComparisonReportNet(proposed);
        if(oldReport!=newReport) differences.Add(new("PDF net ödeme",FormatMoney(oldReport),FormatMoney(newReport)));
        var totals=$"Hesaplanan net: {FormatMoney(original.Calculation.NetPayable)} → {FormatMoney(proposed.Calculation.NetPayable)}\n"+
            $"Fark: {FormatMoney(proposed.Calculation.NetPayable-original.Calculation.NetPayable)}\nPDF net ödeme: {FormatMoney(oldReport)} → {FormatMoney(newReport)}";
        var dialog=new PaymentComparisonDialog(title,scope,differences.DistinctBy(d=>d.Field).ToArray(),totals){Owner = View};
        return dialog.ShowDialog()==true?MessageBoxResult.Yes:MessageBoxResult.No;
    }


    internal IReadOnlyList<PaymentDifference> LiveEditorDifferences(ProgressPaymentHistoryData original) => CreatePreview().LiveEditorDifferences(original);



    



    internal void ArchiveCorrectionInput_TextChanged(object? sender, TextChangedEventArgs e) =>
        RefreshArchiveCorrectionStatus();



    internal void ArchiveCorrectionInput_DateChanged(object? sender, SelectionChangedEventArgs e) =>
        RefreshArchiveCorrectionStatus();



    internal void ArchiveCorrectionInput_Toggled(object? sender, RoutedEventArgs e) =>
        RefreshArchiveCorrectionStatus();



    internal bool ArchiveCorrectionInputsDiffer() => CreatePreview().ArchiveCorrectionInputsDiffer();



    internal bool TryCreateArchiveCorrectionPreview(
        out ProgressPaymentInput input,
        out ProgressPaymentCalculation calculation,
        out string message) => CreatePreview().TryCreateArchiveCorrectionPreview(out input, out calculation, out message);



    internal void SetArchiveCorrectionStatus(string message, bool warning)
    {
        var brush = new System.Windows.Media.SolidColorBrush(
            warning
                ? System.Windows.Media.Color.FromRgb(230, 163, 40)
                : System.Windows.Media.Color.FromRgb(36, 104, 216));

        switch (_archiveCorrectionSection)
        {
            case ArchiveCorrectionSection.Contract:
                ContractStatusTextBlock.Text = message;
                ContractStatusTextBlock.Foreground = brush;
                ContractStatusTextBlock.FontWeight = warning ? FontWeights.Bold : FontWeights.SemiBold;
                break;
            case ArchiveCorrectionSection.Contractor:
                ContractorStatusTextBlock.Text = message;
                ContractorStatusTextBlock.Foreground = brush;
                ContractorStatusTextBlock.FontWeight = warning ? FontWeights.Bold : FontWeights.SemiBold;
                break;
            case ArchiveCorrectionSection.Route:
                RouteStatusTextBlock.Text = message;
                RouteStatusTextBlock.Foreground = brush;
                RouteStatusTextBlock.FontWeight = warning ? FontWeights.Bold : FontWeights.SemiBold;
                break;
            case ArchiveCorrectionSection.ProgressPayment:
                CalculationStatusTextBlock.Text = message;
                CalculationStatusTextBlock.Foreground = brush;
                CalculationStatusTextBlock.FontWeight = warning ? FontWeights.Bold : FontWeights.SemiBold;
                break;
        }
    }



    internal void ClearLiveHistoryCorrectionContext()
    {
        _historyCorrectionTargetId = null;
        _historyCorrectionSection = HistoryCorrectionSection.None;
    }



    internal void SetLiveHistoryCorrectionContext(Guid targetId, HistoryCorrectionSection section)
    {
        _historyCorrectionTargetId = targetId;
        _historyCorrectionSection = section;
        RefreshArchiveCorrectionStatus();
    }



    internal ProgressPaymentHistoryData? GetLiveHistoryCorrectionTarget() =>
        _historyCorrectionTargetId is Guid id
            ? _progressHistory.FirstOrDefault(x => IsOperationPayment(x, id))
            : null;



    internal void SetHistoryCorrectionStatus(string message, bool warning)
    {
        var brush = new System.Windows.Media.SolidColorBrush(
            warning
                ? System.Windows.Media.Color.FromRgb(230, 163, 40)
                : System.Windows.Media.Color.FromRgb(36, 104, 216));

        switch (_historyCorrectionSection)
        {
            case HistoryCorrectionSection.Contract:
                ContractStatusTextBlock.Text = message;
                ContractStatusTextBlock.Foreground = brush;
                ContractStatusTextBlock.FontWeight = warning ? FontWeights.Bold : FontWeights.SemiBold;
                break;
            case HistoryCorrectionSection.Contractor:
                ContractorStatusTextBlock.Text = message;
                ContractorStatusTextBlock.Foreground = brush;
                ContractorStatusTextBlock.FontWeight = warning ? FontWeights.Bold : FontWeights.SemiBold;
                break;
            case HistoryCorrectionSection.Route:
                RouteStatusTextBlock.Text = message;
                RouteStatusTextBlock.Foreground = brush;
                RouteStatusTextBlock.FontWeight = warning ? FontWeights.Bold : FontWeights.SemiBold;
                break;
            case HistoryCorrectionSection.ProgressPayment:
                CalculationStatusTextBlock.Text = message;
                CalculationStatusTextBlock.Foreground = brush;
                CalculationStatusTextBlock.FontWeight = warning ? FontWeights.Bold : FontWeights.SemiBold;
                break;
        }
    }



    internal bool HistoryCorrectionInputsDiffer() => CreatePreview().HistoryCorrectionInputsDiffer();



    internal bool TryCreateHistoryCorrectionPreview(
        out ProgressPaymentInput input,
        out ProgressPaymentCalculation calculation,
        out string message) => CreatePreview().TryCreateHistoryCorrectionPreview(out input, out calculation, out message);



    internal void RefreshHistoryCorrectionStatus()
    {
        var item = GetLiveHistoryCorrectionTarget();
        if (item is null)
            return;

        if (!HistoryCorrectionInputsDiffer())
        {
            UpdateProgressCalculationDisplay(item.Calculation, item.Input.WorkDays);
            ProgressCalculationSummaryTextBlock.Text = "KAYITLI HESAP";
            SetHistoryCorrectionStatus("Hakediş düzeltme modu açık. Henüz değişiklik yok.", warning: false);
            return;
        }

        if (!TryCreateHistoryCorrectionPreview(out var input, out var calculation, out var message))
        {
            ProgressCalculationSummaryTextBlock.Text = "KONTROL GEREKLİ";
            SetHistoryCorrectionStatus(
                $"DEĞİŞİKLİK ALGILANDI — {message} Net ödeme önizlemesi için alanı düzeltin.",
                warning: true);
            return;
        }

        UpdateProgressCalculationDisplay(calculation, input.WorkDays);
        ProgressCalculationSummaryTextBlock.Text = "ÖNİZLEME • KAYDEDİLMEDİ";
        SetHistoryCorrectionStatus(
            $"DEĞİŞİKLİK ALGILANDI — Net ödeme: {FormatMoney(item.Calculation.NetPayable)} → " +
            $"{FormatMoney(calculation.NetPayable)}. DÜZENLE düğmesine basıp onayladığınızda mevcut hakediş kaydı güncellenecek.",
            warning: true);
    }



    internal bool ConfirmLiveHistoryCorrection(string sectionName, ProgressPaymentHistoryData? proposedPayment = null)
    {
        if (_historyCorrectionTargetId is not Guid targetId ||
            _historyCorrectionSection == HistoryCorrectionSection.None ||
            !HistoryCorrectionInputsDiffer())
            return true;

        var original = _progressHistory.FirstOrDefault(x => IsOperationPayment(x, targetId));
        if (original is null)
        {
            SetHistoryCorrectionStatus("Düzenlenen hakediş artık geçmiş listesinde bulunmuyor; kayıt değiştirilmedi.", warning: true);
            return false;
        }

        if (proposedPayment is null)
        {
            if (!TryCreateHistoryCorrectionPreview(out var previewInput, out var preview, out var message))
            {
                SetHistoryCorrectionStatus($"Düzeltme onaylanamadı: {message}", warning: true);
                return false;
            }
            proposedPayment = original with { Input = previewInput, Calculation = preview };
        }
        var confirmation = ShowPaymentComparison("OEHS — Hakediş Düzeltme Onayı",
            $"{sectionName} değişiklikleri uygulansın mı? Mevcut canlı kayıt güncellenecek.",
            original, proposedPayment, LiveEditorDifferences(original));

        if (confirmation == MessageBoxResult.Yes)
            return true;

        SetHistoryCorrectionStatus("Değişiklikler iptal edildi; mevcut hakediş kaydı korunuyor. Alanları düzenleyip yeniden onaylayabilirsiniz.", warning: true);
        return false;
    }



    internal void RefreshArchiveCorrectionStatus()
    {
        if (_suppressArchiveDirtyTracking)
            return;

        if (IsArchiveCorrection && _editingArchiveSnapshot is not null)
        {
            var archive = _editingArchiveSnapshot;
            if (!ArchiveCorrectionInputsDiffer())
            {
                UpdateProgressCalculationDisplay(archive.ProgressPayment.Calculation, archive.ProgressPayment.Input.WorkDays);
                ProgressCalculationSummaryTextBlock.Text = "KAYITLI HESAP";
                SetArchiveCorrectionStatus("Arşiv düzeltme modu açık. Henüz değişiklik yok.", warning: false);
                return;
            }

            if (!TryCreateArchiveCorrectionPreview(out var archiveInput, out var archiveCalculation, out var archiveMessage))
            {
                ProgressCalculationSummaryTextBlock.Text = "KONTROL GEREKLİ";
                SetArchiveCorrectionStatus(
                    $"DEĞİŞİKLİK ALGILANDI — {archiveMessage} Net ödeme önizlemesi için alanı düzeltin.",
                    warning: true);
                return;
            }

            UpdateProgressCalculationDisplay(archiveCalculation, archiveInput.WorkDays);
            ProgressCalculationSummaryTextBlock.Text = "ÖNİZLEME • KAYDEDİLMEDİ";
            SetArchiveCorrectionStatus(
                $"DEĞİŞİKLİK ALGILANDI — Net ödeme: {FormatMoney(archive.ProgressPayment.Calculation.NetPayable)} → " +
                $"{FormatMoney(archiveCalculation.NetPayable)}. DÜZENLE düğmesine basıp onayladığınızda mevcut arşiv kaydı güncellenir.",
                warning: true);
            return;
        }

        if (_historyCorrectionTargetId.HasValue && _historyCorrectionSection != HistoryCorrectionSection.None)
            RefreshHistoryCorrectionStatus();
    }


    internal bool IsArchiveCorrectionFor(ArchiveCorrectionSection section) =>
        IsArchiveCorrection && _archiveCorrectionSection == section;



    internal void ClearArchiveCorrectionState()
    {
        if (_archiveCorrectionSection == ArchiveCorrectionSection.ProgressPayment)
            RestoreLiveProgressEditorSelectorContext();

        _editingArchiveSourcePath = null;
        _editingArchiveSnapshot = null;
        _archiveCorrectionSection = ArchiveCorrectionSection.None;
        _suppressArchiveDirtyTracking = false;
        ClearLiveHistoryCorrectionContext();
        ResetEditorUiToCreateMode();
    }



    internal void CorrectCurrentProgressButton_Click(object sender, RoutedEventArgs e)
    {
        var item = GetLastCalculatedProgress();
        if (item is null)
        {
            NightMessageBox.Show("Düzeltilecek hakediş bulunamadı.", "TEHYS", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        BeginHistoryOrArchiveCorrection(item);
    }



    internal void EditProgressWithTarget(ProgressPaymentHistoryData item)
    {
        var target = AskHistoryEditTarget(item);
        if (!target.HasValue)
        {
            ClearArchiveCorrectionState();
            return;
        }

        var selection = ProgressCorrectionTargetService.Select(target.Value, item);
        switch (selection.Target)
        {
            case ProgressCorrectionTarget.Tender:
                BeginContractHistoryEdit(item);
                break;
            case ProgressCorrectionTarget.Contractor:
                BeginContractorHistoryEdit(item);
                break;
            case ProgressCorrectionTarget.Route:
                BeginRouteHistoryEdit(item);
                break;
            case ProgressCorrectionTarget.ProgressPayment:
                BeginProgressHistoryEdit(item);
                break;
            case ProgressCorrectionTarget.Cancel:
                ClearArchiveCorrectionState();
                break;
        }
    }

    private CorrectionPreviewWorkflow CreatePreview()=>new(
        new CorrectionPreviewContext(_editingArchiveSnapshot,_archiveCorrectionSection,GetLiveHistoryCorrectionTarget(),_historyCorrectionSection,
            _contracts.ToArray(),_contractors.ToArray(),_routes.ToArray(),_editingRoute,_calculationConstants,Capabilities.ReadEditingPeriods()),
        Capabilities.ReadInputs());
}
