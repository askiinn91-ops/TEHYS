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
internal sealed class PaymentController
{
    internal void EditTotalPaymentAdjustment()
    {
        MultiRoutePaymentGrid.CommitEdit(System.Windows.Controls.DataGridEditingUnit.Cell, true);
        MultiRoutePaymentGrid.CommitEdit(System.Windows.Controls.DataGridEditingUnit.Row, true);
        var rows = _multiRoutePaymentRows.OrderBy(row => row.RouteKey).ToArray();
        if (rows.Length == 0 || rows.Any(row => row.Preview is null)) return;
        var previews = rows.Select(row => row.Preview!).ToArray();
        var current = -rows.Sum(row => row.ManualDeductions?.BatchAdjustment ?? 0m);
        var dialog = new TotalPaymentAdjustmentWindow(previews.Sum(p => p.NetPayable), current) { Owner = View };
        if (dialog.ShowDialog() != true) return;
        foreach (var row in rows) row.SetBatchAdjustment(0m);
        rows[0].SetBatchAdjustment(-dialog.NetAdjustment);
        RefreshHybridUpdateButton();
        SyncHybridSelectedRowFields();
        RefreshHybridTotals();
    }

    internal void EditPaymentAdjustment(object sender)
    {
        if (sender is not Button { Tag: MultiRoutePaymentDraftRow row } || row.Preview is not { } calculation) return;
        var dialog = new PaymentAdjustmentWindow(row.RouteDisplayText, calculation, row.ManualDeductions) { Owner = View };
        if (dialog.ShowDialog() != true) return;
        row.SetManualDeductions(dialog.Result);
        RefreshHybridUpdateButton();
        SyncHybridSelectedRowFields();
        RefreshHybridTotals();
    }
    private readonly IPaymentView _view;
    private readonly IPaymentState _state;
    private readonly WorkspaceNotifications _notifications;
    internal PaymentCapabilities Capabilities {private get;set;}=null!;
    internal PaymentController(IPaymentView view,IPaymentState state,WorkspaceNotifications notifications) {_view=view;_state=state;_notifications=notifications;}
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
    private System.Windows.Controls.TextBlock AdditionalGuaranteeResultTextBlock => _view.AdditionalGuaranteeResultTextBlock;
    private System.Windows.Controls.Button ArchiveCurrentProgressButton => _view.ArchiveCurrentProgressButton;
    private System.Windows.Controls.Button CalculateProgressButton => _view.CalculateProgressButton;
    private System.Windows.Controls.TextBlock CalculationStatusTextBlock => _view.CalculationStatusTextBlock;
    private System.Windows.Controls.TextBox CalculationTraceLiveTextBox => _view.CalculationTraceLiveTextBox;
    private System.Windows.Controls.Button CancelProgressEditButton => _view.CancelProgressEditButton;
    private System.Windows.Controls.TextBlock CombinedPriceDifferenceResultTextBlock => _view.CombinedPriceDifferenceResultTextBlock;
    private System.Windows.Controls.Button CorrectCurrentProgressButton => _view.CorrectCurrentProgressButton;
    private System.Windows.Controls.TextBlock DailyPriceLabel => _view.DailyPriceLabel;
    private System.Windows.Controls.TextBox DailyPriceTextBox => _view.DailyPriceTextBox;
    private System.Windows.Controls.TextBlock DeductionsResultTextBlock => _view.DeductionsResultTextBlock;
    private System.Windows.Controls.TextBlock DiscountLabel => _view.DiscountLabel;
    private System.Windows.Controls.TextBox DiscountTextBox => _view.DiscountTextBox;
    private System.Windows.Controls.TextBlock GrossResultTextBlock => _view.GrossResultTextBlock;
    private System.Windows.Controls.TextBlock GuaranteeRuleHintTextBlock => _view.GuaranteeRuleHintTextBlock;
    private System.Windows.Controls.TextBox GuideDailyPriceTextBox => _view.GuideDailyPriceTextBox;
    private System.Windows.Controls.TextBlock GuideDiscountLabel => _view.GuideDiscountLabel;
    private System.Windows.Controls.TextBox GuideDiscountTextBox => _view.GuideDiscountTextBox;
    private System.Windows.Controls.TextBlock GuidePriceDifferenceLabel => _view.GuidePriceDifferenceLabel;
    private System.Windows.Controls.TextBlock GuidePriceDifferenceResultTextBlock => _view.GuidePriceDifferenceResultTextBlock;
    private System.Windows.Controls.TextBox GuidePriceDifferenceTextBox => _view.GuidePriceDifferenceTextBox;
    private System.Windows.Controls.TextBlock GuideServiceAmountResultTextBlock => _view.GuideServiceAmountResultTextBlock;
    private System.Windows.Controls.TextBox GuideWorkDaysTextBox => _view.GuideWorkDaysTextBox;
    private System.Windows.Controls.ComboBox HybridColumnView => _view.HybridColumnView;
    private System.Windows.Controls.TextBlock HybridSelectionSummaryTextBlock => _view.HybridSelectionSummaryTextBlock;
    private System.Windows.Controls.TextBlock InspectionPenaltyLabel => _view.InspectionPenaltyLabel;
    private System.Windows.Controls.TextBlock InspectionPenaltyResultTextBlock => _view.InspectionPenaltyResultTextBlock;
    private System.Windows.Controls.TextBox InspectionPenaltyTextBox => _view.InspectionPenaltyTextBox;
    private System.Windows.Controls.TextBlock ManualAdditionalGuaranteeLabel => _view.ManualAdditionalGuaranteeLabel;
    private System.Windows.Controls.TextBox ManualAdditionalGuaranteeTextBox => _view.ManualAdditionalGuaranteeTextBox;
    private System.Windows.Controls.CheckBox MinimumWageSupportEnabledCheckBox => _view.MinimumWageSupportEnabledCheckBox;
    private System.Windows.Controls.TextBlock MinimumWageSupportLabel => _view.MinimumWageSupportLabel;
    private System.Windows.Controls.TextBlock MinimumWageSupportResultTextBlock => _view.MinimumWageSupportResultTextBlock;
    private System.Windows.Controls.TextBox MinimumWageSupportTextBox => _view.MinimumWageSupportTextBox;
    private System.Windows.Controls.Border MultiRouteEntryBorder => _view.MultiRouteEntryBorder;
    private System.Windows.Controls.DataGrid MultiRoutePaymentGrid => _view.MultiRoutePaymentGrid;
    private System.Windows.Controls.TextBlock NetControlResultTextBlock => _view.NetControlResultTextBlock;
    private System.Windows.Controls.TextBlock NetResultTextBlock => _view.NetResultTextBlock;
    private System.Windows.Controls.TextBlock PriceDifferenceLabel => _view.PriceDifferenceLabel;
    private System.Windows.Controls.TextBox PriceDifferenceTextBox => _view.PriceDifferenceTextBox;
    private System.Windows.Controls.TextBlock ProgressCalculationSummaryTextBlock => _view.ProgressCalculationSummaryTextBlock;
    private System.Windows.Controls.ComboBox ProgressContractorComboBox => _view.ProgressContractorComboBox;
    private System.Windows.Controls.TextBlock ProgressContractorTextBlock => _view.ProgressContractorTextBlock;
    private System.Windows.Controls.TextBlock ProgressEditorTitleTextBlock => _view.ProgressEditorTitleTextBlock;
    private System.Windows.Controls.TextBlock ProgressGuideDailyPriceLabel => _view.ProgressGuideDailyPriceLabel;
    private System.Windows.Controls.TextBlock ProgressGuideWorkDaysLabel => _view.ProgressGuideWorkDaysLabel;
    private System.Windows.Controls.TextBlock ProgressNetSummaryTextBlock => _view.ProgressNetSummaryTextBlock;
    private System.Windows.Controls.TextBox ProgressNumberTextBox => _view.ProgressNumberTextBox;
    private System.Windows.Controls.ComboBox ProgressPeriodMonthComboBox => _view.ProgressPeriodMonthComboBox;
    private System.Windows.Controls.ListBox ProgressRouteComboBox => _view.ProgressRouteComboBox;
    private System.Windows.Controls.TextBlock ProgressRouteRelationTextBlock => _view.ProgressRouteRelationTextBlock;
    private System.Windows.Controls.ComboBox ProgressTenderListBox => _view.ProgressTenderListBox;
    private System.Windows.Controls.Border ProgressValidationBanner => _view.ProgressValidationBanner;
    private System.Windows.Controls.TextBlock ProgressValidationMessageTextBlock => _view.ProgressValidationMessageTextBlock;
    private System.Windows.Controls.TextBlock ProgressWorkDaysCardTextBlock => _view.ProgressWorkDaysCardTextBlock;
    private System.Windows.Controls.TextBlock ProgressWorkDaysSummaryTextBlock => _view.ProgressWorkDaysSummaryTextBlock;
    private System.Windows.Controls.TextBox RouteDailyPriceTextBox => _view.RouteDailyPriceTextBox;
    private System.Windows.Controls.TextBox RouteGuideDailyPriceTextBox => _view.RouteGuideDailyPriceTextBox;
    private System.Windows.Controls.TextBox RouteNameTextBox => _view.RouteNameTextBox;
    private System.Windows.Controls.TextBlock ServiceAmountResultTextBlock => _view.ServiceAmountResultTextBlock;
    private System.Windows.Controls.Grid SinglePaymentFieldsGrid => _view.SinglePaymentFieldsGrid;
    private System.Windows.Controls.TextBlock SocialSecurityDebtLabel => _view.SocialSecurityDebtLabel;
    private System.Windows.Controls.TextBlock SocialSecurityDebtResultTextBlock => _view.SocialSecurityDebtResultTextBlock;
    private System.Windows.Controls.TextBox SocialSecurityDebtTextBox => _view.SocialSecurityDebtTextBox;
    private System.Windows.Controls.TextBlock StampTaxResultTextBlock => _view.StampTaxResultTextBlock;
    private System.Windows.Controls.TextBlock TaxDebtLabel => _view.TaxDebtLabel;
    private System.Windows.Controls.TextBlock TaxDebtResultTextBlock => _view.TaxDebtResultTextBlock;
    private System.Windows.Controls.TextBox TaxDebtTextBox => _view.TaxDebtTextBox;
    private System.Windows.Controls.TextBlock TotalAmountResultTextBlock => _view.TotalAmountResultTextBlock;
    private System.Windows.Controls.TextBlock TransportPriceDifferenceResultTextBlock => _view.TransportPriceDifferenceResultTextBlock;
    private System.Windows.Controls.Button UpdateHybridRoutesButton => _view.UpdateHybridRoutesButton;
    private System.Windows.Controls.TextBlock VatResultTextBlock => _view.VatResultTextBlock;
    private System.Windows.Controls.TextBlock WithholdingResultTextBlock => _view.WithholdingResultTextBlock;
    private System.Windows.Controls.TextBlock WorkDaysLabel => _view.WorkDaysLabel;
    private System.Windows.Controls.TextBox WorkDaysTextBox => _view.WorkDaysTextBox;
    private bool IsArchiveEditing {get=>_state.IsArchiveEditing;}
    private PaymentWorkspaceViewModel<MultiRoutePaymentDraftRow> PaymentWorkspace {get=>_state.PaymentWorkspace;}
    private ApplicationSession<RouteDraft, ContractorDraft> Session {get=>_state.Session;}
    private ArchiveCorrectionSection _archiveCorrectionSection {get=>_state._archiveCorrectionSection;set=>_state._archiveCorrectionSection=value;}
    private ProgressPaymentCalculationConstants _calculationConstants {get=>_state._calculationConstants;set=>_state._calculationConstants=value;}
    private ObservableCollection<ContractorDraft> _contractors {get=>_state._contractors;}
    private ObservableCollection<ContractDraftData> _contracts {get=>_state._contracts;}
    private ProgressPaymentArchive? _editingArchiveSnapshot {get=>_state._editingArchiveSnapshot;set=>_state._editingArchiveSnapshot=value;}
    private Guid? _editingHistoryId {get=>_state._editingHistoryId;set=>_state._editingHistoryId=value;}
    private RouteDraft? _editingRoute {get=>_state._editingRoute;set=>_state._editingRoute=value;}
    private HistoryCorrectionSection _historyCorrectionSection {get=>_state._historyCorrectionSection;set=>_state._historyCorrectionSection=value;}
    private Guid? _historyCorrectionTargetId {get=>_state._historyCorrectionTargetId;set=>_state._historyCorrectionTargetId=value;}
    private TransportationProgramType? _historyOperationProgram {get=>_state._historyOperationProgram;set=>_state._historyOperationProgram=value;}
    private Guid? _lastCalculatedHistoryId {get=>_state._lastCalculatedHistoryId;set=>_state._lastCalculatedHistoryId=value;}
    private string? _lastProgressDefaultsRouteKey {get=>_state._lastProgressDefaultsRouteKey;set=>_state._lastProgressDefaultsRouteKey=value;}
    private string? _lastSelectedPaymentMonthKey {get=>_state._lastSelectedPaymentMonthKey;set=>_state._lastSelectedPaymentMonthKey=value;}
    private RouteDraftCache<MultiRoutePaymentDraftRow> _multiRouteDraftCache {get=>_state._multiRouteDraftCache;}
    private ObservableCollection<MultiRoutePaymentDraftRow> _multiRoutePaymentRows {get=>_state._multiRoutePaymentRows;}
    private Guid? _periodEditingId {get=>_state._periodEditingId;set=>_state._periodEditingId=value;}
    private ProgressPaymentInput? _periodEditingInput {get=>_state._periodEditingInput;set=>_state._periodEditingInput=value;}
    private ObservableCollection<ProgressPaymentHistoryData> _progressHistory {get=>_state._progressHistory;}
    private ObservableCollection<RouteDraft> _routes {get=>_state._routes;}
    private List<HybridPaymentDraftData> _savedHybridPaymentDrafts {get=>_state._savedHybridPaymentDrafts;set=>_state._savedHybridPaymentDrafts=value;}
    private bool _suppressArchiveDirtyTracking {get=>_state._suppressArchiveDirtyTracking;set=>_state._suppressArchiveDirtyTracking=value;}
    private bool _suppressMinimumWageSupportToggle {get=>_state._suppressMinimumWageSupportToggle;set=>_state._suppressMinimumWageSupportToggle=value;}
    private bool _suppressSelectionEvents {get=>_state._suppressSelectionEvents;set=>_state._suppressSelectionEvents=value;}
    private IReadOnlyList<ProgressPaymentHistoryData> BuildRoutePropagation(RouteDraft oldRoute, RouteDraft updatedRoute) => Capabilities.BuildRoutePropagation(oldRoute, updatedRoute);
    private ProgressPaymentHistoryData? ChooseHistoryMember(object? tag) => Capabilities.ChooseHistoryMember(tag);
    private void ClearArchiveCorrectionState() => Capabilities.ClearArchiveCorrectionState();
    private void ClearLiveHistoryCorrectionContext() => Capabilities.ClearLiveHistoryCorrectionContext();
    private bool ConfirmLiveHistoryCorrection(string sectionName, ProgressPaymentHistoryData? proposedPayment = null) => Capabilities.ConfirmLiveHistoryCorrection(sectionName, proposedPayment);
    private ContractDraftData? FindContract(

        string? tenderNumber,

        string? contractNumber,

        TransportationProgramType? programType = null) => Capabilities.FindContract(tenderNumber, contractNumber, programType);
    private ContractorDraft? FindContractor(

        string taxOrIdentityNumber,

        TransportationProgramType? programType = null) => Capabilities.FindContractor(taxOrIdentityNumber, programType);
    private ProgressPaymentHistoryData? GetSelectedProgressLatestPayment() => Capabilities.GetSelectedProgressLatestPayment();
    private TransportationProgramType GetSelectedTransportationProgramType() => Capabilities.GetSelectedTransportationProgramType();
    private bool IsArchiveCorrectionFor(ArchiveCorrectionSection section) => Capabilities.IsArchiveCorrectionFor(section);
    private bool IsOperationPayment(ProgressPaymentHistoryData p, Guid id) => Capabilities.IsOperationPayment(p, id);
    private bool IsRouteForContract(RouteDraft route, ContractDraftData contract) => Capabilities.IsRouteForContract(route, contract);
    private bool IsVatExemptForCurrentFirm(ContractDraftData? contract) => Capabilities.IsVatExemptForCurrentFirm(contract);
    private void NavigateToArchives() => Capabilities.NavigateToArchives();
    private void ReconcileSavedHybridSources() => Capabilities.ReconcileSavedHybridSources();
    private bool SaveArchiveCorrectionSnapshot(ProgressPaymentArchive updatedArchive, string sectionName) => Capabilities.SaveArchiveCorrectionSnapshot(updatedArchive, sectionName);
    private bool SavePersistedData(bool showErrorDialog = true) => Capabilities.SavePersistedData(showErrorDialog);
    private void SetLiveHistoryCorrectionContext(Guid targetId, HistoryCorrectionSection section) => Capabilities.SetLiveHistoryCorrectionContext(targetId, section);
    private void UpdateArchiveView() => Capabilities.UpdateArchiveView();
    private void UpdateOfficialTemplateLabels(TransportationProgramType programType) => Capabilities.UpdateOfficialTemplateLabels(programType);
    private void UpdateOutputRoutesForContract(ContractDraftData? contract) => Capabilities.UpdateOutputRoutesForContract(contract);

    internal void TemporaryCalculationTraceButton_Click(object sender, RoutedEventArgs e)
    {
        NavigateTo("Trace");
    }



    internal void ConfigureLiveCalculationTrace()
    {
        foreach (var textBox in new TextBox[]
        {
            WorkDaysTextBox, DailyPriceTextBox, GuideWorkDaysTextBox, GuideDailyPriceTextBox,
            DiscountTextBox, GuideDiscountTextBox, PriceDifferenceTextBox, GuidePriceDifferenceTextBox,
            TaxDebtTextBox, SocialSecurityDebtTextBox, MinimumWageSupportTextBox, InspectionPenaltyTextBox,
            ProgressNumberTextBox
        })
            textBox.TextChanged += (_, _) => RefreshCalculationTraceLive();

        ProgressTenderListBox.SelectionChanged += (_, _) => RefreshCalculationTraceLive();
        ProgressRouteComboBox.SelectionChanged += (_, _) => RefreshCalculationTraceLive();
        ProgressPeriodMonthComboBox.SelectionChanged += (_, _) => RefreshCalculationTraceLive();
        Capabilities.ObserveDefinitionTraceChanges(RefreshCalculationTraceLive);
        MinimumWageSupportEnabledCheckBox.Checked += (_, _) => RefreshCalculationTraceLive();
        MinimumWageSupportEnabledCheckBox.Unchecked += (_, _) => RefreshCalculationTraceLive();
        MultiRoutePaymentGrid.CellEditEnding += (_, _) =>
            Dispatcher.BeginInvoke(new Action(RefreshCalculationTraceLive));
        MultiRoutePaymentGrid.RowEditEnding += (_, _) =>
            Dispatcher.BeginInvoke(new Action(RefreshCalculationTraceLive));

        RefreshCalculationTraceLive();
    }



    internal void RefreshCalculationTraceLive()
    {
        if (CalculationTraceLiveTextBox is null)
            return;

        if (!IsArchiveEditing && !_editingHistoryId.HasValue && _multiRoutePaymentRows.Count > 0 &&
            MultiRouteEntryBorder.Visibility == Visibility.Visible)
        {
            RefreshHybridCalculationTrace();
            return;
        }

        var culture = CultureInfo.CurrentCulture;
        string N(decimal value) => value.ToString("N4", culture);
        string M(decimal value) => value.ToString("N2", culture);
        string Raw(TextBox box) => string.IsNullOrWhiteSpace(box.Text) ? "(boÅŸ)" : box.Text.Trim();
        var issues = new List<string>();

        var selectedContract = IsArchiveCorrectionFor(ArchiveCorrectionSection.ProgressPayment) &&
                               _editingArchiveSnapshot is not null
            ? _editingArchiveSnapshot.Contract
            : ProgressTenderListBox.SelectedItem as ContractDraftData;
        var selectedProgram = selectedContract?.ProgramType;
        var hasGuide = selectedContract is not null && HasGuideStaff(selectedContract.ProgramType);
        var selectedTraceRoute = ProgressRouteComboBox.SelectedItem as RouteDraft;
        var selectedRouteName = selectedTraceRoute?.Name ?? "SeÃ§ilmedi";
        var selectedRouteAmount = selectedTraceRoute?.ContractAmount ?? _editingArchiveSnapshot?.ProgressPayment.Input.ContractAmount ?? selectedContract?.ContractAmount ?? 0m;

        if (selectedContract is null)
            issues.Add("Ã–nce ihale/program seÃ§in.");

        if (!TryParseWorkDays(WorkDaysTextBox.Text, out var g) || g < 0m)
        {
            g = 0m;
            issues.Add("TaÅŸÄ±ma iÅŸ gÃ¼nÃ¼ eksik veya geÃ§ersiz.");
        }

        if (!TryParseRequiredMoney(DailyPriceTextBox.Text, out var h) || h < 0m)
        {
            h = 0m;
            issues.Add("TaÅŸÄ±ma gÃ¼nlÃ¼k fiyatÄ± eksik veya geÃ§ersiz.");
        }

        if (!TryParseDecimalOrZero(PriceDifferenceTextBox.Text, out var i))
        {
            i = 0m;
            issues.Add("TaÅŸÄ±ma fiyat farkÄ± geÃ§ersiz.");
        }

        if (!TryParseDecimalOrZero(DiscountTextBox.Text, out var j) || j < 0m)
        {
            j = 0m;
            issues.Add("TaÅŸÄ±ma iskontosu geÃ§ersiz.");
        }

        decimal p = 0m, q = 0m, r = 0m, s = 0m;
        if (hasGuide)
        {
            if (!TryParseWorkDays(GuideWorkDaysTextBox.Text, out p) || p < 0m)
            {
                p = 0m;
                issues.Add("Rehber iÅŸ gÃ¼nÃ¼ eksik veya geÃ§ersiz.");
            }
            if (!TryParseRequiredMoney(GuideDailyPriceTextBox.Text, out q) || q < 0m)
            {
                q = 0m;
                issues.Add("Rehber gÃ¼nlÃ¼k fiyatÄ± eksik veya geÃ§ersiz.");
            }
            if (!TryParseDecimalOrZero(GuidePriceDifferenceTextBox.Text, out r))
            {
                r = 0m;
                issues.Add("Rehber fiyat farkÄ± geÃ§ersiz.");
            }
            if (!TryParseDecimalOrZero(GuideDiscountTextBox.Text, out s) || s < 0m)
            {
                s = 0m;
                issues.Add("Rehber iskontosu geÃ§ersiz.");
            }
        }

        decimal taxDebt = 0m, socialSecurityDebt = 0m, minimumWageSupport = 0m, inspectionPenalty = 0m;
        if (!TryParseDecimalOrZero(TaxDebtTextBox.Text, out taxDebt) || taxDebt < 0m)
        {
            taxDebt = 0m;
            issues.Add("Vergi borcu geÃ§ersiz.");
        }
        if (!TryParseDecimalOrZero(SocialSecurityDebtTextBox.Text, out socialSecurityDebt) || socialSecurityDebt < 0m)
        {
            socialSecurityDebt = 0m;
            issues.Add("SGK borcu geÃ§ersiz.");
        }
        if (!TryParseDecimalOrZero(MinimumWageSupportTextBox.Text, out minimumWageSupport) || minimumWageSupport < 0m)
        {
            minimumWageSupport = 0m;
            issues.Add("Asgari Ã¼cret desteÄŸi geÃ§ersiz.");
        }
        if (!TryParseDecimalOrZero(InspectionPenaltyTextBox.Text, out inspectionPenalty) || inspectionPenalty < 0m)
        {
            inspectionPenalty = 0m;
            issues.Add("Denetim cezasÄ± geÃ§ersiz.");
        }


        var transportService = g * h;
        var transportNet = transportService + i - j;
        var guideService = p * q;
        var guideNet = guideService + r - s;
        var guaranteeRate = _calculationConstants.AdditionalGuaranteeRate;
        var specialGuarantee = i * guaranteeRate + r * guaranteeRate;
        var guaranteeDisplay = selectedProgram == TransportationProgramType.BasicOrSecondary
            ? "I Ã— " + (guaranteeRate * 100m).ToString("0.##", culture) + "% = " + M(i * guaranteeRate) + " TL"
            : selectedProgram == TransportationProgramType.SpecialEducation
                ? "(I Ã— " + (guaranteeRate * 100m).ToString("0.##", culture) + "%) + (R Ã— "
                  + (guaranteeRate * 100m).ToString("0.##", culture) + "%) = "
                  + M(specialGuarantee) + " TL"
                : "Program seÃ§ilince hesaplanÄ±r.";

        var lines = new List<string>
        {
            "TEHYS â€” CANLI HESAP DÃ–KÃœMÃœ",
            "Son gÃ¼ncelleme: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss", culture),
            "Program: " + (selectedProgram.HasValue ? ProgramLabel(selectedProgram) : "SeÃ§ilmedi"),
            "Ä°hale: " + (selectedContract?.TenderNumber ?? "SeÃ§ilmedi"),
            "Hat: " + selectedRouteName,
            "DÃ¶nem: " + ((ProgressPeriodMonthComboBox.SelectedItem as ProgressPaymentMonthOption)?.PeriodDate.ToString("MMMM yyyy", culture) ?? "SeÃ§ilmedi"),
            "KDV muafiyeti: " + (IsVatExemptForCurrentFirm(selectedContract) ? "Evet" : "HayÄ±r"),
            "Girdi durumu: " + (issues.Count == 0 ? "Ã–n hesaplamaya uygun" : "HESAPLAMA BEKLEMEDE â€” eski sonuÃ§ gÃ¶sterilmiyor"),
            ""
        };

        lines.AddRange(new[]
        {
            "1) GÄ°RDÄ°LER (ham metin korunur)",
            "G â€” TaÅŸÄ±ma iÅŸ gÃ¼nÃ¼: " + Raw(WorkDaysTextBox),
            "H â€” TaÅŸÄ±ma gÃ¼nlÃ¼k fiyat: " + Raw(DailyPriceTextBox) + " TL",
            "I â€” TaÅŸÄ±ma fiyat farkÄ±: " + Raw(PriceDifferenceTextBox) + " TL",
            "J â€” TaÅŸÄ±ma iskontosu: " + Raw(DiscountTextBox) + " TL",
            "P â€” Rehber iÅŸ gÃ¼nÃ¼: " + (hasGuide ? Raw(GuideWorkDaysTextBox) : "Bu programda kullanÄ±lmÄ±yor"),
            "Q â€” Rehber gÃ¼nlÃ¼k fiyat: " + (hasGuide ? Raw(GuideDailyPriceTextBox) + " TL" : "Bu programda kullanÄ±lmÄ±yor"),
            "R â€” Rehber fiyat farkÄ±: " + (hasGuide ? Raw(GuidePriceDifferenceTextBox) + " TL" : "Bu programda kullanÄ±lmÄ±yor"),
            "S â€” Rehber iskontosu: " + (hasGuide ? Raw(GuideDiscountTextBox) + " TL" : "Bu programda kullanÄ±lmÄ±yor"),
            "Vergi borcu: " + Raw(TaxDebtTextBox) + " TL",
            "SGK borcu: " + Raw(SocialSecurityDebtTextBox) + " TL",
            "Asgari Ã¼cret desteÄŸi (etkin): " + M(minimumWageSupport) + " TL",
            "Denetim cezasÄ±: " + Raw(InspectionPenaltyTextBox) + " TL",
            "SÃ¶zleÅŸme bedeli: " + M(selectedRouteAmount) + " TL",
            "Ek kesin teminat: " + guaranteeDisplay,
            "",
            "2) EXCEL KAYNAK EÅLEÅMESÄ° (sayfa, hÃ¼cre, sÃ¼tun baÅŸlÄ±ÄŸÄ± ve birebir formÃ¼l)",
            selectedProgram == TransportationProgramType.BasicOrSecondary
                ? "Kaynak: Hesaplama Bilgileri!T4 | BaÅŸlÄ±k: Ek Kesin Teminat | Excel formÃ¼lÃ¼: =I4*6/100 | OEHS: I (TaÅŸÄ±ma fiyat farkÄ±) Ã— %6"
                : selectedProgram == TransportationProgramType.SpecialEducation
                    ? "Kaynak: Hesaplama!AC4 | BaÅŸlÄ±k: Ek Kesin Teminat | Excel formÃ¼lÃ¼: =(I4*6/100)+(R4*6/100) | OEHS: (I taÅŸÄ±ma fiyat farkÄ± Ã— %6) + (R rehber fiyat farkÄ± Ã— %6)"
                    : "Kaynak hÃ¼cre/formÃ¼l eÅŸlemesi iÃ§in Ã¶nce program seÃ§in.",
            selectedProgram == TransportationProgramType.SpecialEducation
                ? "Ek kaynak: Hesaplama!K4 | Excel formÃ¼lÃ¼: =(G4*H4)+I4-J4"
                : selectedProgram == TransportationProgramType.BasicOrSecondary
                    ? "Temel EÄŸitim taÅŸÄ±ma neti iÃ§in hÃ¼cre/formÃ¼l eÅŸlemesi kaynak Ã§alÄ±ÅŸma kitabÄ±yla birebir doÄŸrulanmayÄ± bekliyor; doÄŸrulanmamÄ±ÅŸ K4 eÅŸlemesi gÃ¶sterilmez."
                    : "TaÅŸÄ±ma net tutarÄ± kaynak hÃ¼cresi: program seÃ§imi bekleniyor.",
            selectedProgram == TransportationProgramType.SpecialEducation
                ? "Ek kaynak: Hesaplama!T4 | BaÅŸlÄ±k: Rehber net tutarÄ± | Excel formÃ¼lÃ¼: =(P4*Q4)+R4-S4"
                : "Rehber satÄ±rÄ± bu programda kaynak formÃ¼lÃ¼ne gÃ¶re kullanÄ±lmaz.",
            selectedProgram == TransportationProgramType.BasicOrSecondary
                ? "Ek kaynak: Hesaplama Bilgileri!U4 | BaÅŸlÄ±k: Damga Vergisi | Excel formÃ¼lÃ¼: =K4*9.48/1000 (rapor sayfasÄ±ndaki farklÄ± matrah davranÄ±ÅŸÄ±yla karÄ±ÅŸtÄ±rmayÄ±n)"
                : selectedProgram == TransportationProgramType.SpecialEducation
                    ? "Ek kaynak: Hesaplama!AD4 | BaÅŸlÄ±k: Damga Vergisi | Excel formÃ¼lÃ¼: =(K4*9.48/1000)+(T4*9.48/1000)"
                    : "Damga vergisi kaynak hÃ¼cresi: program seÃ§imi bekleniyor.",
            "Not: Kaynak baÅŸlÄ±klarÄ±/formÃ¼lleri XLSM statik incelemesinden alÄ±nmÄ±ÅŸtÄ±r; Excel masaÃ¼stÃ¼/VBA yeniden hesaplamasÄ± yerine geÃ§mez.",
            "",
            "3) OEHS CANLI FORMÃœL VE ARA DEÄERLER",
            "K â€” TaÅŸÄ±ma neti = G Ã— H + I âˆ’ J = " + (issues.Count == 0
                ? N(g) + " Ã— " + N(h) + " + " + N(i) + " âˆ’ " + N(j) + " = " + M(transportNet) + " TL"
                : "Hesap bekliyor (eksik/geÃ§ersiz giriÅŸ)"),
            hasGuide
                ? "T â€” Rehber neti = P Ã— Q + R âˆ’ S = " + (issues.Count == 0
                    ? N(p) + " Ã— " + N(q) + " + " + N(r) + " âˆ’ " + N(s) + " = " + M(guideNet) + " TL"
                    : "Hesap bekliyor (eksik/geÃ§ersiz giriÅŸ)")
                : selectedProgram == TransportationProgramType.BasicOrSecondary
                    ? "T â€” Rehber neti = Bu programda rehber kalemi yok; 0,00 TL"
                    : "T â€” Rehber neti = Program seÃ§imi bekleniyor",
            "AC â€” Ek kesin teminat = " + (issues.Count == 0 ? guaranteeDisplay : "Hesap bekliyor (eksik/geÃ§ersiz giriÅŸ)"),
            "AD â€” Damga vergisi matrahÄ±: " + (selectedProgram == TransportationProgramType.BasicOrSecondary
                ? "Kaynak Excel U sÃ¼tunu formÃ¼lÃ¼; kaynak hÃ¼creler esas alÄ±nÄ±r"
                : "K Ã— damga vergisi oranÄ± + T Ã— damga vergisi oranÄ±"),
            ""
        });

        if (issues.Count > 0)
        {
            lines.Add("4) EKSÄ°K / GEÃ‡ERSÄ°Z GÄ°RDÄ°LER");
            lines.AddRange(issues.Select(x => "â€¢ " + x));
            lines.Add("");
            lines.Add("Vergi, tevkifat, damga vergisi, toplam kesinti ve net Ã¶deme iÃ§in sonuÃ§ Ã¼retilmedi. Eksik alanlar tamamlandÄ±ÄŸÄ±nda bu iz kendiliÄŸinden yenilenir.");
        }
        else if (selectedContract is not null)
        {
            try
            {
                var input = new ProgressPaymentInput(
                    g, h, j, i, selectedRouteAmount, IsVatExemptForCurrentFirm(selectedContract),
                    taxDebt, socialSecurityDebt, minimumWageSupport, inspectionPenalty,
                    p, q, s, r, selectedContract.ProgramType);
                input = AttachEditingPeriods(input);
                var result = PaymentScreenModel.Calculate(input, _calculationConstants);
                var constants = result.AppliedConstants ?? _calculationConstants;
                var vatLabel = IsVatExemptForCurrentFirm(selectedContract) ? "KDV muaf" : "KDV dahil";
                var effectiveTransportVat = constants.TransportVatRate;
                var effectiveGuideVat = constants.GuideVatRate;
                var effectiveTransportWithholding = constants.TransportWithholdingShare;
                var effectiveGuideWithholding = constants.GuideWithholdingShare;

                lines.AddRange(new[]
                {
                    "TaÅŸÄ±ma hizmet tutarÄ± = G Ã— H = " + M(result.ServiceAmount) + " TL",
                    "TaÅŸÄ±ma fiyat farkÄ± neti = I âˆ’ J = " + M(result.PriceDifferenceExcludingVat) + " TL",
                    "K â€” TaÅŸÄ±ma neti = hizmet tutarÄ± + fiyat farkÄ± neti = " + M(result.TransportNetAmount) + " TL",
                    "TaÅŸÄ±ma KDV (L) = IF(KDV muaf, 0, K Ã— " + (effectiveTransportVat * 100m).ToString("0.##", culture) + "%) = " + M(result.TransportVat) + " TL",
                    "TaÅŸÄ±ma tevkifat (M) = IF(KDV muaf, 0, L Ã— " + (effectiveTransportWithholding * 100m).ToString("0.##", culture) + "%) = " + M(result.TransportWithholding) + " TL",
                    "TaÅŸÄ±ma fatura ara toplamÄ± (N) = K + M = " + M(result.TransportNetAmount + result.TransportWithholding) + " TL",
                    "TaÅŸÄ±ma brÃ¼t (O) = K + L = " + M(result.TransportGrossAmount) + " TL",
                    "Rehber hizmet tutarÄ± = P Ã— Q = " + M(result.GuideServiceAmount) + " TL",
                    "Rehber fiyat farkÄ± neti = R âˆ’ S = " + M(result.GuidePriceDifferenceExcludingVat) + " TL",
                    "T â€” Rehber neti = hizmet tutarÄ± + fiyat farkÄ± neti = " + M(result.GuideNetAmount) + " TL",
                    "Rehber KDV (U) = IF(KDV muaf, 0, T Ã— " + (effectiveGuideVat * 100m).ToString("0.##", culture) + "%) = " + M(result.GuideVat) + " TL",
                    "Rehber tevkifat (V) = IF(KDV muaf, 0, U Ã— " + (effectiveGuideWithholding * 100m).ToString("0.##", culture) + "%) = " + M(result.GuideWithholding) + " TL",
                    "Rehber fatura ara toplamÄ± (W) = T + V = " + M(result.GuideNetAmount + result.GuideWithholding) + " TL",
                    "Rehber brÃ¼t (X) = T + U = " + M(result.GuideGrossAmount) + " TL",
                    "Toplam iÅŸ tutarÄ± = K + T = " + M(result.TotalAmount) + " TL",
                    "Toplam KDV = L + U = " + M(result.Vat) + " TL",
                    "Toplam tevkifat = M + V = " + M(result.Withholding) + " TL",
                    "Fatura ara toplamÄ± = N + W = " + M(result.InvoiceAmountAfterWithholding) + " TL",
                    "AD â€” Damga vergisi = " + (selectedProgram == TransportationProgramType.BasicOrSecondary
                        ? "Kaynak Excel formÃ¼lÃ¼ = " + M(result.StampTax) + " TL"
                        : "(K Ã— oran) + (T Ã— oran) = " + M(result.StampTax) + " TL"),
                    "AE â€” Toplam kesintiler = tevkifat + vergi borcu + denetim cezasÄ± + SGK + asgari Ã¼cret desteÄŸi + AC + AD = " + M(result.TotalDeductions) + " TL",
                    "AF â€” BrÃ¼t toplam = O + X = " + M(result.GrossAmount) + " TL",
                    "AG â€” NET Ã–DEME = AF âˆ’ AE = " + M(result.GrossAmount) + " âˆ’ " + M(result.TotalDeductions) + " = " + M(result.NetPayable) + " TL",
                    "",
                    "4) AYRINTILI KESÄ°NTÄ° DÃ–KÃœMÃœ",
                    "TaÅŸÄ±ma tevkifatÄ±: " + M(result.TransportWithholding) + " TL",
                    "Rehber tevkifatÄ±: " + M(result.GuideWithholding) + " TL",
                    "Vergi borcu: " + M(result.Deductions.TaxDebt) + " TL",
                    "Denetim cezasÄ±: " + M(result.Deductions.InspectionPenalty) + " TL",
                    "SGK borcu: " + M(result.Deductions.SocialSecurityDebt) + " TL",
                    "Asgari Ã¼cret desteÄŸi: " + M(result.Deductions.MinimumWageSupport) + " TL",
                    "Ek kesin teminat: " + M(result.Deductions.AdditionalGuarantee) + " TL",
                    "Damga vergisi: " + M(result.Deductions.StampTax) + " TL",
                    "KDV durumu: " + vatLabel,
                    "",
                    "Not: TÃ¼m deÄŸerler aynÄ± hesaplayÄ±cÄ±dan anlÄ±k Ã¼retilir; Excel/VBA masaÃ¼stÃ¼ ve dÃ¶rt PDF ile birebir kabul testi ayrÄ±ca yapÄ±lmalÄ±dÄ±r."
                });
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                lines.Add("HESAPLAMA HATASI: " + ex.Message);
                lines.Add("Bu durumda sonuÃ§lar geÃ§erli kabul edilmez.");
            }
        }

        if (_multiRoutePaymentRows.Count > 0 && selectedContract is not null)
        {
            lines.Add("");
            lines.Add("5) Ã‡OKLU HAT â€” HER SATIRIN CANLI HESABI");
            foreach (var row in _multiRoutePaymentRows)
            {
                try
                {
                    var rowInput = new ProgressPaymentInput(
                        row.WorkDays, row.DailyPrice, row.DiscountAmount, row.PriceDifference,
                        _routes.FirstOrDefault(route => HybridRouteKey(route) == row.RouteKey)?.ContractAmount ?? selectedContract.ContractAmount, IsVatExemptForCurrentFirm(selectedContract),
                        row.TaxDebt, row.SocialSecurityDebt,
                        selectedProgram == TransportationProgramType.BasicOrSecondary && !row.MinimumWageSupportEnabled
                            ? 0m : row.MinimumWageSupport,
                        row.InspectionPenalty,
                        hasGuide ? row.GuideWorkDays : 0m,
                        hasGuide ? row.GuideDailyPrice : 0m,
                        hasGuide ? row.GuideDiscountAmount : 0m,
                        hasGuide ? row.GuidePriceDifference : 0m,
                        selectedContract.ProgramType);
                    var rowResult = PaymentScreenModel.Calculate(rowInput, _calculationConstants);
                    lines.Add("Hat " + row.RouteNumber + " â€” " + row.RouteName);
                    lines.Add("  K = GÃ—H+Iâˆ’J = " + M(rowResult.TransportNetAmount) + " TL");
                    lines.Add("  L â€” TaÅŸÄ±ma KDV = " + M(rowResult.TransportVat) + " TL");
                    lines.Add("  M â€” TaÅŸÄ±ma tevkifat = " + M(rowResult.TransportWithholding) + " TL");
                    lines.Add("  N â€” TaÅŸÄ±ma fatura ara toplamÄ± = " + M(rowResult.TransportNetAmount + rowResult.TransportWithholding) + " TL");
                    lines.Add("  O â€” TaÅŸÄ±ma brÃ¼t = " + M(rowResult.TransportGrossAmount) + " TL");
                    lines.Add("  T = PÃ—Q+Râˆ’S = " + M(rowResult.GuideNetAmount) + " TL");
                    lines.Add("  U â€” Rehber KDV = " + M(rowResult.GuideVat) + " TL");
                    lines.Add("  V â€” Rehber tevkifat = " + M(rowResult.GuideWithholding) + " TL");
                    lines.Add("  W â€” Rehber fatura ara toplamÄ± = " + M(rowResult.GuideNetAmount + rowResult.GuideWithholding) + " TL");
                    lines.Add("  X â€” Rehber brÃ¼t = " + M(rowResult.GuideGrossAmount) + " TL");
                    lines.Add("  AC â€” Ek kesin teminat = " + M(rowResult.AdditionalGuarantee) + " TL");
                    lines.Add("  AD â€” Damga vergisi = " + M(rowResult.StampTax) + " TL");
                    lines.Add("  AE â€” Toplam kesinti = " + M(rowResult.TotalDeductions) + " TL");
                    lines.Add("  AF â€” BrÃ¼t = " + M(rowResult.GrossAmount) + " TL");
                    lines.Add("  AG â€” Net Ã¶deme = " + M(rowResult.NetPayable) + " TL");
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    lines.Add("Hat " + row.RouteNumber + " â€” " + row.RouteName + ": HESAP HATASI â€” " + ex.Message);
                }
            }
        }

        CalculationTraceLiveTextBox.Text = string.Join(Environment.NewLine, lines);
    }



    internal void UpdateProgressProgramTypeFields(ContractDraftData? contract)
    {
        UpdateOfficialTemplateLabels(contract?.ProgramType ?? GetSelectedTransportationProgramType());
        var visible = contract is not null && HasGuideStaff(contract.ProgramType);
        var visibility = visible ? Visibility.Visible : Visibility.Collapsed;
        ProgressGuideWorkDaysLabel.Visibility = visibility;
        GuideWorkDaysTextBox.Visibility = visibility;
        ProgressGuideDailyPriceLabel.Visibility = visibility;
        GuideDailyPriceTextBox.Visibility = visibility;
        GuideDiscountLabel.Visibility = visibility;
        GuideDiscountTextBox.Visibility = visibility;
        GuidePriceDifferenceLabel.Visibility = visibility;
        GuidePriceDifferenceTextBox.Visibility = visibility;
        SetMinimumWageSupportInputMode(contract?.ProgramType);

        if (!visible)
        {
            GuideWorkDaysTextBox.Text = "0";
            GuideDailyPriceTextBox.Text = "0";
            GuideDiscountTextBox.Text = "0";
            GuidePriceDifferenceTextBox.Text = "0";
        }
    }



    internal void SetMinimumWageSupportInputMode(
        TransportationProgramType? programType,
        bool restoreSavedValue = false,
        decimal savedAmount = 0m)
    {
        var hasContract = programType.HasValue;
        var visibility = hasContract ? Visibility.Visible : Visibility.Collapsed;

        MinimumWageSupportLabel.Visibility = visibility;
        MinimumWageSupportTextBox.Visibility = visibility;
        MinimumWageSupportEnabledCheckBox.Visibility = Visibility.Collapsed;

        _suppressMinimumWageSupportToggle = true;
        try
        {
            MinimumWageSupportEnabledCheckBox.IsChecked = true;
            MinimumWageSupportTextBox.IsEnabled = hasContract;
            if(restoreSavedValue)MinimumWageSupportTextBox.Text=FormatCalculationInput(savedAmount);
        }
        finally
        {
            _suppressMinimumWageSupportToggle = false;
        }
    }



    internal void RestoreMinimumWageSupportInputState(
        TransportationProgramType programType,
        decimal savedAmount) =>
        SetMinimumWageSupportInputMode(programType, restoreSavedValue: true, savedAmount: savedAmount);



    internal void MinimumWageSupportEnabledCheckBox_Changed(object sender, RoutedEventArgs e)
    {
        if (!IsInitialized || _suppressMinimumWageSupportToggle)
            return;

        MinimumWageSupportTextBox.IsEnabled = MinimumWageSupportLabel.Visibility==Visibility.Visible;
    }



    internal void UpdateProgressCalculationDisplay(ProgressPaymentCalculation result, decimal workDays)
    {
        ServiceAmountResultTextBlock.Text = FormatMoney(result.ServiceAmount);
        GuideServiceAmountResultTextBlock.Text = FormatMoney(result.GuideServiceAmount);
        TransportPriceDifferenceResultTextBlock.Text = FormatMoney(result.PriceDifferenceExcludingVat);
        GuidePriceDifferenceResultTextBlock.Text = FormatMoney(result.GuidePriceDifferenceExcludingVat);
        CombinedPriceDifferenceResultTextBlock.Text = FormatMoney(result.CombinedPriceDifferenceExcludingVat);
        TotalAmountResultTextBlock.Text = FormatMoney(result.TotalAmount);
        VatResultTextBlock.Text = FormatMoney(result.Vat);
        DeductionsResultTextBlock.Text = FormatMoney(result.TotalDeductions);
        GrossResultTextBlock.Text = FormatMoney(result.GrossAmount);
        NetResultTextBlock.Text = FormatMoney(result.NetPayable);
        NetControlResultTextBlock.Text = FormatMoney(result.NetPayable);
        WithholdingResultTextBlock.Text = FormatMoney(result.Withholding);
        StampTaxResultTextBlock.Text = FormatMoney(result.StampTax);
        TaxDebtResultTextBlock.Text = FormatMoney(result.Deductions.TaxDebt);
        SocialSecurityDebtResultTextBlock.Text = FormatMoney(result.Deductions.SocialSecurityDebt);
        MinimumWageSupportResultTextBlock.Text = FormatMoney(result.Deductions.MinimumWageSupport);
        InspectionPenaltyResultTextBlock.Text = FormatMoney(result.Deductions.InspectionPenalty);
        AdditionalGuaranteeResultTextBlock.Text = FormatMoney(result.AdditionalGuarantee);
        ProgressWorkDaysSummaryTextBlock.Text = workDays.ToString(CultureInfo.CurrentCulture);

        ProgressNetSummaryTextBlock.Text = FormatMoney(result.NetPayable);
    }



    internal void RefreshViewsAfterHistoryCorrection()
    {
        var targetId = _historyCorrectionTargetId;
        _notifications.Publish(WorkspaceChange.PaymentCommitted);

        if (targetId is Guid id && _progressHistory.FirstOrDefault(x => IsOperationPayment(x, id)) is ProgressPaymentHistoryData item)
        {
            _lastCalculatedHistoryId = id;

            var contract = FindContract(item.TenderNumber, item.ContractNumber, item.Input.ProgramType);
            _suppressSelectionEvents = true;
            try
            {
                ProgressTenderListBox.SelectedItem = contract;
                ProgressRouteComboBox.ItemsSource = contract is null
                    ? Array.Empty<RouteDraft>()
                    : _routes.Where(x => IsRouteForContract(x, contract)).ToArray();
                ProgressRouteComboBox.SelectedItem = _routes.FirstOrDefault(x =>
                    string.Equals(x.TenderNumber, item.TenderNumber, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(x.ContractNumber, item.ContractNumber, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(x.RouteNumber, item.RouteNumber, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(
                        OehsIdentityService.NormalizeIdentity(x.ContractorTaxOrIdentityNumber),
                        OehsIdentityService.NormalizeIdentity(item.ContractorTaxOrIdentityNumber),
                        StringComparison.Ordinal));
            }
            finally
            {
                _suppressSelectionEvents = false;
            }

            ProgressContractorTextBlock.Text = item.ContractorName ?? "SeÃ§ilmedi";
            ProgressRouteRelationTextBlock.Text = $"Ä°hale: {item.TenderNumber} â€¢ Hat: {item.RouteNumber} â€” {item.RouteName}";
            WorkDaysTextBox.Text = item.Input.WorkDays.ToString(CultureInfo.CurrentCulture);
            DailyPriceTextBox.Text = FormatCalculationInput(item.Input.DailyPrice);
            GuideWorkDaysTextBox.Text = item.Input.GuideWorkDays.ToString(CultureInfo.CurrentCulture);
            GuideDailyPriceTextBox.Text = FormatCalculationInput(item.Input.GuideDailyPrice);
            DiscountTextBox.Text = FormatCalculationInput(item.Input.DiscountAmount);
            GuideDiscountTextBox.Text = FormatCalculationInput(item.Input.GuideDiscountAmount);
            PriceDifferenceTextBox.Text = FormatCalculationInput(item.Input.PriceDifference);
            GuidePriceDifferenceTextBox.Text = FormatCalculationInput(item.Input.GuidePriceDifference);
            TaxDebtTextBox.Text = FormatCalculationInput(item.Input.TaxDebt);
            SocialSecurityDebtTextBox.Text = FormatCalculationInput(item.Input.SocialSecurityDebt);
            MinimumWageSupportTextBox.Text = FormatCalculationInput(item.Input.MinimumWageSupport);
            RestoreMinimumWageSupportInputState(item.Input.ProgramType, item.Input.MinimumWageSupport);
            InspectionPenaltyTextBox.Text = FormatCalculationInput(item.Input.InspectionPenalty);
            ProgressNumberTextBox.Text = item.ProgressPaymentNumber?.ToString(CultureInfo.CurrentCulture) ?? string.Empty;
            SelectProgressPeriod(item.PeriodDate);
            UpdateProgressCalculationDisplay(item.Calculation, item.Input.WorkDays);
            ProgressCalculationSummaryTextBlock.Text = "TAMAM";
            SetProgressEditorMode(false);
        }

        ClearLiveHistoryCorrectionContext();
    }



    internal void SetProgressEditorMode(bool editing, bool archiveCorrection = false)
    {
        RefreshPeriodInputReadOnly();
        PaymentWorkspace.SetEditorMode(editing,archiveCorrection,GetLastCalculatedProgress() is not null);
        var state=PaymentWorkspace.Editor;
        CalculateProgressButton.Content=state.SubmitLabel;
        SinglePaymentFieldsGrid.Visibility=state.Editing?Visibility.Visible:Visibility.Collapsed;
        CancelProgressEditButton.Visibility=state.Editing?Visibility.Visible:Visibility.Collapsed;
        ArchiveCurrentProgressButton.Visibility=state.ShowSavedActions?Visibility.Visible:Visibility.Collapsed;
        CorrectCurrentProgressButton.Visibility=state.ShowSavedActions?Visibility.Visible:Visibility.Collapsed;
        ProgressEditorTitleTextBlock.Text=state.Title;
        ProgressTenderListBox.IsEnabled=state.CanChooseSource;
        ProgressRouteComboBox.IsEnabled=state.CanChooseSource;
        if (!editing && ProgressRouteComboBox.SelectedItems.Count > 0) UpdateMultiRouteDraftRows();
    }



    internal void LoadArchiveProgressEditorContext(ArchiveProgressEditorContext context)
    {
        var snapshotContractor = new ContractorDraft(
            context.Contractor.Name,
            OehsIdentityService.NormalizeIdentity(context.Contractor.TaxOrIdentityNumber),
            context.Contractor.Address,
            context.Contractor.Phone,
            context.Contractor.Email,
            context.Contractor.BankAccountNumber,
            context.Contractor.ContactPerson,
            context.Contractor.ProgramType,
            context.Contractor.VatExempt ?? false);
        var snapshotRoute = new RouteDraft(
            context.Route.RouteNumber,
            context.Route.Name,
            context.Route.DailyPrice,
            context.Route.GuideDailyPrice,
            context.Route.TransportWorkDays,
            context.Route.TenderNumber,
            OehsIdentityService.NormalizeIdentity(context.Route.ContractorTaxOrIdentityNumber),
            context.Contractor.Name,
            context.Route.ContractNumber,
            context.Contract.ProgramType,
            context.Route.ContractAmount ?? _editingArchiveSnapshot?.ProgressPayment.Input.ContractAmount,
            context.Route.ContractDate ?? _editingArchiveSnapshot?.ProgressPayment.ContractDate);

        _suppressSelectionEvents = true;
        try
        {
            _multiRoutePaymentRows.Clear();
            _multiRouteDraftCache.Clear();
            ProgressTenderListBox.ItemsSource = new[] { context.Contract };
            ProgressTenderListBox.SelectedItem = context.Contract;
            ProgressContractorComboBox.ItemsSource = new[] { snapshotContractor };
            ProgressContractorComboBox.SelectedItem = snapshotContractor;
            ProgressRouteComboBox.ItemsSource = new[] { snapshotRoute };
            ProgressRouteComboBox.SelectedItems.Clear();
            ProgressRouteComboBox.SelectedItem = snapshotRoute;
            UpdateProgressProgramTypeFields(context.Contract);
            UpdateProgressPeriodOptions(context.Contract, preserveSelection: false);
            SelectProgressPeriod(context.PeriodDate);
        }
        finally
        {
            _suppressSelectionEvents = false;
        }

        UpdateMultiRouteDraftRows();
    }



    internal void RestoreLiveProgressEditorSelectorContext()
    {
        _suppressSelectionEvents = true;
        try
        {
            ProgressTenderListBox.ItemsSource = _contracts;
            ProgressTenderListBox.SelectedItem = null;
            ProgressContractorComboBox.ItemsSource = Array.Empty<ContractorDraft>();
            ProgressContractorComboBox.SelectedItem = null;
            ProgressPeriodMonthComboBox.ItemsSource = Array.Empty<ProgressPaymentMonthOption>();
            ProgressPeriodMonthComboBox.SelectedItem = null;
            ProgressRouteComboBox.ItemsSource = Array.Empty<RouteDraft>();
            ProgressRouteComboBox.SelectedItems.Clear();
        }
        finally
        {
            _suppressSelectionEvents = false;
        }

        _multiRoutePaymentRows.Clear();
        _multiRouteDraftCache.Clear();
        _lastProgressDefaultsRouteKey = null;
        _lastSelectedPaymentMonthKey = null;
    }


    internal void ProgressRouteComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!IsInitialized || _suppressSelectionEvents)
            return;

        // Keep every selected route's own monthly draft when the selection changes.
        UpdateMultiRouteDraftRows();
        UpdateProgressRouteDefaults();
    }



    internal void UpdateMultiRouteDraftRows()
    {
        if (!IsInitialized) return;
        UpdateHybridRouteDraftRows();
    }



    internal void UpdateHybridRouteDraftRows()
    {
        if (!TryCommitHybridGrid()) return;
        var selectedRoutes = ProgressRouteComboBox.SelectedItems.OfType<RouteDraft>().ToArray();
        var showMultiRouteGrid = selectedRoutes.Length > 0 &&
                                 !_editingHistoryId.HasValue &&
                                 !IsArchiveEditing;
        if (!showMultiRouteGrid)
        {
            foreach (var row in _multiRoutePaymentRows)
                _multiRouteDraftCache[row.RouteKey] = row;
            _multiRoutePaymentRows.Clear();
            MultiRouteEntryBorder.Visibility = Visibility.Collapsed;
            RefreshHybridUpdateButton();
            SetGlobalMonetaryFieldsVisible(true);
            return;
        }

        // Cache all drafts for this unsaved payment form, not just currently
        // selected routes. The grid/output path below still uses selected routes only.
        foreach (var visibleRow in _multiRoutePaymentRows)
            _multiRouteDraftCache[visibleRow.RouteKey] = visibleRow;
        var existingRows = _multiRouteDraftCache;
        var nextRows = new List<MultiRoutePaymentDraftRow>();
        foreach (var route in selectedRoutes.OrderBy(x => x.RouteNumber, StringComparer.OrdinalIgnoreCase))
        {
            var routeKey = OehsIdentityService.BuildRouteKey(
                route.TenderNumber,
                route.RouteNumber,
                route.ContractorTaxOrIdentityNumber,
                route.ContractNumber,
                route.ProgramType);
            if (existingRows.TryGetValue(routeKey, out var existing))
            {
                ConfigureHybridRow(existing, route);
                nextRows.Add(existing);
                continue;
            }

            var hasGuide = HasGuideStaff(route.ProgramType);
            var row = new MultiRoutePaymentDraftRow
            {
                RouteKey = routeKey,
                RouteNumber = route.RouteNumber,
                RouteName = route.Name,
                MinimumWageSupportEnabled =
                    route.ProgramType != TransportationProgramType.BasicOrSecondary,
                // Work days are entered only in this period-specific hybrid row.
                WorkDays = 0m,
                DailyPrice = route.DailyPrice,
                GuideWorkDays = 0,
                GuideDailyPrice = hasGuide ? route.GuideDailyPrice : 0m
            };

            SuggestPeriodDailyPrices(row, route);
            RestoreSavedHybridInput(row);
            ConfigureHybridRow(row, route);
            row.AcceptChanges();
            _multiRouteDraftCache[routeKey] = row;
            nextRows.Add(row);
        }

        _multiRoutePaymentRows.Clear();
        foreach (var row in nextRows)
            _multiRoutePaymentRows.Add(row);

        MultiRouteEntryBorder.Visibility = Visibility.Visible;
        SetGlobalMonetaryFieldsVisible(false);
        ApplyHybridColumnView();
        RefreshHybridTotals();
        RefreshHybridUpdateButton();
        SyncHybridSelectedRowFields();
    }



    internal void SetGlobalMonetaryFieldsVisible(bool visible)
    {
        var visibility = visible ? Visibility.Visible : Visibility.Collapsed;
        var selectedProgram = (ProgressTenderListBox.SelectedItem as ContractDraftData)?.ProgramType;
        var showGuide = visible && selectedProgram.HasValue && HasGuideStaff(selectedProgram.Value);
        SinglePaymentFieldsGrid.Visibility = visible && (_editingHistoryId.HasValue || IsArchiveEditing)
            ? Visibility.Visible : Visibility.Collapsed;
        WorkDaysLabel.Visibility = visibility;
        WorkDaysTextBox.Visibility = visibility;
        DailyPriceLabel.Visibility = visibility;
        DailyPriceTextBox.Visibility = visibility;
        ProgressGuideWorkDaysLabel.Visibility = showGuide ? Visibility.Visible : Visibility.Collapsed;
        GuideWorkDaysTextBox.Visibility = showGuide ? Visibility.Visible : Visibility.Collapsed;
        ProgressGuideDailyPriceLabel.Visibility = showGuide ? Visibility.Visible : Visibility.Collapsed;
        GuideDailyPriceTextBox.Visibility = showGuide ? Visibility.Visible : Visibility.Collapsed;
        DiscountLabel.Visibility = visibility;
        DiscountTextBox.Visibility = visibility;
        PriceDifferenceLabel.Visibility = visibility;
        PriceDifferenceTextBox.Visibility = visibility;
        GuideDiscountLabel.Visibility = showGuide ? Visibility.Visible : Visibility.Collapsed;
        GuideDiscountTextBox.Visibility = showGuide ? Visibility.Visible : Visibility.Collapsed;
        GuidePriceDifferenceLabel.Visibility = showGuide ? Visibility.Visible : Visibility.Collapsed;
        GuidePriceDifferenceTextBox.Visibility = showGuide ? Visibility.Visible : Visibility.Collapsed;
        TaxDebtLabel.Visibility = visibility;
        TaxDebtTextBox.Visibility = visibility;
        SocialSecurityDebtLabel.Visibility = visibility;
        SocialSecurityDebtTextBox.Visibility = visibility;
        MinimumWageSupportLabel.Visibility = visibility;
        MinimumWageSupportTextBox.Visibility = visibility;
        MinimumWageSupportEnabledCheckBox.Visibility =
            visible && selectedProgram == TransportationProgramType.BasicOrSecondary
                ? Visibility.Visible
                : Visibility.Collapsed;

        var supportToggleColumn = MultiRoutePaymentGrid.Columns.FirstOrDefault(column =>
            string.Equals(column.Header?.ToString(), "Asgari Ãœcret DesteÄŸi Kullan", StringComparison.Ordinal));
        if (supportToggleColumn is not null)
        {
            supportToggleColumn.Visibility =
                !visible && selectedProgram == TransportationProgramType.BasicOrSecondary
                    ? Visibility.Visible
                    : Visibility.Collapsed;
        }

        InspectionPenaltyLabel.Visibility = visibility;
        InspectionPenaltyTextBox.Visibility = visibility;
    }



    internal void UpdateProgressRouteDefaults()
    {
        PaymentWorkspace.Selection.ContractKey=(ProgressTenderListBox.SelectedItem as ContractDraftData) is { } selected
            ? OehsIdentityService.BuildContractKey(selected.TenderNumber,selected.ContractNumber,selected.ProgramType):null;
        PaymentWorkspace.Selection.ContractorKey=(ProgressContractorComboBox.SelectedItem as ContractorDraft) is { } firm
            ? BuildContractorKey(firm):null;

        var selectedProgram = (ProgressTenderListBox.SelectedItem as ContractDraftData)?.ProgramType
            ?? TransportationProgramType.SpecialEducation;
        ManualAdditionalGuaranteeTextBox.IsEnabled = true;
        ManualAdditionalGuaranteeTextBox.Text = FormatMoney(0m);
        ManualAdditionalGuaranteeLabel.Text = "Ek Kesin Teminat (Hesaplanan)";
        GuaranteeRuleHintTextBlock.Text = selectedProgram == TransportationProgramType.BasicOrSecondary
            ? "Temel EÄŸitim/OrtaÃ¶ÄŸretim TaÅŸÄ±ma: kaynak Excel formÃ¼lÃ¼ = I Ã— %6"
            : "Ã–zel EÄŸitim TaÅŸÄ±ma: kaynak Excel formÃ¼lÃ¼ = (I Ã— %6) + (R Ã— %6)";
        var selectedRoutes = ProgressRouteComboBox.SelectedItems.OfType<RouteDraft>().ToArray();
        if (selectedRoutes.Length > 1)
        {
            var contract = ProgressTenderListBox.SelectedItem as ContractDraftData;
            var contractorNames = selectedRoutes
                .Select(x => x.ContractorName)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();
            ProgressContractorTextBlock.Text = contractorNames.Length == 1
                ? contractorNames[0]
                : contract?.ContractorName ?? "YÃ¼kleniciler";
            ProgressRouteRelationTextBlock.Text =
                $"Ä°KN: {contract?.TenderNumber ?? selectedRoutes[0].TenderNumber} â€¢ {selectedRoutes.Length} hat seÃ§ildi: " +
                string.Join(", ", selectedRoutes.Select(x => x.RouteNumber).OrderBy(x => x, StringComparer.OrdinalIgnoreCase));
            UpdateAutomaticProgressNumber();
            return;
        }

        if (selectedRoutes.Length == 0 || ProgressRouteComboBox.SelectedItem is not RouteDraft route)
        {
            ProgressContractorTextBlock.Text = "SeÃ§ilmedi";
            ProgressRouteRelationTextBlock.Text = "Hat seÃ§iniz.";
            _lastProgressDefaultsRouteKey = null;
            ProgressNumberTextBox.Clear();
            return;
        }

        ProgressContractorTextBlock.Text = string.IsNullOrWhiteSpace(route.ContractorName)
            ? "Firma seÃ§ilmemiÅŸ"
            : route.ContractorName;
        ProgressRouteRelationTextBlock.Text = $"Ä°hale: {route.TenderNumber} â€¢ YÃ¼klenici: {route.ContractorName} â€¢ Hat: {route.RouteNumber} â€” {route.Name}";

        var routeKey = OehsIdentityService.BuildRouteKey(
            route.TenderNumber, route.RouteNumber, route.ContractorTaxOrIdentityNumber,
            route.ContractNumber, route.ProgramType);
        var routeChanged = !string.Equals(_lastProgressDefaultsRouteKey, routeKey, StringComparison.Ordinal);
        if (routeChanged && !_editingHistoryId.HasValue && !IsArchiveEditing)
        {
            // A route change must never carry the previous route's monthly
            // discounts/debts/price differences into a new route.
            DiscountTextBox.Text = "0";
            PriceDifferenceTextBox.Text = "0";
            GuideDiscountTextBox.Text = "0";
            GuidePriceDifferenceTextBox.Text = "0";
            TaxDebtTextBox.Text = "0";
            SocialSecurityDebtTextBox.Text = "0";
            MinimumWageSupportTextBox.Text = "0";
            InspectionPenaltyTextBox.Text = "0";
        }

        DailyPriceTextBox.Text = FormatCalculationInput(route.DailyPrice);
        GuideDailyPriceTextBox.Text = FormatCalculationInput(
            HasGuideStaff(route.ProgramType) ? route.GuideDailyPrice : 0m);

        SyncHybridSelectedRowFields();
        _lastProgressDefaultsRouteKey = routeKey;

        if (!_editingHistoryId.HasValue && !IsArchiveEditing)
            UpdateAutomaticProgressNumber();
    }


    internal bool _refreshingHybridTotals;


    internal void ConfigureHybridRow(MultiRoutePaymentDraftRow row,RouteDraft route)
    {
        row.PropertyChanged-=HybridRow_PropertyChanged;
        row.ReconcileSource(route.Name,route.DailyPrice,
            HasGuideStaff(route.ProgramType)?route.GuideDailyPrice:0m);
        var contract=ProgressTenderListBox.SelectedItem as ContractDraftData;
        var firm=FindContractor(route.ContractorTaxOrIdentityNumber,route.ProgramType);
        row.Configure(route.ProgramType,route.ContractAmount??contract?.ContractAmount??0m,firm?.VatExempt??contract?.VatExempt??false,
            _calculationConstants??ProgressPaymentCalculationConstants.Defaults);
        if (ProgressPeriodMonthComboBox.SelectedItem is ProgressPaymentMonthOption period)
            row.SetWorkIncreasePlan(WorkIncreasePeriodService.Build(ToRouteData(route), Session.WorkIncreases,
                period.StartDate, period.EndDate, row.WorkDays, row.PriceDifference));
        else row.SetWorkIncreasePlan(null);
        row.PropertyChanged+=HybridRow_PropertyChanged;
    }


    internal void HybridRow_PropertyChanged(object? sender,PropertyChangedEventArgs e)
    {
        if(e.PropertyName==nameof(MultiRoutePaymentDraftRow.NetPayableText))
        {RefreshHybridUpdateButton();SyncHybridSelectedRowFields();RefreshHybridTotals();RefreshCalculationTraceLive();}
    }


    internal void RefreshHybridCalculationTrace()
    {
        var lines=new List<string>{"HAT BAZINDA HAKEDÄ°Å â€” KAYDEDÄ°LMEMÄ°Å TASLAKLAR","Her satÄ±r kendi gÃ¼n, fiyat farkÄ± ve kesinti deÄŸerleriyle hesaplanÄ±r."};
        foreach(var row in _multiRoutePaymentRows)
        {
            lines.Add("");lines.Add(row.RouteDisplayText);
            var input=row.CreateInput();var result=row.Preview;
            if(result is null) {lines.Add("Girdiler geÃ§erli deÄŸil; bu satÄ±r kaydedilemez.");continue;}
            lines.Add($"TaÅŸÄ±ma: {PaymentRatePeriodService.Formula(input.TransportPeriods,input.WorkDays,input.DailyPrice)} = {FormatMoney(result.ServiceAmount)}");
            lines.Add($"TaÅŸÄ±ma fiyat farkÄ±: {input.PriceDifference} âˆ’ iskonto {input.DiscountAmount} = {FormatMoney(result.PriceDifferenceExcludingVat)}");
            if(input.ProgramType==TransportationProgramType.SpecialEducation)
            {
                lines.Add($"Rehber: {PaymentRatePeriodService.Formula(input.GuidePeriods,input.GuideWorkDays,input.GuideDailyPrice)} = {FormatMoney(result.GuideServiceAmount)}");
                lines.Add($"Rehber fiyat farkÄ±: {input.GuidePriceDifference} âˆ’ iskonto {input.GuideDiscountAmount} = {FormatMoney(result.GuidePriceDifferenceExcludingVat)}");
            }
            lines.Add($"KDV: {FormatMoney(result.Vat)} Â· Tevkifat: {FormatMoney(result.Withholding)}");
            lines.Add($"Vergi borcu: {FormatMoney(input.TaxDebt)} Â· SGK: {FormatMoney(input.SocialSecurityDebt)}");
            lines.Add($"Asgari Ã¼cret desteÄŸi: {FormatMoney(input.MinimumWageSupport)} Â· Denetim cezasÄ±: {FormatMoney(input.InspectionPenalty)}");
            lines.Add($"Toplam kesinti: {FormatMoney(result.TotalDeductions)} Â· Net: {FormatMoney(result.NetPayable)}");
        }
        CalculationTraceLiveTextBox.Text=string.Join(Environment.NewLine,lines);
    }


    internal bool TryCommitHybridGrid()
    {
        if(!MultiRoutePaymentGrid.CommitEdit(DataGridEditingUnit.Cell,true) ||
           !MultiRoutePaymentGrid.CommitEdit(DataGridEditingUnit.Row,true) || HasGridValidationError(MultiRoutePaymentGrid))
        {
            ShowMultiRouteValidation("Tabloda geÃ§ersiz sayÄ± veya tamamlanmamÄ±ÅŸ hÃ¼cre var. Ä°ÅŸaretli hÃ¼creyi dÃ¼zeltin; hiÃ§bir hakediÅŸ oluÅŸturulmadÄ±.");
            return false;
        }
        return true;
    }


    internal void TryCalculateHybridSelection(ContractDraftData contract)
    {
        if(!TryCommitHybridGrid()) return;
        UpdateHybridRouteDraftRows();
        var routes=ProgressRouteComboBox.SelectedItems.OfType<RouteDraft>().ToArray();
        if(routes.Length==0) return;
        if (_multiRoutePaymentRows.Any(row => row.HasPendingWorkIncrease))
        {
            ShowMultiRouteValidation("Ä°ÅŸ artÄ±ÅŸÄ± bulunan hatlarda eski ve yeni bedel gÃ¼nlerini kontrol edip uygulayÄ±n.");
            return;
        }
        var period=(ProgressPeriodMonthComboBox.SelectedItem as ProgressPaymentMonthOption)?.PeriodDate;
        if(!period.HasValue) {ShowMultiRouteValidation("Ã–nce hakediÅŸ ayÄ±nÄ± seÃ§in.");return;}
        foreach(var row in _multiRoutePaymentRows) _multiRouteDraftCache[row.RouteKey]=row;
        try
        {
            var entries=SelectedRouteDrafts.SelectExact(routes.Select(r=>OehsIdentityService.BuildRouteKey(
                r.TenderNumber,r.RouteNumber,r.ContractorTaxOrIdentityNumber,r.ContractNumber,r.ProgramType)),_multiRouteDraftCache);
            SaveMultiRouteProgressPayment(contract,routes,entries,period);
        }
        catch(Exception ex) when(ex is ArgumentException or InvalidOperationException or OverflowException)
        {ShowMultiRouteValidation("Hat bazlÄ± girdiler doÄŸrulanamadÄ±; hakediÅŸ kaydedilmedi. "+ex.Message);}
    }


    internal void HybridColumnView_SelectionChanged(object sender,SelectionChangedEventArgs e) => ApplyHybridColumnView();


    internal void ApplyHybridColumnView()
    {
        if(HybridColumnView is null || MultiRoutePaymentGrid is null) return;
        var view=(HybridColumnView.SelectedItem as ComboBoxItem)?.Tag?.ToString()??"All";
        var program=(ProgressTenderListBox?.SelectedItem as ContractDraftData)?.ProgramType;
        var hasGuide=program!=TransportationProgramType.BasicOrSecondary;
        if(!hasGuide && view=="Guide") {HybridColumnView.SelectedIndex=0;return;}
        foreach(var item in HybridColumnView.Items.OfType<ComboBoxItem>())
            if(item.Tag?.ToString()=="Guide") item.IsEnabled=hasGuide;
        foreach(var column in MultiRoutePaymentGrid.Columns.OfType<DataGridBoundColumn>())
        {
            var path=(column.Binding as Binding)?.Path?.Path??"";
            var guide=path.StartsWith("Guide",StringComparison.Ordinal);
            var deduction=path is "TaxDebt" or "SocialSecurityDebt" or "MinimumWageSupport" or "MinimumWageSupportEnabled" or "InspectionPenalty";
            var fixedColumn=path is "RouteDisplayText" or "NetPayableText";
            var visible=fixedColumn || (view=="All" || view=="Guide"&&guide || view=="Deductions"&&deduction || view=="Transport"&&!guide&&!deduction);
            if(guide&&!hasGuide) visible=false;
            if(path=="MinimumWageSupportEnabled"&&program!=TransportationProgramType.BasicOrSecondary) visible=false;
            column.Visibility=visible?Visibility.Visible:Visibility.Collapsed;
        }
    }


    internal void HybridGrid_LoadingRow(object sender,DataGridRowEventArgs e) => e.Row.Header=(e.Row.GetIndex()+1).ToString(System.Globalization.CultureInfo.CurrentCulture);


    internal void HybridGrid_Loaded(object sender, System.Windows.RoutedEventArgs e)
    {
        if (sender is not DataGrid grid) return;
        foreach (var column in grid.Columns.OfType<DataGridBoundColumn>())
            if (column.Binding is System.Windows.Data.Binding binding && binding.Converter is TurkishMoneyConverter &&
                !binding.ValidationRules.OfType<MoneyPrecisionValidation>().Any())
                binding.ValidationRules.Add(new MoneyPrecisionValidation());
    }


    internal void HybridGrid_CellEditEnding(object sender,DataGridCellEditEndingEventArgs e) =>
        Dispatcher.BeginInvoke(new Action(RefreshHybridTotals));


    internal void RefreshHybridTotals()
    {
        if(_refreshingHybridTotals || HybridSelectionSummaryTextBlock is null ||
           MultiRouteEntryBorder.Visibility!=Visibility.Visible || _multiRoutePaymentRows.Count==0) return;
        _refreshingHybridTotals=true;
        try
        {
            var period=ProgressPeriodMonthComboBox?.SelectedItem as ProgressPaymentMonthOption;
            if (period is not null)
            {
                foreach (var row in _multiRoutePaymentRows)
                {
                    var input=row.CreateInput();
                    var calendarError=ProgressPaymentMonthService.GetCalendarCapacityError(
                        period, input.WorkDays, input.GuideWorkDays);
                    if (calendarError is null) continue;
                    HybridSelectionSummaryTextBlock.Text=$"{row.RouteDisplayText}: {calendarError} HakediÅŸ kaydedilemez.";
                    ProgressCalculationSummaryTextBlock.Text="GÃœN SAYISINI KONTROL EDÄ°N";
                    NetResultTextBlock.Text="â€”";
                    ProgressNetSummaryTextBlock.Text="â€”";
                    return;
                }
            }
            var results=_multiRoutePaymentRows.Select(r=>r.Preview).ToArray();
            if(results.Any(r=>r is null) || HasGridValidationError(MultiRoutePaymentGrid))
            {
                HybridSelectionSummaryTextBlock.Text="Tabloda hatalÄ± girdi var; taslak toplamÄ± geÃ§erli deÄŸil.";
                ProgressCalculationSummaryTextBlock.Text="GÄ°RDÄ°YÄ° KONTROL EDÄ°N";
                NetResultTextBlock.Text="â€”";ProgressNetSummaryTextBlock.Text="â€”";
                return;
            }
            var valid=results.Select(r=>r!).ToArray();
            decimal Sum(Func<ProgressPaymentCalculation,decimal> f)=>valid.Sum(f);
            var deductions=new DeductionBreakdown(Sum(c=>c.Deductions.Withholding),Sum(c=>c.Deductions.StampTax),
                Sum(c=>c.Deductions.TaxDebt),Sum(c=>c.Deductions.InspectionPenalty),Sum(c=>c.Deductions.SocialSecurityDebt),
                Sum(c=>c.Deductions.MinimumWageSupport),Sum(c=>c.Deductions.AdditionalGuarantee));
            var total=new ProgressPaymentCalculation(Sum(c=>c.ServiceAmount),Sum(c=>c.PriceDifferenceExcludingVat),
                Sum(c=>c.TotalAmount),Sum(c=>c.Vat),Sum(c=>c.Withholding),Sum(c=>c.InvoiceAmountAfterWithholding),
                Sum(c=>c.StampTax),Sum(c=>c.GrossAmount),Sum(c=>c.TotalDeductions),Sum(c=>c.NetPayable),
                Sum(c=>c.AdditionalGuarantee),deductions,Sum(c=>c.GuideServiceAmount),Sum(c=>c.GuidePriceDifferenceExcludingVat),
                Sum(c=>c.TransportNetAmount),Sum(c=>c.GuideNetAmount),Sum(c=>c.TransportVat),Sum(c=>c.GuideVat),
                Sum(c=>c.TransportWithholding),Sum(c=>c.GuideWithholding),_calculationConstants);
            var days=_multiRoutePaymentRows.Sum(r=>r.WorkDays);
            UpdateProgressCalculationDisplay(total,days);
            ProgressWorkDaysCardTextBlock.Text=days+" gÃ¼n";
            ProgressCalculationSummaryTextBlock.Text="TASLAK Â· KAYDEDÄ°LMEDÄ°";
            HybridSelectionSummaryTextBlock.Text=$"{valid.Length} seÃ§ili hat Â· TaÅŸÄ±ma: {FormatMoney(total.ServiceAmount)} Â· Rehber: {FormatMoney(total.GuideServiceAmount)} Â· Net: {FormatMoney(total.NetPayable)} Â· HenÃ¼z kaydedilmedi";
        }
        catch(OverflowException)
        {HybridSelectionSummaryTextBlock.Text="Girdiler veya toplamlar hesaplanabilir sayÄ± aralÄ±ÄŸÄ±nÄ± aÅŸÄ±yor.";NetResultTextBlock.Text="â€”";}
        finally {_refreshingHybridTotals=false;}
    }


    internal static readonly string[] PeriodExcelDetailHeader = { "DÃ¶nem iÃ§i hesap ayrÄ±ntÄ±sÄ±" };


    internal static readonly (string Header,Func<ProgressPaymentCalculation,decimal> Value)[] HybridCalculatedExcelColumns =
    {
        ("TaÅŸÄ±ma Hizmet TutarÄ± (TL)",c=>c.ServiceAmount),
        ("TaÅŸÄ±ma Fiyat FarkÄ± (KDV HariÃ§) (TL)",c=>c.PriceDifferenceExcludingVat),
        ("Rehber Hizmet TutarÄ± (TL)",c=>c.GuideServiceAmount),
        ("Rehber Fiyat FarkÄ± (KDV HariÃ§) (TL)",c=>c.GuidePriceDifferenceExcludingVat),
        ("TaÅŸÄ±ma HakediÅŸ TutarÄ± (TL)",c=>c.TransportNetAmount),
        ("Rehber HakediÅŸ TutarÄ± (TL)",c=>c.GuideNetAmount),
        ("Toplam HakediÅŸ (KDV HariÃ§) (TL)",c=>c.TotalAmount),
        ("KDV (TL)",c=>c.Vat),
        ("KDV TevkifatÄ± (TL)",c=>c.Withholding),
        ("Fatura TutarÄ± (Tevkifat SonrasÄ±) (TL)",c=>c.InvoiceAmountAfterWithholding),
        ("Damga Vergisi (TL)",c=>c.StampTax),
        ("Ek Kesin Teminat (TL)",c=>c.AdditionalGuarantee),
        ("Kesinti: Vergi Borcu (TL)",c=>c.Deductions.TaxDebt),
        ("Kesinti: SGK Borcu (TL)",c=>c.Deductions.SocialSecurityDebt),
        ("Kesinti: Asgari Ãœcret DesteÄŸi (TL)",c=>c.Deductions.MinimumWageSupport),
        ("Kesinti: Denetim CezasÄ± (TL)",c=>c.Deductions.InspectionPenalty),
        ("BrÃ¼t Tutar (KDV Dahil) (TL)",c=>c.GrossAmount),
        ("Toplam Kesinti (TL)",c=>c.TotalDeductions),
        ("Net Ã–denecek (TL)",c=>c.NetPayable)
    };


    internal void HybridExportExcelButton_Click(object sender, RoutedEventArgs e)
    {
        if(!CommitHybridExportEdits()) return;
        var dialog=new WorkspaceSaveFileDialog
        {
            Filter="Excel Ã§alÄ±ÅŸma kitabÄ± (*.xlsx)|*.xlsx",DefaultExt=".xlsx",AddExtension=true,
            FileName="Secili-Hatlar.xlsx"
        };
        if(dialog.ShowDialog(View)==true) SaveHybridTableExcel(dialog.FileName);
    }



    internal bool CommitHybridExportEdits() =>
        MultiRoutePaymentGrid.CommitEdit(DataGridEditingUnit.Cell,true) &&
        MultiRoutePaymentGrid.CommitEdit(DataGridEditingUnit.Row,true) && !HasGridValidationError(MultiRoutePaymentGrid);



    internal bool SaveHybridTableExcel(string path)
    {
        if(!CommitHybridExportEdits() || _multiRoutePaymentRows.Count==0) return false;
        var drafts=_multiRoutePaymentRows.ToArray();
        var calculations=drafts.Select(row=>row.Preview).ToArray();
        if(calculations.Any(c=>c is null))return false;
        var columns=MultiRoutePaymentGrid.Columns.Where(c=>c.Visibility==Visibility.Visible && c is DataGridBoundColumn).OrderBy(c=>c.DisplayIndex).ToArray();
        if(columns.Length==0) return false;
        var properties=columns.Select(c=>(c as DataGridBoundColumn)?.Binding as Binding)
            .Select(b=>b?.Path?.Path).ToArray();
        if(properties.Any(p=>p is null || typeof(MultiRoutePaymentDraftRow).GetProperty(p) is null)) return false;
        var hasVisibleNet=properties.Contains(nameof(MultiRoutePaymentDraftRow.NetPayableText));
        var calculatedColumns=HybridCalculatedExcelColumns.Where(c=>!hasVisibleNet || c.Header!="Net Ã–denecek (TL)").ToArray();
        var includePeriodDetails=drafts.Any(row=>row.HasPeriodChanges);
        var headers=columns.Select(c=>c.Header?.ToString()??"").Concat(calculatedColumns.Select(c=>c.Header))
            .Concat(includePeriodDetails?PeriodExcelDetailHeader:Array.Empty<string>()).ToArray();
        IReadOnlyList<object?>[] values=drafts.Select((row,index)=>(IReadOnlyList<object?>)properties.Select(p=>
            p==nameof(MultiRoutePaymentDraftRow.NetPayableText)?(object?)new ExcelDocumentExporter.TableMoney(calculations[index]!.NetPayable):
            typeof(MultiRoutePaymentDraftRow).GetProperty(p!)!.GetValue(row))
            .Concat(calculatedColumns.Select(c=>(object?)new ExcelDocumentExporter.TableMoney(c.Value(calculations[index]!))))
            .Concat(includePeriodDetails?new object?[]{row.PeriodCalculationText}:Array.Empty<object?>()).ToArray()).ToArray();
        try
        {
            ExcelDocumentExporter.SaveTable(path,headers,values);
            HybridSelectionSummaryTextBlock.Text="GÃ¶rÃ¼nen tablo ve hesaplanan hakediÅŸ tutarlarÄ± Excel dosyasÄ±na aktarÄ±ldÄ±.";
            return true;
        }
        catch(Exception ex) when(ex is IOException or UnauthorizedAccessException or ArgumentException or System.Xml.XmlException)
        {
            HybridSelectionSummaryTextBlock.Text="Excel dosyasÄ± kaydedilemedi: "+ex.Message;
            return false;
        }
    }


    internal ProgressPaymentHistoryData? PeriodEditingPayment => IsArchiveCorrectionFor(ArchiveCorrectionSection.ProgressPayment)
        ? _editingArchiveSnapshot?.ProgressPayment : _editingHistoryId is Guid id
            ? _progressHistory.FirstOrDefault(p => p.Id == id) : null;


    internal ProgressPaymentInput? EditingPeriodInput => PeriodEditingPayment is { } payment
        ? _periodEditingId == payment.Id ? _periodEditingInput ?? payment.Input : payment.Input : null;


    internal ProgressPaymentInput AttachEditingPeriods(ProgressPaymentInput input) => EditingPeriodInput is { } saved
        ? input with { TransportPeriods = saved.TransportPeriods, GuidePeriods = saved.GuidePeriods, HasPeriodChanges = saved.HasPeriodChanges, ManualDeductions = saved.ManualDeductions } : input;



    internal void RefreshPeriodInputReadOnly()
    {
        var saved = EditingPeriodInput;
        var transport = saved?.TransportPeriods is { Count: > 1 };
        var guide = saved?.GuidePeriods is { Count: > 1 };
        foreach (var field in new[] { WorkDaysTextBox, DailyPriceTextBox, PriceDifferenceTextBox }) field.IsReadOnly = transport;
        foreach (var field in new[] { GuideWorkDaysTextBox, GuideDailyPriceTextBox, GuidePriceDifferenceTextBox }) field.IsReadOnly = guide;
    }



    internal void HybridPeriodChange_Click(object sender, RoutedEventArgs e)
    {
        if (!TryCommitHybridGrid()) return;
        if ((sender as Button)?.Tag is not MultiRoutePaymentDraftRow row ||
            row.WorkIncreasePlan is not { } plan ||
            ProgressPeriodMonthComboBox.SelectedItem is not ProgressPaymentMonthOption period) return;
        var dialog = new WorkIncreaseDaysWindow(row.CreateInput(), plan, period, row.RouteDisplayText,
            _calculationConstants) { Owner = View };
        if (dialog.ShowDialog() != true || dialog.ResultInput is not { } result) return;
        row.ConfirmWorkIncrease(result);
        RefreshHybridUpdateButton(); SyncHybridSelectedRowFields(); RefreshHybridTotals();
    }

    internal void HybridGrid_BeginningEdit(object sender, DataGridBeginningEditEventArgs e)
    {
        if (e.Row.Item is MultiRoutePaymentDraftRow row && e.Column is DataGridBoundColumn column &&
            row.ControlsPeriodField((column.Binding as Binding)?.Path?.Path))
        {
            e.Cancel = true;
            HybridSelectionSummaryTextBlock.Text = "Bu hattÄ±n bÃ¶lÃ¼m gÃ¼n, fiyat ve fiyat farklarÄ±nÄ± DÃ¶nem iÃ§i deÄŸiÅŸiklik penceresinden dÃ¼zenleyin.";
        }
    }


    internal void SuggestPeriodDailyPrices(MultiRoutePaymentDraftRow row, RouteDraft route)
    {
        if (HybridPeriodMonth is not { } month) return;
        var candidates = _progressHistory.Where(p => PaymentOperationsService.RouteKey(p) == row.RouteKey && p.PeriodDate.HasValue &&
                new DateOnly(p.PeriodDate.Value.Year,p.PeriodDate.Value.Month,1) < month)
            .Select(p => (Month: new DateOnly(p.PeriodDate!.Value.Year,p.PeriodDate.Value.Month,1), RecordedAt: PeriodChangeTimestamp(p.CreatedAt), p.Input))
            .Concat(SavedHybridPaymentDrafts.Where(d => d.RouteKey == row.RouteKey && d.PeriodMonth < month)
                .Select(d => (Month: d.PeriodMonth, RecordedAt: PeriodChangeTimestamp(d.SavedAt), d.Input)))
            .OrderByDescending(p => p.Month).ThenByDescending(p => p.RecordedAt).ToArray();
        var transport = candidates.FirstOrDefault(c => c.Input.HasPeriodChanges || c.Input.TransportPeriods is { Count: > 1 }).Input;
        var guide = candidates.FirstOrDefault(c => c.Input.HasPeriodChanges || c.Input.GuidePeriods is { Count: > 1 }).Input;
        row.DailyPrice = transport is not null ? candidates[0].Input.DailyPrice : route.DailyPrice;
        row.GuideDailyPrice = HasGuideStaff(route.ProgramType) ? guide is not null ? candidates[0].Input.GuideDailyPrice : route.GuideDailyPrice : 0m;
        // A mid-month increase needs an explicit day split in the period editor.
        var increase = Session.WorkIncreases.Where(x => x.ProgramType == route.ProgramType &&
                x.TenderNumber == route.TenderNumber && x.ContractNumber == route.ContractNumber &&
                x.RouteNumber == route.RouteNumber && x.ContractorTaxOrIdentityNumber == route.ContractorTaxOrIdentityNumber &&
                x.EffectiveDate <= month)
            .OrderByDescending(x => x.EffectiveDate).ThenByDescending(x => x.CreatedAt).FirstOrDefault();
        if (increase is not null && (candidates.Length == 0 || candidates[0].Month < increase.EffectiveDate))
            row.DailyPrice = increase.NewDailyPrice;
    }


    internal List<HybridPaymentDraftData> SavedHybridPaymentDrafts => _savedHybridPaymentDrafts ??= new();



    internal DateOnly? HybridPeriodMonth => ProgressPeriodMonthComboBox.SelectedItem is ProgressPaymentMonthOption month
        ? new DateOnly(month.StartDate.Year, month.StartDate.Month, 1) : null;



    internal void RestoreSavedHybridInput(MultiRoutePaymentDraftRow row)
    {
        if (HybridPeriodMonth is not { } month) return;
        ReconcileSavedHybridSources();
        var saved = SavedHybridPaymentDrafts.LastOrDefault(draft =>
            draft.PeriodMonth == month && string.Equals(draft.RouteKey, row.RouteKey, StringComparison.Ordinal));
        var issued = _progressHistory.Where(p => PaymentOperationsService.RouteKey(p) == row.RouteKey &&
            p.PeriodDate is {} date && date.Year == month.Year && date.Month == month.Month)
            .OrderByDescending(p => PeriodChangeTimestamp(p.CreatedAt)).FirstOrDefault();
        var issuedHasChanges = issued is not null && (issued.Input.HasPeriodChanges || issued.Input.TransportPeriods is not null || issued.Input.GuidePeriods is not null);
        if (saved is not null && (issued is null || saved.SavedAt == default && !issuedHasChanges || PeriodChangeTimestamp(saved.SavedAt) >= PeriodChangeTimestamp(issued.CreatedAt)))
            row.LoadInput(saved.Input, saved.MinimumWageSupportEnabled);
        else if (issued is not null)
            row.LoadInput(issued.Input, issued.Input.MinimumWageSupport != 0 || issued.Input.ProgramType == TransportationProgramType.SpecialEducation);
    }



    internal void RestoreHybridInputsForSelectedPeriod()
    {
        foreach (var row in _multiRouteDraftCache.Values.Where(row => !row.HasChanges))
        {
            RestoreSavedHybridInput(row);
            row.AcceptChanges();
        }
        RefreshHybridUpdateButton();
        SyncHybridSelectedRowFields();
        RefreshHybridTotals();
    }



    internal void RekeyHybridDrafts(RouteDraft oldRoute, RouteDraft updatedRoute)
    {
        var oldKey = HybridRouteKey(oldRoute);
        var newKey = HybridRouteKey(updatedRoute);
        if (oldKey == newKey) return;
        for (var i = 0; i < SavedHybridPaymentDrafts.Count; i++)
            if (SavedHybridPaymentDrafts[i].RouteKey == oldKey)
                SavedHybridPaymentDrafts[i] = SavedHybridPaymentDrafts[i] with { RouteKey = newKey };
        if (_multiRouteDraftCache.Remove(oldKey, out var row))
        {
            row.RouteKey = newKey;
            row.RouteNumber = updatedRoute.RouteNumber;
            _multiRouteDraftCache[newKey] = row;
        }
    }



    internal void RestoreHybridDraftIdentitySnapshot(
        IReadOnlyList<HybridPaymentDraftData> saved,
        IReadOnlyList<KeyValuePair<string,MultiRoutePaymentDraftRow>> cache,
        IReadOnlyList<RouteDraft> routes)
    {
        _savedHybridPaymentDrafts = saved.ToList();
        _multiRouteDraftCache.Clear();
        foreach (var pair in cache)
        {
            pair.Value.RouteKey = pair.Key;
            var original = routes.FirstOrDefault(route => HybridRouteKey(route) == pair.Key);
            if (original is not null) pair.Value.RouteNumber = original.RouteNumber;
            _multiRouteDraftCache[pair.Key] = pair.Value;
        }
    }



    internal void RefreshHybridUpdateButton()
    {
        if (UpdateHybridRoutesButton is null) return;
        UpdateHybridRoutesButton.IsEnabled = !IsArchiveEditing && !_editingHistoryId.HasValue &&
            _multiRoutePaymentRows.Any(row => row.HasChanges);
    }



    internal void SyncHybridSelectedRowFields()
    {
        if (IsArchiveEditing || _editingHistoryId.HasValue || _multiRoutePaymentRows.Count != 1) return;
        var row = _multiRoutePaymentRows[0];
        WorkDaysTextBox.Text = row.WorkDays.ToString(CultureInfo.CurrentCulture);
        DailyPriceTextBox.Text = FormatCalculationInput(row.DailyPrice);
        GuideWorkDaysTextBox.Text = row.GuideWorkDays.ToString(CultureInfo.CurrentCulture);
        GuideDailyPriceTextBox.Text = FormatCalculationInput(row.GuideDailyPrice);
    }



    internal void UpdateHybridRoutesButton_Click(object sender, RoutedEventArgs e)
    {
        if (!TryCommitHybridGrid()) return;
        RefreshHybridUpdateButton();
        if (!UpdateHybridRoutesButton.IsEnabled) return;
        var changed = _multiRoutePaymentRows.Where(row => row.HasChanges).ToArray();
        var message = string.Join(Environment.NewLine, changed.Select(row => row.RouteDisplayText));
        var confirmed = NightMessageBox.Show(
            "AÅŸaÄŸÄ±daki hatlarÄ±n kaynak bilgileri ve seÃ§ilen aya ait tablo girdileri kaydedilsin mi?\n\n" +
            message + "\n\nÃ–nceki resmÃ® hakediÅŸler ve arÅŸivler deÄŸiÅŸmez. VazgeÃ§erseniz tablo dÃ¼zenlemeleri korunur.",
            "Tablo deÄŸiÅŸikliklerini kaydet", MessageBoxButton.YesNo, MessageBoxImage.Question,
            MessageBoxResult.No) == MessageBoxResult.Yes;
        ApplyHybridRouteChanges(confirmed);
    }



    internal bool ApplyHybridRouteChanges(bool confirmed)
    {
        RefreshHybridUpdateButton();
        if (!confirmed || !UpdateHybridRoutesButton.IsEnabled) return false;
        if (!TryCommitHybridGrid()) return false;
        if (ProgressTenderListBox.SelectedItem is not ContractDraftData contract ||
            ProgressPeriodMonthComboBox.SelectedItem is not ProgressPaymentMonthOption period ||
            HybridPeriodMonth is not { } month)
        {
            ShowMultiRouteValidation("Ã–nce ihale, yÃ¼klenici, hat ve hakediÅŸ ayÄ±nÄ± seÃ§in. Kaynak kayÄ±tlar deÄŸiÅŸtirilmedi.");
            return false;
        }

        var selected = ProgressRouteComboBox.SelectedItems.OfType<RouteDraft>()
            .Select(HybridRouteKey).ToHashSet(StringComparer.Ordinal);
        var changed = _multiRoutePaymentRows.Where(row => row.HasChanges).ToArray();
        var updates = new List<(int Index, RouteDraft Route, MultiRoutePaymentDraftRow Row)>();
        foreach (var row in changed)
        {
            var index = -1;
            for (var i = 0; i < _routes.Count; i++)
                if (string.Equals(HybridRouteKey(_routes[i]), row.RouteKey, StringComparison.Ordinal))
                { index = i; break; }
            if (index < 0 || !selected.Contains(row.RouteKey) || !IsRouteForContract(_routes[index], contract) ||
                _routes[index].ProgramType != contract.ProgramType ||
                FindContractor(_routes[index].ContractorTaxOrIdentityNumber, _routes[index].ProgramType) is null)
            {
                ShowMultiRouteValidation($"{row.RouteDisplayText}: kaynak hat, sÃ¶zleÅŸme veya firma eÅŸleÅŸmesi bulunamadÄ±. HiÃ§bir kayÄ±t deÄŸiÅŸtirilmedi.");
                return false;
            }
            var input = row.CreateInput();
            var contractualPeriod = ProgressPaymentMonthService.FindForPeriod(
                ProgressPaymentMonthService.BuildOptions(contract.StartDate,contract.EndDate),period.PeriodDate);
            var calendarError = contractualPeriod is null ? "DÃ¶nem sÃ¶zleÅŸme tarihleri dÄ±ÅŸÄ±nda." :
                ProgressPaymentMonthService.GetCalendarCapacityError(contractualPeriod, input.WorkDays, input.GuideWorkDays);
            if (string.IsNullOrWhiteSpace(row.RouteName) || row.Preview is null || input.DiscountAmount < 0m || input.GuideDiscountAmount < 0m || calendarError is not null)
            {
                ShowMultiRouteValidation($"{row.RouteDisplayText}: {calendarError ?? "Hat adÄ± ve sayÄ±sal girdileri kontrol edin."} HiÃ§bir kayÄ±t deÄŸiÅŸtirilmedi.");
                return false;
            }
            updates.Add((index, _routes[index] with
            {
                Name = row.RouteName.Trim(),
                DailyPrice = input.DailyPrice, GuideDailyPrice = input.GuideDailyPrice
            }, row));
        }
        if (updates.Count == 0) return false;

        var previousRoutes = _routes.ToArray();
        var previousDrafts = SavedHybridPaymentDrafts.ToArray();
        var wasSuppressed = _suppressSelectionEvents;
        _suppressSelectionEvents = true;
        try
        {
            foreach (var update in updates)
            {
                _routes[update.Index] = update.Route;
                SavedHybridPaymentDrafts.RemoveAll(draft => draft.PeriodMonth == month &&
                    string.Equals(draft.RouteKey, update.Row.RouteKey, StringComparison.Ordinal));
                SavedHybridPaymentDrafts.Add(new(update.Row.RouteKey, month, update.Row.CreateInput(),
                    update.Row.MinimumWageSupportEnabled,ToCoreRoute(update.Route),DateTime.UtcNow));
            }
            if (!SavePersistedData(showErrorDialog: false))
            {
                _routes.Clear();
                foreach (var route in previousRoutes) _routes.Add(route);
                _savedHybridPaymentDrafts = previousDrafts.ToList();
                RefreshHybridSourceViews(selected);
                ShowMultiRouteValidation("DeÄŸiÅŸiklikler diske kaydedilemedi. Kaynak kayÄ±tlar geri alÄ±ndÄ±; tablo dÃ¼zenlemeleri korundu. Tekrar kaydedebilirsiniz.");
                return false;
            }
            foreach (var update in updates)
            {
                update.Row.RouteName = update.Route.Name;
                update.Row.AcceptChanges();
            }
            RefreshHybridSourceViews(selected);
            HybridSelectionSummaryTextBlock.Text = $"{updates.Count} hattÄ±n kaynak bilgileri ve {month:MM.yyyy} tablo girdileri kaydedildi.";
            ProgressValidationBanner.Visibility = Visibility.Collapsed;
            return true;
        }
        finally
        {
            _suppressSelectionEvents = wasSuppressed;
            RefreshHybridUpdateButton();
            SyncHybridSelectedRowFields();
        }
    }



    internal void RefreshHybridSourceViews(HashSet<string> selected)
    {
        // Replace selector objects without triggering selection/month resets or losing row drafts.
        var choices = ProgressRouteComboBox.Items.OfType<RouteDraft>()
            .Select(old => _routes.FirstOrDefault(route => HybridRouteKey(route) == HybridRouteKey(old)) ?? old)
            .ToArray();
        if (ProgressRouteComboBox.ItemsSource is null)
        {
            ProgressRouteComboBox.Items.Clear();
            foreach (var route in choices) ProgressRouteComboBox.Items.Add(route);
        }
        else ProgressRouteComboBox.ItemsSource = choices;
        ProgressRouteComboBox.SelectedItems.Clear();
        foreach (var route in choices.Where(route => selected.Contains(HybridRouteKey(route))))
            ProgressRouteComboBox.SelectedItems.Add(route);

        if (_editingRoute is not null)
        {
            var updated = _routes.FirstOrDefault(route => HybridRouteKey(route) == HybridRouteKey(_editingRoute));
            if (updated is not null)
            {
                _editingRoute = updated;
                RouteNameTextBox.Text = updated.Name;
                RouteDailyPriceTextBox.Text = FormatCalculationInput(updated.DailyPrice);
                RouteGuideDailyPriceTextBox.Text = FormatCalculationInput(updated.GuideDailyPrice);
            }
        }
        RefreshViews(ScreenRegion.Routes, ScreenRegion.RouteSummary, ScreenRegion.ContractSummary, ScreenRegion.HomeSummary, ScreenRegion.Reports);
        if (ProgressTenderListBox.SelectedItem is ContractDraftData contract)
            UpdateOutputRoutesForContract(contract);
        UpdateProgressRouteDefaults();
    }



    internal void ResetNewProgressDraftAfterCalculation(ProgressPaymentHistoryData lastCalculated)
    {
        ClearProgressEntryFields();
        // Completed-record actions belong to the persisted payment, not the next draft's selectors.
        _lastCalculatedHistoryId = lastCalculated.Id;
        SetProgressEditorMode(false);
    }



    internal void ClearProgressEntryFields(bool clearTenderSelection = true)
    {
        _periodEditingId = null; _periodEditingInput = null;
        foreach (var textBox in new[]
        {
            WorkDaysTextBox, DailyPriceTextBox, GuideWorkDaysTextBox, GuideDailyPriceTextBox,
            DiscountTextBox, GuideDiscountTextBox, PriceDifferenceTextBox, GuidePriceDifferenceTextBox,
            TaxDebtTextBox, SocialSecurityDebtTextBox, MinimumWageSupportTextBox, InspectionPenaltyTextBox
        })
        {
            textBox.Clear();
        }

        ProgressNumberTextBox.Clear();
        _lastSelectedPaymentMonthKey = null;
        _multiRoutePaymentRows.Clear();
        _multiRouteDraftCache.Clear();
        MultiRouteEntryBorder.Visibility = Visibility.Collapsed;
        SetGlobalMonetaryFieldsVisible(true);
        _lastProgressDefaultsRouteKey = null;
        _suppressSelectionEvents = true;
        try
        {
            ProgressPeriodMonthComboBox.SelectedItem = null;
            if (clearTenderSelection)
            {
                ProgressTenderListBox.SelectedItem = null;
                ProgressContractorComboBox.ItemsSource = Array.Empty<ContractorDraft>();
                ProgressContractorComboBox.SelectedItem = null;
                ProgressPeriodMonthComboBox.ItemsSource = Array.Empty<ProgressPaymentMonthOption>();
                ProgressRouteComboBox.ItemsSource = Array.Empty<RouteDraft>();
                ProgressContractorTextBlock.Text = "SeÃ§ilmedi";
                ProgressRouteRelationTextBlock.Text = "Ä°hale ve hat seÃ§iniz.";
            }

            ProgressRouteComboBox.SelectedItems.Clear();
        }
        finally
        {
            _suppressSelectionEvents = false;
        }

        ClearProgressValidationVisuals();
        ProgressValidationBanner.Visibility = Visibility.Collapsed;
        ProgressValidationMessageTextBlock.Text = string.Empty;
        ServiceAmountResultTextBlock.Text = FormatMoney(0m);
        GuideServiceAmountResultTextBlock.Text = FormatMoney(0m);
        TransportPriceDifferenceResultTextBlock.Text = FormatMoney(0m);
        GuidePriceDifferenceResultTextBlock.Text = FormatMoney(0m);
        CombinedPriceDifferenceResultTextBlock.Text = FormatMoney(0m);
        TotalAmountResultTextBlock.Text = FormatMoney(0m);
        VatResultTextBlock.Text = FormatMoney(0m);
        DeductionsResultTextBlock.Text = FormatMoney(0m);
        GrossResultTextBlock.Text = FormatMoney(0m);
        NetResultTextBlock.Text = FormatMoney(0m);
        NetControlResultTextBlock.Text = FormatMoney(0m);
        WithholdingResultTextBlock.Text = FormatMoney(0m);
        StampTaxResultTextBlock.Text = FormatMoney(0m);
        TaxDebtResultTextBlock.Text = FormatMoney(0m);
        SocialSecurityDebtResultTextBlock.Text = FormatMoney(0m);
        MinimumWageSupportResultTextBlock.Text = FormatMoney(0m);
        InspectionPenaltyResultTextBlock.Text = FormatMoney(0m);
        AdditionalGuaranteeResultTextBlock.Text = FormatMoney(0m);
        ManualAdditionalGuaranteeTextBox.Text = FormatMoney(0m);
        ProgressWorkDaysSummaryTextBlock.Text = "0";
        ProgressWorkDaysCardTextBlock.Text = "0 gÃ¼n";
        ProgressNetSummaryTextBlock.Text = FormatMoney(0m);
        ProgressCalculationSummaryTextBlock.Text = "HAZIR";
    }



    internal void ClearProgressValidationVisuals()
    {
        foreach (var control in new Control[]
        {
            DailyPriceTextBox, GuideDailyPriceTextBox, DiscountTextBox, GuideDiscountTextBox,
            PriceDifferenceTextBox, GuidePriceDifferenceTextBox,
            TaxDebtTextBox, SocialSecurityDebtTextBox, MinimumWageSupportTextBox, InspectionPenaltyTextBox
        })
            ClearInvalid(control);
        Capabilities.ClearContractAmountValidation();
    }


    internal void RecalculateHistoryItem(int index, ProgressPaymentInput input, ProgressPaymentHistoryData metadataSource)
    {
        var result = PaymentScreenModel.Calculate(input, _calculationConstants);
        _progressHistory[index] = metadataSource with
        {
            Input = input,
            Calculation = result
        };
    }



    internal void RecalculateHistoriesForTenderChange(ContractDraftData oldContract, ContractDraftData updatedContract)
    {
        var propagated = ProgressPaymentPropagationService.RecalculateForContractChange(
            _progressHistory.ToArray(),
            _routes.Select(x => new RouteData(
                x.RouteNumber,
                x.Name,
                x.DailyPrice,
                x.GuideDailyPrice,
                x.TransportWorkDays,
                x.TenderNumber,
                x.ContractorTaxOrIdentityNumber,
                x.ContractNumber, x.ProgramType, x.ContractAmount, x.ContractDate)).ToArray(),
            oldContract,
            updatedContract,
            _calculationConstants);

        _progressHistory.Clear();
        foreach (var item in propagated)
            _progressHistory.Add(item);
    }



    internal void UpdateHistoryForRouteEdit(RouteDraft oldRoute, RouteDraft updatedRoute)
    {
        var propagated = BuildRoutePropagation(oldRoute, updatedRoute);
        _progressHistory.Clear();

        foreach (var item in propagated)
            _progressHistory.Add(item);
    }



    internal void SaveMultiRouteProgressPayment(
        ContractDraftData contract,
        IReadOnlyList<RouteDraft> routes,
        IReadOnlyList<MultiRoutePaymentDraftRow> entries,
        DateOnly? periodDate)
    {
        if (routes.Count == 0)
            return;

        if (!periodDate.HasValue)
        {
            var message = "Ã‡oklu hat hesabÄ± iÃ§in sÃ¶zleÅŸme ayÄ± seÃ§ilmelidir.";
            ProgressValidationBanner.Visibility = Visibility.Visible;
            PaymentWorkspace.ValidationMessage=message;
        ProgressValidationMessageTextBlock.Text = message;
            CalculationStatusTextBlock.Text = message;
            ProgressCalculationSummaryTextBlock.Text = "KONTROL GEREKLÄ°";
            return;
        }

        if (!TryCommitHybridGrid()) return;

        if (entries.Count != routes.Count)
        {
            ShowMultiRouteValidation("SeÃ§ili hatlarÄ±n her biri iÃ§in ayrÄ± hesap satÄ±rÄ± oluÅŸturulamadÄ±. Hat seÃ§imlerini yenileyip tekrar deneyin.");
            return;
        }

        var selectedPeriod = ProgressPaymentMonthService.FindForPeriod(
            ProgressPaymentMonthService.BuildOptions(contract.StartDate, contract.EndDate),
            periodDate.Value);
        if (selectedPeriod is null)
        {
            ShowMultiRouteValidation("SeÃ§ilen ay sÃ¶zleÅŸme tarih aralÄ±ÄŸÄ±nda deÄŸil; hakediÅŸ kaydÄ± oluÅŸturulmadÄ±.");
            return;
        }

        var data = Session.Capture(contract, ToRouteData, ToContractorData);
        var requests = routes.Select(route =>
        {
            var key = OehsIdentityService.BuildRouteKey(route.TenderNumber, route.RouteNumber,
                route.ContractorTaxOrIdentityNumber, route.ContractNumber, route.ProgramType);
            var row = entries.Single(x => x.RouteKey == key);
            // Preserve raw support amount and editing periods exactly as the previous handler did.
            var input = AttachEditingPeriods(row.CreateInput() with { MinimumWageSupport = row.MinimumWageSupport });
            return new PaymentRouteRequest(ToRouteData(route), route.ContractorName, input);
        }).ToArray();
        var prepared = PaymentCreationWorkflow.PrepareBatch(data, contract, requests, periodDate.Value,
            _calculationConstants, DateTime.Now);
        var batch = prepared.Payments;
        var errors = prepared.Errors;
        var batchDisplayName = batch.FirstOrDefault()?.BatchDisplayName;

        if (errors.Count > 0 || batch.Count != routes.Count)
        {
            ShowMultiRouteValidation(string.Join(Environment.NewLine, errors.Distinct()));
            return;
        }

        if (!PaymentCreationWorkflow.Commit(_progressHistory, batch, () => SavePersistedData()))
        {
            _notifications.Publish(WorkspaceChange.PaymentRolledBack);
            CalculationStatusTextBlock.Text = "Ã‡oklu hat kaydÄ± diske yazÄ±lamadÄ±; tÃ¼m yeni hat kayÄ±tlarÄ± geri alÄ±ndÄ±.";
            ProgressCalculationSummaryTextBlock.Text = "KAYIT BAÅARISIZ";
            return;
        }

        var total = batch.Select(x => x.Calculation).ToArray();
        decimal Sum(Func<ProgressPaymentCalculation, decimal> selector) =>
            total.Sum(selector);
        var deductions = new DeductionBreakdown(
            Sum(x => x.Deductions.Withholding),
            Sum(x => x.Deductions.StampTax),
            Sum(x => x.Deductions.TaxDebt),
            Sum(x => x.Deductions.InspectionPenalty),
            Sum(x => x.Deductions.SocialSecurityDebt),
            Sum(x => x.Deductions.MinimumWageSupport),
            Sum(x => x.Deductions.AdditionalGuarantee));

        ServiceAmountResultTextBlock.Text = FormatMoney(Sum(x => x.ServiceAmount));
        GuideServiceAmountResultTextBlock.Text = FormatMoney(Sum(x => x.GuideServiceAmount));
        TransportPriceDifferenceResultTextBlock.Text = FormatMoney(Sum(x => x.PriceDifferenceExcludingVat));
        GuidePriceDifferenceResultTextBlock.Text = FormatMoney(Sum(x => x.GuidePriceDifferenceExcludingVat));
        CombinedPriceDifferenceResultTextBlock.Text = FormatMoney(Sum(x => x.CombinedPriceDifferenceExcludingVat));
        TotalAmountResultTextBlock.Text = FormatMoney(Sum(x => x.TotalAmount));
        VatResultTextBlock.Text = FormatMoney(Sum(x => x.Vat));
        DeductionsResultTextBlock.Text = FormatMoney(Sum(x => x.TotalDeductions));
        GrossResultTextBlock.Text = FormatMoney(Sum(x => x.GrossAmount));
        NetResultTextBlock.Text = FormatMoney(Sum(x => x.NetPayable));
        NetControlResultTextBlock.Text = FormatMoney(Sum(x => x.NetPayable));
        WithholdingResultTextBlock.Text = FormatMoney(deductions.Withholding);
        StampTaxResultTextBlock.Text = FormatMoney(deductions.StampTax);
        TaxDebtResultTextBlock.Text = FormatMoney(deductions.TaxDebt);
        SocialSecurityDebtResultTextBlock.Text = FormatMoney(deductions.SocialSecurityDebt);
        MinimumWageSupportResultTextBlock.Text = FormatMoney(deductions.MinimumWageSupport);
        InspectionPenaltyResultTextBlock.Text = FormatMoney(deductions.InspectionPenalty);
        AdditionalGuaranteeResultTextBlock.Text = FormatMoney(deductions.AdditionalGuarantee);
        ManualAdditionalGuaranteeTextBox.Text = FormatMoney(deductions.AdditionalGuarantee);
        ProgressWorkDaysSummaryTextBlock.Text = batch.Sum(x => x.Input.WorkDays).ToString(CultureInfo.CurrentCulture);
        ProgressWorkDaysCardTextBlock.Text = ProgressWorkDaysSummaryTextBlock.Text + " gÃ¼n";
        ProgressNetSummaryTextBlock.Text = FormatMoney(Sum(x => x.NetPayable));
        ProgressCalculationSummaryTextBlock.Text = "TAMAM";

        ResetNewProgressDraftAfterCalculation(batch[^1]);
        _notifications.Publish(WorkspaceChange.PaymentBatchCommitted);

        var routeLabels = string.Join(", ", routes.Select(x => x.RouteNumber));
        var aggregateMessage = $"{batchDisplayName} hesaplandÄ±. {routes.Count} hat ({routeLabels}) iÃ§in her satÄ±r ayrÄ± hesaplandÄ± ve kaydedildi. BirleÅŸik net tutar: {FormatMoney(Sum(x => x.NetPayable))}.";
        ProgressValidationBanner.Visibility = Visibility.Collapsed;
        ProgressValidationMessageTextBlock.Text = aggregateMessage;
        CalculationStatusTextBlock.Foreground =
            new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(36, 104, 216));
        CalculationStatusTextBlock.FontWeight = FontWeights.SemiBold;
        CalculationStatusTextBlock.Text = aggregateMessage;
        ArchiveCurrentProgressButton.Visibility = Visibility.Visible;
        CorrectCurrentProgressButton.Visibility = Visibility.Visible;
    }



    internal void ShowMultiRouteValidation(string message)
    {
        ProgressValidationBanner.Visibility = Visibility.Visible;
        PaymentWorkspace.ValidationMessage=message;
        ProgressValidationMessageTextBlock.Text = message;
        ProgressCalculationSummaryTextBlock.Text = "KONTROL GEREKLÄ°";
        CalculationStatusTextBlock.Foreground =
            new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(198, 40, 40));
        CalculationStatusTextBlock.FontWeight = FontWeights.Bold;
        CalculationStatusTextBlock.Text = message;
        ArchiveCurrentProgressButton.Visibility = Visibility.Collapsed;
        CorrectCurrentProgressButton.Visibility = Visibility.Collapsed;
    }



    internal void CalculateProgressButton_Click(object sender, RoutedEventArgs e)
    {
        if (IsArchiveEditing && !IsArchiveCorrectionFor(ArchiveCorrectionSection.ProgressPayment))
        {
            ShowAlreadyRegistered("ArÅŸiv dÃ¼zeltmesi devam ediyor. Ã–nce mevcut dÃ¼zenlemeyi kaydedin veya DÃœZENLEME Ä°PTAL iÅŸlemini tamamlayÄ±n.");
            return;
        }

        var wasArchiveCorrection = IsArchiveCorrectionFor(ArchiveCorrectionSection.ProgressPayment);

        ClearProgressValidationVisuals();
        ProgressValidationBanner.Visibility = Visibility.Collapsed;
        ProgressValidationMessageTextBlock.Text = string.Empty;

        var selectedContract = IsArchiveCorrectionFor(ArchiveCorrectionSection.ProgressPayment)
            ? _editingArchiveSnapshot!.Contract
            : ProgressTenderListBox.SelectedItem as ContractDraftData;
        if (selectedContract is null)
        {
            ShowAlreadyRegistered("Ã–nce Ä°hale KayÄ±t NumarasÄ± (Ä°KN) seÃ§in.");
            return;
        }
        if (!IsArchiveEditing && !_editingHistoryId.HasValue)
        {
            if (ProgressRouteComboBox.SelectedItems.Count == 0)
            {
                ShowMultiRouteValidation("Ã–nce hakediÅŸ oluÅŸturulacak en az bir hat seÃ§in.");
                return;
            }
            TryCalculateHybridSelection(selectedContract);
            return;
        }
        var hasGuide = HasGuideStaff(selectedContract.ProgramType);

        PaymentWorkspace.Form=new PaymentFormData
        {
            DailyPriceText=DailyPriceTextBox.Text,
            DiscountText=DiscountTextBox.Text,
            GuideDailyPriceText=GuideDailyPriceTextBox.Text,
            GuideDiscountText=GuideDiscountTextBox.Text,
            GuidePriceDifferenceText=GuidePriceDifferenceTextBox.Text,
            GuideWorkDaysText=GuideWorkDaysTextBox.Text,
            InspectionPenaltyText=InspectionPenaltyTextBox.Text,
            MinimumWageSupportText=MinimumWageSupportTextBox.Text,
            PriceDifferenceText=PriceDifferenceTextBox.Text,
            SocialSecurityDebtText=SocialSecurityDebtTextBox.Text,
            TaxDebtText=TaxDebtTextBox.Text,
            WorkDaysText=WorkDaysTextBox.Text,
        };
        var invalidFields = new List<(Control Control, string Name)>();

        if (!TryParseWorkDays(PaymentWorkspace.Form.WorkDaysText, out var workDays) || workDays < 0)
            invalidFields.Add((WorkDaysTextBox, "DÃ¶neme Esas TaÅŸÄ±ma HakediÅŸ GÃ¼n SayÄ±sÄ± (DÃ¶neme Esas THGS)"));

        decimal guideWorkDays = 0m;
        var guideDailyPrice = 0m;
        var guideDiscount = 0m;
        var guidePriceDifference = 0m;
        var minimumWageSupport = 0m;
        if (hasGuide)
        {
            if (!TryParseWorkDays(PaymentWorkspace.Form.GuideWorkDaysText, out guideWorkDays) || guideWorkDays < 0)
                invalidFields.Add((GuideWorkDaysTextBox, "Rehber Ä°ÅŸ GÃ¼nÃ¼ (bu ay)"));
            if (!TryParseRequiredMoney(PaymentWorkspace.Form.GuideDailyPriceText, out guideDailyPrice) || guideDailyPrice < 0)
                invalidFields.Add((GuideDailyPriceTextBox, "Rehber Personel GÃ¼nlÃ¼k Fiyat"));
            if (!TryParseDecimalOrZero(PaymentWorkspace.Form.GuideDiscountText, out guideDiscount) || guideDiscount < 0)
                invalidFields.Add((GuideDiscountTextBox, "Rehber Ä°skonto"));
            if (!TryParseDecimalOrZero(PaymentWorkspace.Form.GuidePriceDifferenceText, out guidePriceDifference))
                invalidFields.Add((GuidePriceDifferenceTextBox, "Rehber Fiyat FarkÄ±"));
        }

        // Asgari Ã¼cret desteÄŸi her iki kaynak Excel'de de kesinti alanÄ±dÄ±r.
        // Her iki programda tutar doÄŸrudan kullanÄ±cÄ± giriÅŸinden alÄ±nÄ±r.
        if (!TryParseDecimalOrZero(PaymentWorkspace.Form.MinimumWageSupportText, out minimumWageSupport) ||
            minimumWageSupport < 0)
        {
            invalidFields.Add((MinimumWageSupportTextBox, "Asgari Ãœcret DesteÄŸi"));
        }

        if (!TryParseRequiredMoney(PaymentWorkspace.Form.DailyPriceText, out var dailyPrice) || dailyPrice < 0)
            invalidFields.Add((DailyPriceTextBox, "TaÅŸÄ±ma GÃ¼nlÃ¼k FiyatÄ±"));
        if (!TryParseDecimalOrZero(PaymentWorkspace.Form.DiscountText, out var discount) || discount < 0)
            invalidFields.Add((DiscountTextBox, "TaÅŸÄ±ma Ä°skonto"));
        if (!TryParseDecimalOrZero(PaymentWorkspace.Form.PriceDifferenceText, out var priceDifference))
            invalidFields.Add((PriceDifferenceTextBox, "TaÅŸÄ±ma Fiyat FarkÄ±"));
        if (!TryParseDecimalOrZero(PaymentWorkspace.Form.TaxDebtText, out var taxDebt) || taxDebt < 0)
            invalidFields.Add((TaxDebtTextBox, "Vergi Borcu"));
        if (!TryParseDecimalOrZero(PaymentWorkspace.Form.SocialSecurityDebtText, out var socialSecurityDebt) || socialSecurityDebt < 0)
            invalidFields.Add((SocialSecurityDebtTextBox, "SGK Borcu"));
        if (!TryParseDecimalOrZero(PaymentWorkspace.Form.InspectionPenaltyText, out var inspectionPenalty) || inspectionPenalty < 0)
            invalidFields.Add((InspectionPenaltyTextBox, "Denetim CezasÄ±"));

        if (invalidFields.Count > 0)
        {
            foreach (var (control, _) in invalidFields)
                MarkProgressInvalid(control);

            var message = "LÃ¼tfen kÄ±rmÄ±zÄ± iÅŸaretli alanlarÄ± tamamlayÄ±n/dÃ¼zeltin: " +
                          string.Join(", ", invalidFields.Select(x => x.Name)) +
                          ". Hesap tutarlarÄ±nÄ± en fazla dÃ¶rt ondalÄ±k basamakla girin (Ã¶r. 12.536,4801).";
            PaymentWorkspace.ValidationMessage=message;
        ProgressValidationMessageTextBlock.Text = message;
            ProgressValidationBanner.Visibility = Visibility.Visible;
            ProgressCalculationSummaryTextBlock.Text = "KONTROL GEREKLÄ°";
            CalculationStatusTextBlock.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(198, 40, 40));
            CalculationStatusTextBlock.FontWeight = FontWeights.Bold;
            CalculationStatusTextBlock.Text = message;
            return;
        }

        try
        {
            RouteDraft? selectedRoute;
            if (IsArchiveCorrectionFor(ArchiveCorrectionSection.ProgressPayment))
            {
                var archivedRoute = _editingArchiveSnapshot!.Route;
                selectedRoute = new RouteDraft(
                    archivedRoute.RouteNumber,
                    archivedRoute.Name,
                    archivedRoute.DailyPrice,
                    archivedRoute.GuideDailyPrice,
                    archivedRoute.TransportWorkDays,
                    archivedRoute.TenderNumber,
                    archivedRoute.ContractorTaxOrIdentityNumber,
                    _editingArchiveSnapshot.Contractor.Name,
                    archivedRoute.ContractNumber,
                    _editingArchiveSnapshot.Contract.ProgramType,
                    archivedRoute.ContractAmount ?? _editingArchiveSnapshot.ProgressPayment.Input.ContractAmount,
                    archivedRoute.ContractDate ?? _editingArchiveSnapshot.ProgressPayment.ContractDate);
            }
            else
            {
                // New calculations require an explicit route choice; never silently use the first route.
                selectedRoute = ProgressRouteComboBox.SelectedItem as RouteDraft;
            }

            if (selectedRoute is null)
            {
                ShowAlreadyRegistered($"'{selectedContract.TenderNumber}' ihalesine baÄŸlÄ± bir hat seÃ§in.");
                return;
            }

            var input = new ProgressPaymentInput(
                workDays,
                dailyPrice,
                discount,
                priceDifference,
                selectedRoute.ContractAmount ?? selectedContract.ContractAmount,
                _editingArchiveSnapshot?.ProgressPayment.Input.IsVatExempt
                    ?? FindContractor(selectedRoute.ContractorTaxOrIdentityNumber, selectedRoute.ProgramType)?.VatExempt
                    ?? selectedContract.VatExempt,
                taxDebt,
                socialSecurityDebt,
                minimumWageSupport,
                inspectionPenalty,
                guideWorkDays,
                guideDailyPrice,
                guideDiscount,
                guidePriceDifference,
                selectedContract.ProgramType);
            input = AttachEditingPeriods(input);

            int? progressNumber = null;
            if (int.TryParse(
                    ProgressNumberTextBox.Text,
                    NumberStyles.Integer,
                    CultureInfo.CurrentCulture,
                    out var parsedProgressNumber) &&
                parsedProgressNumber > 0)
            {
                progressNumber = parsedProgressNumber;
            }

            var periodDate = (ProgressPeriodMonthComboBox.SelectedItem as ProgressPaymentMonthOption)?.PeriodDate;

            var selectedRoutes = ProgressRouteComboBox.SelectedItems.OfType<RouteDraft>().ToArray();
            if (!IsArchiveCorrectionFor(ArchiveCorrectionSection.ProgressPayment) &&
                !_editingHistoryId.HasValue &&
                selectedRoutes.Length > 1)
            {
                MultiRoutePaymentGrid.CommitEdit(DataGridEditingUnit.Cell, true);
                MultiRoutePaymentGrid.CommitEdit(DataGridEditingUnit.Row, true);
                // Commit grid edits, refresh the cache, then cross an explicit
                // selected-route boundary before any calculation or PDF generation.
                foreach (var visibleRow in _multiRoutePaymentRows)
                    _multiRouteDraftCache[visibleRow.RouteKey] = visibleRow;

                try
                {
                    var selectedRouteKeys = selectedRoutes.Select(route =>
                        OehsIdentityService.BuildRouteKey(
                            route.TenderNumber,
                            route.RouteNumber,
                            route.ContractorTaxOrIdentityNumber,
                            route.ContractNumber,
                            route.ProgramType));
                    var selectedEntries = SelectedRouteDrafts.SelectExact(
                        selectedRouteKeys, _multiRouteDraftCache);
                    SaveMultiRouteProgressPayment(
                        selectedContract, selectedRoutes, selectedEntries, periodDate);
                }
                catch (Exception ex) when (ex is InvalidOperationException or ArgumentException)
                {
                    ShowMultiRouteValidation(
                        $"SeÃ§ili hat taslaklarÄ± doÄŸrulanamadÄ±; hakediÅŸ Ã¼retilmedi. {ex.Message}");
                }
                return;
            }

            if (IsArchiveCorrectionFor(ArchiveCorrectionSection.ProgressPayment))
            {
                if (!progressNumber.HasValue || progressNumber <= 0)
                    invalidFields.Add((ProgressNumberTextBox, "HakediÅŸ No"));

                if (!periodDate.HasValue)
                {
                    invalidFields.Add((ProgressPeriodMonthComboBox, "DÃ¶nem Tarihi"));
                }
                else if (periodDate.Value < _editingArchiveSnapshot!.Contract.StartDate ||
                         periodDate.Value > _editingArchiveSnapshot.Contract.EndDate)
                {
                    invalidFields.Add((ProgressPeriodMonthComboBox, "DÃ¶nem Tarihi"));
                }
            }

            if (invalidFields.Count > 0)
            {
                foreach (var (control, _) in invalidFields)
                    MarkProgressInvalid(control);

                var correctionValidationMessage =
                    "LÃ¼tfen kÄ±rmÄ±zÄ± iÅŸaretli alanlarÄ± tamamlayÄ±n/dÃ¼zeltin: " +
                    string.Join(", ", invalidFields.Select(x => x.Name)) + ".";

                ProgressValidationMessageTextBlock.Text = correctionValidationMessage;
                ProgressValidationBanner.Visibility = Visibility.Visible;
                ProgressCalculationSummaryTextBlock.Text = "KONTROL GEREKLÄ°";
                CalculationStatusTextBlock.Foreground =
                    new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(198, 40, 40));
                CalculationStatusTextBlock.FontWeight = FontWeights.Bold;
                CalculationStatusTextBlock.Text = correctionValidationMessage;
                return;
            }

            var normalizedContractorIdentity = OehsIdentityService.NormalizeIdentity(
                selectedRoute.ContractorTaxOrIdentityNumber);

            string contractorName;
            string contractorBankAccount;

            if (IsArchiveCorrectionFor(ArchiveCorrectionSection.ProgressPayment))
            {
                var archivedContractor = _editingArchiveSnapshot!.Contractor;
                contractorName = archivedContractor.Name;
                contractorBankAccount = archivedContractor.BankAccountNumber;
            }
            else
            {
                var liveContractor = FindContractor(normalizedContractorIdentity, selectedContract.ProgramType);
                contractorName = liveContractor?.Name ?? selectedRoute.ContractorName;
                contractorBankAccount = liveContractor?.BankAccountNumber ?? string.Empty;
            }

            var existingPaymentForMetadata = _editingHistoryId.HasValue
                ? _progressHistory.FirstOrDefault(x => IsOperationPayment(x, _editingHistoryId.Value))
                : null;
            var metadataSource = IsArchiveCorrectionFor(ArchiveCorrectionSection.ProgressPayment)
                ? _editingArchiveSnapshot!.ProgressPayment
                : existingPaymentForMetadata;
            var selectedRouteNumbersForMetadata = ProgressRouteComboBox.SelectedItems
                .OfType<RouteDraft>()
                .Select(x => x.RouteNumber.Trim())
                .OrderBy(x => x, StringComparer.OrdinalIgnoreCase)
                .ToArray();
            var dataForValidation = Session.Capture(selectedContract, ToRouteData, ToContractorData);
            var request = new PaymentDraftRequest(selectedContract,
                ToRouteData(selectedRoute) with { ContractNumber = selectedContract.ContractNumber },
                contractorName, contractorBankAccount, input, progressNumber, periodDate,
                _editingHistoryId, _editingHistoryId.HasValue ? existingPaymentForMetadata!.CreatedAt : DateTime.Now,
                metadataSource, selectedRouteNumbersForMetadata,
                IsArchiveCorrectionFor(ArchiveCorrectionSection.ProgressPayment));
            var preparedSingle = PaymentCreationWorkflow.PrepareSingle(dataForValidation, request, _calculationConstants);
            var validationErrors = preparedSingle.Errors;

            if (validationErrors.Count > 0)
            {
                ProgressCalculationSummaryTextBlock.Text = "KONTROL GEREKLÄ°";
                ProgressValidationMessageTextBlock.Text = string.Join(Environment.NewLine, validationErrors);
                ProgressValidationBanner.Visibility = Visibility.Visible;
                CalculationStatusTextBlock.Foreground =
                    new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(198, 40, 40));
                CalculationStatusTextBlock.FontWeight = FontWeights.Bold;
                CalculationStatusTextBlock.Text = string.Join(" ", validationErrors);
                ArchiveCurrentProgressButton.Visibility = Visibility.Collapsed;
                CorrectCurrentProgressButton.Visibility = Visibility.Collapsed;
                return;
            }

            ProgressValidationBanner.Visibility = Visibility.Collapsed;
            ProgressValidationMessageTextBlock.Text =
                $"Ã–n kontrol tamam: Ä°hale/Dosya {selectedContract.TenderNumber} â€¢ Hat {selectedRoute.RouteNumber} â€¢ " +
                $"YÃ¼klenici {contractorName} â€¢ HakediÅŸ {progressNumber} â€¢ DÃ¶nem {periodDate:dd.MM.yyyy}.";
            CalculationStatusTextBlock.Foreground =
                new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(36, 104, 216));
            CalculationStatusTextBlock.FontWeight = FontWeights.SemiBold;
            CalculationStatusTextBlock.Text = ProgressValidationMessageTextBlock.Text;

            var historyItem = preparedSingle.Payments[0];
            var result = historyItem.Calculation;
            PaymentWorkspace.Result=result;

            ServiceAmountResultTextBlock.Text = FormatMoney(result.ServiceAmount);
            GuideServiceAmountResultTextBlock.Text = FormatMoney(result.GuideServiceAmount);
            TransportPriceDifferenceResultTextBlock.Text = FormatMoney(result.PriceDifferenceExcludingVat);
            GuidePriceDifferenceResultTextBlock.Text = FormatMoney(result.GuidePriceDifferenceExcludingVat);
            CombinedPriceDifferenceResultTextBlock.Text = FormatMoney(result.CombinedPriceDifferenceExcludingVat);
            TotalAmountResultTextBlock.Text = FormatMoney(result.TotalAmount);
            VatResultTextBlock.Text = FormatMoney(result.Vat);
            DeductionsResultTextBlock.Text = FormatMoney(result.TotalDeductions);
            GrossResultTextBlock.Text = FormatMoney(result.GrossAmount);
            NetResultTextBlock.Text = FormatMoney(result.NetPayable);
            NetControlResultTextBlock.Text = FormatMoney(result.NetPayable);
            WithholdingResultTextBlock.Text = FormatMoney(result.Withholding);
            StampTaxResultTextBlock.Text = FormatMoney(result.StampTax);
            TaxDebtResultTextBlock.Text = FormatMoney(result.Deductions.TaxDebt);
            SocialSecurityDebtResultTextBlock.Text = FormatMoney(result.Deductions.SocialSecurityDebt);
            MinimumWageSupportResultTextBlock.Text = FormatMoney(result.Deductions.MinimumWageSupport);
            InspectionPenaltyResultTextBlock.Text = FormatMoney(result.Deductions.InspectionPenalty);
            AdditionalGuaranteeResultTextBlock.Text = FormatMoney(result.AdditionalGuarantee);
            ManualAdditionalGuaranteeTextBox.Text = FormatMoney(result.AdditionalGuarantee);
            ProgressWorkDaysSummaryTextBlock.Text = workDays.ToString(CultureInfo.CurrentCulture);
            ProgressWorkDaysCardTextBlock.Text = ProgressWorkDaysSummaryTextBlock.Text + " gÃ¼n";
        ProgressWorkDaysCardTextBlock.Text = workDays.ToString(CultureInfo.CurrentCulture) + " gÃ¼n";
            ProgressNetSummaryTextBlock.Text = FormatMoney(result.NetPayable);
            ProgressCalculationSummaryTextBlock.Text = "TAMAM";

            if (IsArchiveCorrectionFor(ArchiveCorrectionSection.ProgressPayment))
            {
                var archive = _editingArchiveSnapshot!;
                var updatedPayment = archive.ProgressPayment with
                {
                    Input = historyItem.Input,
                    Calculation = historyItem.Calculation,
                    ProgressPaymentNumber = historyItem.ProgressPaymentNumber,
                    PeriodDate = historyItem.PeriodDate,
                    RouteNumber = historyItem.RouteNumber,
                    RouteName = historyItem.RouteName
                };

                SaveArchiveCorrectionSnapshot(
                    archive with
                    {
                        ProgressPayment = updatedPayment,
                        PdfFileName = BuildArchivePdfFileName(updatedPayment)
                    },
                    "HakediÅŸ girdileri");
                return;
            }

            if (_editingHistoryId.HasValue &&
                !ConfirmLiveHistoryCorrection("HakediÅŸ girdileri", historyItem))
            {
                SetProgressEditorMode(true);
                return;
            }

            var editingHistoryId = _editingHistoryId;
            if (editingHistoryId.HasValue && !_progressHistory.Any(x => IsOperationPayment(x, editingHistoryId.Value)))
            {
                ShowAlreadyRegistered("DÃ¼zenlenecek hakediÅŸ kaydÄ± artÄ±k bulunamÄ±yor; deÄŸiÅŸiklik kaydedilmedi.");
                return;
            }
            if (!PaymentCreationWorkflow.Commit(_progressHistory, new[]{historyItem}, () => SavePersistedData()))
            {
                SetProgressEditorMode(editingHistoryId.HasValue);
                _notifications.Publish(WorkspaceChange.PaymentRolledBack);
                CalculationStatusTextBlock.Text =
                    "Veri diske kaydedilemedi. Bellekteki deÄŸiÅŸiklik geri alÄ±ndÄ±; baÅŸarÄ±yla kaydedilmiÅŸ sayÄ±lmÄ±yor.";
                ProgressCalculationSummaryTextBlock.Text = "KAYIT BAÅARISIZ";
                return;
            }

            _editingHistoryId = null;
            SetProgressEditorMode(false);
            _lastCalculatedHistoryId = historyItem.Id;
            _notifications.Publish(WorkspaceChange.PaymentCommitted);
            if (_historyCorrectionSection == HistoryCorrectionSection.ProgressPayment)
                RefreshViewsAfterHistoryCorrection();

            if (!editingHistoryId.HasValue)
            {
                ResetNewProgressDraftAfterCalculation(historyItem);
            }

            CalculationStatusTextBlock.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(36, 104, 216));
            CalculationStatusTextBlock.FontWeight = FontWeights.SemiBold;
            CalculationStatusTextBlock.Text = wasArchiveCorrection
                ? "DÃ¼zeltme hesaplandÄ±. Ã–nceki arÅŸiv revision'Ä± korunuyor; yeni revision iÃ§in ARÅÄ°VLE dÃ¼ÄŸmesine basÄ±n."
                : "Hesaplama tamamlandÄ±. ArÅŸivlemek veya dÃ¼zeltmek iÃ§in aÅŸaÄŸÄ±daki iÅŸlemleri kullanÄ±n.";
            ArchiveCurrentProgressButton.Visibility = Visibility.Visible;
            CorrectCurrentProgressButton.Visibility = Visibility.Visible;
            UpdateArchiveView();
        }
        catch (ArgumentOutOfRangeException ex)
        {
            ProgressCalculationSummaryTextBlock.Text = "KONTROL";
            CalculationStatusTextBlock.Text = ex.Message;
        }
    }


    internal void ViewHistoryCalculationButton_Click(object sender, RoutedEventArgs e)
    {
        var payment = ChooseHistoryMember((sender as Button)?.Tag);
        if (payment is null) return;
        new PaymentCalculationDetailsWindow(payment, _progressHistory.ToArray()) { Owner = View }.ShowDialog();
    }


    internal ProgressPaymentHistoryData? GetLastCalculatedProgress()
    {
        if (_lastCalculatedHistoryId is Guid id)
            return _progressHistory.FirstOrDefault(x => x.Id == id);

        return GetSelectedProgressLatestPayment();
    }



    internal void BeginProgressHistoryEdit(ProgressPaymentHistoryData item)
    {
        if (IsArchiveEditing)
        {
            _suppressArchiveDirtyTracking = true;
            _archiveCorrectionSection = ArchiveCorrectionSection.ProgressPayment;
            var archive = _editingArchiveSnapshot!;
            var payment = archive.ProgressPayment;
            _editingHistoryId = null;
            LoadArchiveProgressEditorContext(ArchiveProgressEditorContext.Create(archive));
            ProgressContractorTextBlock.Text = archive.Contractor.Name;
            ProgressRouteRelationTextBlock.Text =
                $"ArÅŸiv ihale: {payment.TenderNumber} â€¢ YÃ¼klenici: {archive.Contractor.Name} â€¢ Hat: {payment.RouteNumber} â€” {payment.RouteName}";
            WorkDaysTextBox.Text = payment.Input.WorkDays.ToString(CultureInfo.CurrentCulture);
            DailyPriceTextBox.Text = FormatCalculationInput(payment.Input.DailyPrice);
            GuideWorkDaysTextBox.Text = payment.Input.GuideWorkDays.ToString(CultureInfo.CurrentCulture);
            GuideDailyPriceTextBox.Text = FormatCalculationInput(payment.Input.GuideDailyPrice);
            DiscountTextBox.Text = FormatCalculationInput(payment.Input.DiscountAmount);
            GuideDiscountTextBox.Text = FormatCalculationInput(payment.Input.GuideDiscountAmount);
            PriceDifferenceTextBox.Text = FormatCalculationInput(payment.Input.PriceDifference);
            GuidePriceDifferenceTextBox.Text = FormatCalculationInput(payment.Input.GuidePriceDifference);
            TaxDebtTextBox.Text = FormatCalculationInput(payment.Input.TaxDebt);
            SocialSecurityDebtTextBox.Text = FormatCalculationInput(payment.Input.SocialSecurityDebt);
            MinimumWageSupportTextBox.Text = FormatCalculationInput(payment.Input.MinimumWageSupport);
            RestoreMinimumWageSupportInputState(payment.Input.ProgramType, payment.Input.MinimumWageSupport);
            InspectionPenaltyTextBox.Text = FormatCalculationInput(payment.Input.InspectionPenalty);
            ProgressNumberTextBox.Text = payment.ProgressPaymentNumber?.ToString(CultureInfo.CurrentCulture) ?? string.Empty;
            SelectProgressPeriod(payment.PeriodDate);

            NavigateTo("Progress");
            // Panel geÃ§iÅŸinden sonra editÃ¶r modunu son kez uygula.
            SetProgressEditorMode(true, archiveCorrection: true);
            CalculationStatusTextBlock.Text =
                "ARÅÄ°V DÃœZELTME MODU: HakediÅŸ girdilerini gÃ¼ncelleyin. DÃœZENLE mevcut arÅŸiv revision'Ä±nÄ± aynÄ± kayÄ±t Ã¼zerinde gÃ¼ncelleyecektir.";
            _suppressArchiveDirtyTracking = false;
            return;
        }

        var contract = FindContract(item.TenderNumber, item.ContractNumber, item.Input.ProgramType);
        if (contract is not null)
        {
            _suppressSelectionEvents = true;
            try
            {
                ProgressTenderListBox.SelectedItem = contract;
                ProgressContractorComboBox.ItemsSource = _contractors
                    .Where(x => x.ProgramType == item.Input.ProgramType).ToArray();
                ProgressContractorComboBox.SelectedItem = FindContractor(
                    item.ContractorTaxOrIdentityNumber ?? string.Empty, item.Input.ProgramType);
            }
            finally
            {
                _suppressSelectionEvents = false;
            }
            UpdateProgressContractorAndRoutes(contract);
        }

        _periodEditingId = null; _periodEditingInput = null;
        _editingHistoryId = item.Id;
        _historyOperationProgram = item.Input.ProgramType;
        var historyRouteKey = OehsIdentityService.BuildRouteKey(
            item.TenderNumber ?? string.Empty,
            item.RouteNumber ?? string.Empty,
            item.ContractorTaxOrIdentityNumber ?? string.Empty,
            item.ContractNumber ?? string.Empty,
            item.Input.ProgramType);

        ProgressRouteComboBox.SelectedItem = _routes.FirstOrDefault(x =>
            string.Equals(
                OehsIdentityService.BuildRouteKey(
                    x.TenderNumber,
                    x.RouteNumber,
                    x.ContractorTaxOrIdentityNumber,
                    x.ContractNumber,
                    x.ProgramType),
                historyRouteKey,
                StringComparison.Ordinal));

        WorkDaysTextBox.Text = item.Input.WorkDays.ToString(CultureInfo.CurrentCulture);
        DailyPriceTextBox.Text = FormatCalculationInput(item.Input.DailyPrice);
        GuideWorkDaysTextBox.Text = item.Input.GuideWorkDays.ToString(CultureInfo.CurrentCulture);
        GuideDailyPriceTextBox.Text = FormatCalculationInput(item.Input.GuideDailyPrice);
        DiscountTextBox.Text = FormatCalculationInput(item.Input.DiscountAmount);
        GuideDiscountTextBox.Text = FormatCalculationInput(item.Input.GuideDiscountAmount);
        PriceDifferenceTextBox.Text = FormatCalculationInput(item.Input.PriceDifference);
        GuidePriceDifferenceTextBox.Text = FormatCalculationInput(item.Input.GuidePriceDifference);
        TaxDebtTextBox.Text = FormatCalculationInput(item.Input.TaxDebt);
        SocialSecurityDebtTextBox.Text = FormatCalculationInput(item.Input.SocialSecurityDebt);
        MinimumWageSupportTextBox.Text = FormatCalculationInput(item.Input.MinimumWageSupport);
        RestoreMinimumWageSupportInputState(item.Input.ProgramType, item.Input.MinimumWageSupport);
        InspectionPenaltyTextBox.Text = FormatCalculationInput(item.Input.InspectionPenalty);
        ProgressNumberTextBox.Text = item.ProgressPaymentNumber?.ToString(CultureInfo.CurrentCulture) ?? string.Empty;
        SelectProgressPeriod(item.PeriodDate);

        SetProgressEditorMode(true);
        NavigateTo("Progress");
        CalculationStatusTextBlock.Text = "DÃ¼zenleme modu: hakediÅŸ girdilerini deÄŸiÅŸtirin ve DÃœZENLE'e basÄ±n.";
        SetLiveHistoryCorrectionContext(item.Id, HistoryCorrectionSection.ProgressPayment);
    }



    internal void CancelProgressEditButton_Click(object sender, RoutedEventArgs e)
    {
        var archiveCorrection = IsArchiveCorrectionFor(ArchiveCorrectionSection.ProgressPayment);
        var original = !archiveCorrection && _editingHistoryId is Guid id
            ? _progressHistory.FirstOrDefault(x => IsOperationPayment(x, id))
            : null;

        ClearArchiveCorrectionState();
        _editingHistoryId = null;

        if (archiveCorrection)
        {
            ProgressValidationBanner.Visibility = Visibility.Collapsed;
            NavigateToArchives();
            return;
        }

        if (original is not null)
        {
            WorkDaysTextBox.Text = original.Input.WorkDays.ToString(CultureInfo.CurrentCulture);
            DailyPriceTextBox.Text = FormatCalculationInput(original.Input.DailyPrice);
            GuideWorkDaysTextBox.Text = original.Input.GuideWorkDays.ToString(CultureInfo.CurrentCulture);
            GuideDailyPriceTextBox.Text = FormatCalculationInput(original.Input.GuideDailyPrice);
            DiscountTextBox.Text = FormatCalculationInput(original.Input.DiscountAmount);
            GuideDiscountTextBox.Text = FormatCalculationInput(original.Input.GuideDiscountAmount);
            PriceDifferenceTextBox.Text = FormatCalculationInput(original.Input.PriceDifference);
            GuidePriceDifferenceTextBox.Text = FormatCalculationInput(original.Input.GuidePriceDifference);
            TaxDebtTextBox.Text = FormatCalculationInput(original.Input.TaxDebt);
            SocialSecurityDebtTextBox.Text = FormatCalculationInput(original.Input.SocialSecurityDebt);
            MinimumWageSupportTextBox.Text = FormatCalculationInput(original.Input.MinimumWageSupport);
            RestoreMinimumWageSupportInputState(original.Input.ProgramType, original.Input.MinimumWageSupport);
            InspectionPenaltyTextBox.Text = FormatCalculationInput(original.Input.InspectionPenalty);
            ProgressNumberTextBox.Text = original.ProgressPaymentNumber?.ToString(CultureInfo.CurrentCulture) ?? string.Empty;
            SelectProgressPeriod(original.PeriodDate);
        }

        SetProgressEditorMode(false);
        CalculationStatusTextBlock.Text = "HakediÅŸ dÃ¼zenlemesi iptal edildi; kayÄ±t deÄŸiÅŸtirilmedi.";
    }



    internal void UpdateProgressPeriodOptions(ContractDraftData? contract, bool preserveSelection)
    {
        var previousPeriod = preserveSelection
            ? (ProgressPeriodMonthComboBox.SelectedItem as ProgressPaymentMonthOption)?.PeriodDate
            : null;

        var options = contract is null
            ? Array.Empty<ProgressPaymentMonthOption>()
            : ProgressPaymentMonthService.BuildOptions(contract.StartDate, contract.EndDate).ToArray();

        ProgressPeriodMonthComboBox.ItemsSource = options;
        ProgressPeriodMonthComboBox.SelectedItem = previousPeriod.HasValue
            ? ProgressPaymentMonthService.FindForPeriod(options, previousPeriod.Value)
            : null;
    }



    internal void ProgressPeriodMonthComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!IsInitialized || _suppressSelectionEvents || _editingHistoryId.HasValue || IsArchiveEditing)
            return;

        var selected = ProgressPeriodMonthComboBox.SelectedItem as ProgressPaymentMonthOption;
        var monthKey = selected?.StartDate.ToString("yyyy-MM", CultureInfo.InvariantCulture);
        var transition = ResolveMonthlyDraftPeriodTransition(_lastSelectedPaymentMonthKey, monthKey);
        if (transition.ResetMonthlyDraft)
            ResetMonthlyInputsForNewMonth();
        else if (_lastSelectedPaymentMonthKey is null && monthKey is not null)
            RestoreHybridInputsForSelectedPeriod();

        // Programmatic clearing of a ComboBox can produce a transient null between
        // period selections. Forgetting the old month here can leak a cached route's
        // unsaved October values into a newly selected November claim.
        _lastSelectedPaymentMonthKey = transition.LastMonthKey;
        UpdateAutomaticProgressNumber();
    }



    internal void ResetMonthlyInputsForNewMonth()
    {
        WorkDaysTextBox.Text = "0";
        GuideWorkDaysTextBox.Text = "0";
        DiscountTextBox.Text = "0";
        PriceDifferenceTextBox.Text = "0";
        GuideDiscountTextBox.Text = "0";
        GuidePriceDifferenceTextBox.Text = "0";
        TaxDebtTextBox.Text = "0";
        SocialSecurityDebtTextBox.Text = "0";
        MinimumWageSupportTextBox.Text = "0";
        SetMinimumWageSupportInputMode((ProgressTenderListBox.SelectedItem as ContractDraftData)?.ProgramType);
        InspectionPenaltyTextBox.Text = "0";

        // A month change starts a fresh draft for every route, including routes
        // temporarily deselected from the visible grid. Otherwise their cached
        // prior-month adjustments could reappear when selected again.
        _multiRouteDraftCache.ResetAll(row =>
        {
            row.ClearPeriodChanges();
            row.WorkDays = 0;
            row.DiscountAmount = 0m;
            row.PriceDifference = 0m;
            row.GuideWorkDays = 0;
            row.GuideDiscountAmount = 0m;
            row.GuidePriceDifference = 0m;
            row.TaxDebt = 0m;
            row.SocialSecurityDebt = 0m;
            var draftRoute = _routes.FirstOrDefault(route =>
                string.Equals(
                    OehsIdentityService.BuildRouteKey(
                        route.TenderNumber,
                        route.RouteNumber,
                        route.ContractorTaxOrIdentityNumber,
                        route.ContractNumber,
                        route.ProgramType),
                    row.RouteKey,
                    StringComparison.Ordinal));
            row.MinimumWageSupportEnabled =
                draftRoute is not null &&
                draftRoute.ProgramType != TransportationProgramType.BasicOrSecondary;
            row.MinimumWageSupport = 0m;
            row.InspectionPenalty = 0m;
            if (draftRoute is not null)
            {
                row.RouteName = draftRoute.Name;
                row.WorkDays = 0m;
                row.DailyPrice = draftRoute.DailyPrice;
                row.GuideDailyPrice = HasGuideStaff(draftRoute.ProgramType) ? draftRoute.GuideDailyPrice : 0m;
            }
            if (draftRoute is not null) SuggestPeriodDailyPrices(row, draftRoute);
            RestoreSavedHybridInput(row);
            row.AcceptChanges();
        });
        RefreshHybridUpdateButton();

        _lastCalculatedHistoryId = null;
        ArchiveCurrentProgressButton.Visibility = Visibility.Collapsed;
        CorrectCurrentProgressButton.Visibility = Visibility.Collapsed;
        ClearProgressValidationVisuals();
        ProgressValidationBanner.Visibility = Visibility.Collapsed;
        ProgressValidationMessageTextBlock.Text = string.Empty;
        ServiceAmountResultTextBlock.Text = FormatMoney(0m);
        GuideServiceAmountResultTextBlock.Text = FormatMoney(0m);
        TransportPriceDifferenceResultTextBlock.Text = FormatMoney(0m);
        GuidePriceDifferenceResultTextBlock.Text = FormatMoney(0m);
        CombinedPriceDifferenceResultTextBlock.Text = FormatMoney(0m);
        TotalAmountResultTextBlock.Text = FormatMoney(0m);
        VatResultTextBlock.Text = FormatMoney(0m);
        DeductionsResultTextBlock.Text = FormatMoney(0m);
        GrossResultTextBlock.Text = FormatMoney(0m);
        NetResultTextBlock.Text = FormatMoney(0m);
        NetControlResultTextBlock.Text = FormatMoney(0m);
        WithholdingResultTextBlock.Text = FormatMoney(0m);
        StampTaxResultTextBlock.Text = FormatMoney(0m);
        TaxDebtResultTextBlock.Text = FormatMoney(0m);
        SocialSecurityDebtResultTextBlock.Text = FormatMoney(0m);
        MinimumWageSupportResultTextBlock.Text = FormatMoney(0m);
        InspectionPenaltyResultTextBlock.Text = FormatMoney(0m);
        AdditionalGuaranteeResultTextBlock.Text = FormatMoney(0m);
        ProgressWorkDaysSummaryTextBlock.Text = "0";
        ProgressWorkDaysCardTextBlock.Text = "0 gÃ¼n";
        ProgressNetSummaryTextBlock.Text = FormatMoney(0m);
        ProgressCalculationSummaryTextBlock.Text = "HAZIR";
        CalculationStatusTextBlock.Text = "Yeni ay seÃ§ildi. Bu aya ait iÅŸ gÃ¼nlerini, fiyat farklarÄ±nÄ±, iskontolarÄ± ve kesintileri yeniden girin.";
    }



    internal void UpdateAutomaticProgressNumber()
    {
        var contract = ProgressTenderListBox.SelectedItem as ContractDraftData;
        var selected = ProgressPeriodMonthComboBox.SelectedItem as ProgressPaymentMonthOption;
        var selectedRoutes = ProgressRouteComboBox.SelectedItems.OfType<RouteDraft>().ToArray();
        if (contract is null || selected is null || selectedRoutes.Length == 0)
        {
            ProgressNumberTextBox.Clear();
            return;
        }

        var routeNumbers = selectedRoutes
            .Select(route => new
            {
                Route = route,
                Number = MonthlyProgressPaymentIdentityService.SuggestNextRouteNumber(
                    _progressHistory,
                    contract.TenderNumber,
                    contract.ContractNumber,
                    route.ContractorTaxOrIdentityNumber,
                    route.RouteNumber,
                    contract.ProgramType,
                    selected.PeriodDate)
            })
            .OrderBy(x => x.Route.RouteNumber, StringComparer.OrdinalIgnoreCase)
            .ToArray();

        // A combined batch can contain routes at different points in their payment
        // history, so each route has its own Excel-compatible official number.
        ProgressNumberTextBox.Text = routeNumbers.Length == 1
            ? routeNumbers[0].Number.ToString(CultureInfo.CurrentCulture)
            : string.Join(" â€¢ ", routeNumbers.Select(x => $"{x.Route.RouteNumber}: {x.Number}"));
    }



    internal void SelectProgressPeriod(DateOnly? periodDate)
    {
        var options = ProgressPeriodMonthComboBox.ItemsSource as IEnumerable<ProgressPaymentMonthOption>
                      ?? Array.Empty<ProgressPaymentMonthOption>();
        ProgressPeriodMonthComboBox.SelectedItem = periodDate.HasValue
            ? ProgressPaymentMonthService.FindForPeriod(options, periodDate.Value)
            : null;
    }



    internal void UpdateProgressContractorAndRoutes(ContractDraftData? contract, bool preserveSelection = true)
    {
        UpdateProgressProgramTypeFields(contract);
        UpdateProgressPeriodOptions(contract, preserveSelection);
        if (contract is null)
        {
            _suppressSelectionEvents = true;
            try
            {
                ProgressContractorComboBox.ItemsSource = Array.Empty<ContractorDraft>();
                ProgressContractorComboBox.SelectedItem = null;
                ProgressContractorTextBlock.Text = "Firma seÃ§iniz";
                ProgressRouteComboBox.ItemsSource = Array.Empty<RouteDraft>();
                ProgressRouteComboBox.SelectedItems.Clear();
                ProgressRouteRelationTextBlock.Text = "Ä°hale, sÃ¶zleÅŸme, firma ve hat seÃ§iniz.";
            }
            finally
            {
                _suppressSelectionEvents = false;
            }
            UpdateMultiRouteDraftRows();
            UpdateProgressRouteDefaults();
            return;
        }

        var contractRoutes = _routes.Where(x => IsRouteForContract(x, contract)).ToArray();
        // Do not silently treat routes without a tax/identity number as eligible for
        // contractor selection: matching by a blank identifier could mix businesses.
        // Keep them out of the payment selection until their identity data is fixed,
        // and explicitly disclose the excluded count in the UI below.
        var routesMissingContractorIdentity = contractRoutes.Count(x =>
            string.IsNullOrWhiteSpace(x.ContractorTaxOrIdentityNumber));
        var previousContractor = preserveSelection
            ? ProgressContractorComboBox.SelectedItem as ContractorDraft
            : null;
        var firms = contractRoutes
            .Where(x => !string.IsNullOrWhiteSpace(x.ContractorTaxOrIdentityNumber))
            .GroupBy(x => OehsIdentityService.NormalizeIdentity(x.ContractorTaxOrIdentityNumber), StringComparer.Ordinal)
            .Select(group =>
            {
                var route = group.First();
                return _contractors.FirstOrDefault(x =>
                           x.ProgramType == contract.ProgramType &&
                           string.Equals(
                               OehsIdentityService.NormalizeIdentity(x.TaxOrIdentityNumber),
                               group.Key,
                               StringComparison.Ordinal))
                       ?? new ContractorDraft(
                           string.IsNullOrWhiteSpace(route.ContractorName) ? "Firma adÄ± tanÄ±mlanmamÄ±ÅŸ" : route.ContractorName,
                           route.ContractorTaxOrIdentityNumber,
                           ProgramType: route.ProgramType);
            })
            .OrderBy(x => x.Name, StringComparer.CurrentCultureIgnoreCase)
            .ToArray();

        _suppressSelectionEvents = true;
        try
        {
            ProgressContractorComboBox.ItemsSource = firms;
            var matchedPrevious = previousContractor is null
                ? null
                : firms.FirstOrDefault(x => string.Equals(
                    OehsIdentityService.NormalizeIdentity(x.TaxOrIdentityNumber),
                    OehsIdentityService.NormalizeIdentity(previousContractor.TaxOrIdentityNumber),
                    StringComparison.Ordinal));
            ProgressContractorComboBox.SelectedItem = matchedPrevious
                ?? (firms.Length == 1 ? firms[0] : null);

            var selectedFirm = ProgressContractorComboBox.SelectedItem as ContractorDraft;
            var visibleRoutes = selectedFirm is null
                ? Array.Empty<RouteDraft>()
                : contractRoutes.Where(x => string.Equals(
                    OehsIdentityService.NormalizeIdentity(x.ContractorTaxOrIdentityNumber),
                    OehsIdentityService.NormalizeIdentity(selectedFirm.TaxOrIdentityNumber),
                    StringComparison.Ordinal)).ToArray();

            var previousSelectedKeys = preserveSelection
                ? ProgressRouteComboBox.SelectedItems.OfType<RouteDraft>()
                    .Select(x => OehsIdentityService.BuildRouteKey(
                        x.TenderNumber, x.RouteNumber, x.ContractorTaxOrIdentityNumber, x.ContractNumber, x.ProgramType))
                    .ToHashSet(StringComparer.Ordinal)
                : new HashSet<string>(StringComparer.Ordinal);

            ProgressRouteComboBox.ItemsSource = visibleRoutes;
            ProgressRouteComboBox.SelectedItems.Clear();
            foreach (var route in visibleRoutes)
            {
                var key = OehsIdentityService.BuildRouteKey(
                    route.TenderNumber, route.RouteNumber, route.ContractorTaxOrIdentityNumber, route.ContractNumber, route.ProgramType);
                if (previousSelectedKeys.Contains(key))
                    ProgressRouteComboBox.SelectedItems.Add(route);
            }
            ProgressContractorTextBlock.Text = selectedFirm is null
                ? (firms.Length == 0 ? "Bu sÃ¶zleÅŸmede firmaya baÄŸlÄ± hat bulunamadÄ±." : "Devam etmek iÃ§in firmayÄ± seÃ§in.")
                : $"{selectedFirm.Name} â€¢ {visibleRoutes.Length} hat";
            var routeSelectionMessage = selectedFirm is null
                ? (firms.Length == 0 ? "Vergi/T.C. kimlik numarasÄ± doÄŸrulanmÄ±ÅŸ firma bulunamadÄ±." : "Ã–nce yÃ¼klenici firmayÄ± seÃ§iniz.")
                : visibleRoutes.Length == 0 ? "Bu firmaya baÄŸlÄ± hat bulunamadÄ±." : "YalnÄ±zca seÃ§ilen firmaya ait hatlar listeleniyor.";
            ProgressRouteRelationTextBlock.Text = routesMissingContractorIdentity > 0
                ? $"{routeSelectionMessage} UYARI: {routesMissingContractorIdentity} hat firma vergi/T.C. kimlik numarasÄ± eksik olduÄŸu iÃ§in seÃ§ime alÄ±nmadÄ±; Ã¶deme Ã¶ncesi hat kaydÄ±nÄ± dÃ¼zeltin."
                : routeSelectionMessage;
        }
        finally
        {
            _suppressSelectionEvents = false;
        }

        UpdateMultiRouteDraftRows();
        UpdateProgressRouteDefaults();
    }



    internal void ProgressContractorComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!IsInitialized || _suppressSelectionEvents || IsArchiveEditing)
            return;

        var contract = ProgressTenderListBox.SelectedItem as ContractDraftData;
        var contractor = ProgressContractorComboBox.SelectedItem as ContractorDraft;
        var previousKeys = ProgressRouteComboBox.SelectedItems.OfType<RouteDraft>()
            .Select(x => OehsIdentityService.BuildRouteKey(
                x.TenderNumber, x.RouteNumber, x.ContractorTaxOrIdentityNumber, x.ContractNumber, x.ProgramType))
            .ToHashSet(StringComparer.Ordinal);

        var routes = contract is null || contractor is null
            ? Array.Empty<RouteDraft>()
            : _routes.Where(x =>
                IsRouteForContract(x, contract) &&
                string.Equals(
                    OehsIdentityService.NormalizeIdentity(x.ContractorTaxOrIdentityNumber),
                    OehsIdentityService.NormalizeIdentity(contractor.TaxOrIdentityNumber),
                    StringComparison.Ordinal)).ToArray();

        _suppressSelectionEvents = true;
        try
        {
            ProgressRouteComboBox.ItemsSource = routes;
            ProgressRouteComboBox.SelectedItems.Clear();
            foreach (var route in routes)
            {
                var key = OehsIdentityService.BuildRouteKey(
                    route.TenderNumber, route.RouteNumber, route.ContractorTaxOrIdentityNumber, route.ContractNumber, route.ProgramType);
                if (previousKeys.Contains(key))
                    ProgressRouteComboBox.SelectedItems.Add(route);
            }
            ProgressContractorTextBlock.Text = contractor is null
                ? "Devam etmek iÃ§in firmayÄ± seÃ§in."
                : $"{contractor.Name} â€¢ {routes.Length} hat";
            ProgressRouteRelationTextBlock.Text = contractor is null
                ? "Ã–nce yÃ¼klenici firmayÄ± seÃ§iniz."
                : routes.Length == 0 ? "Bu firmaya baÄŸlÄ± hat bulunamadÄ±." : "YalnÄ±zca seÃ§ilen firmaya ait hatlar listeleniyor.";
        }
        finally
        {
            _suppressSelectionEvents = false;
        }

        UpdateMultiRouteDraftRows();
        UpdateProgressRouteDefaults();
    }


internal void ResetPaymentPresentation()
{
        CalculateProgressButton.Content = "HAKEDÄ°Å HESAPLA/KAYDET";
        CancelProgressEditButton.Visibility = Visibility.Collapsed;
        ProgressEditorTitleTextBlock.Text = "DÃ–NEM HESAP BÄ°LGÄ°LERÄ°";
        ProgressTenderListBox.IsEnabled = true;
        ProgressRouteComboBox.IsEnabled = true;

}

    internal PaymentEditorInput ReadCorrectionInput()=>new(
        new EditorFieldValue(WorkDaysTextBox.Text),
        new EditorFieldValue(DailyPriceTextBox.Text),
        new EditorFieldValue(GuideWorkDaysTextBox.Text),
        new EditorFieldValue(GuideDailyPriceTextBox.Text),
        new EditorFieldValue(DiscountTextBox.Text),
        new EditorFieldValue(GuideDiscountTextBox.Text),
        new EditorFieldValue(PriceDifferenceTextBox.Text),
        new EditorFieldValue(GuidePriceDifferenceTextBox.Text),
        new EditorFieldValue(TaxDebtTextBox.Text),
        new EditorFieldValue(SocialSecurityDebtTextBox.Text),
        new EditorFieldValue(MinimumWageSupportTextBox.Text),
        new EditorFieldValue(InspectionPenaltyTextBox.Text),
        new EditorFieldValue(ProgressNumberTextBox.Text),
        new EditorFieldValue(SelectedItem:ProgressPeriodMonthComboBox.SelectedItem as ProgressPaymentMonthOption));
    internal void ClearArchivedPaymentInputs() { _editingHistoryId=null;ClearProgressEntryFields();CalculationStatusTextBlock.Text="ArÅŸiv hakediÅŸi gÃ¼ncellendi; giriÅŸ alanlarÄ± temizlendi."; }
    internal IEnumerable<string?> PaymentAmountFields() => new[]
    {
        WorkDaysTextBox.Text,GuideWorkDaysTextBox.Text,PriceDifferenceTextBox.Text,DailyPriceTextBox.Text,
        GuideDailyPriceTextBox.Text,GuidePriceDifferenceTextBox.Text,DiscountTextBox.Text,GuideDiscountTextBox.Text,
        TaxDebtTextBox.Text,SocialSecurityDebtTextBox.Text,MinimumWageSupportTextBox.Text,InspectionPenaltyTextBox.Text
    };
}

