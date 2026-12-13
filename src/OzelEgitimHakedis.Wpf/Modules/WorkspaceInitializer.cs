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
internal sealed class WorkspaceInitializer
{
    private readonly IInitializationView _view;
    private readonly IInitializationState _state;
    private readonly WorkspaceNotifications _notifications;
    internal InitializationCapabilities Capabilities {private get;set;}=null!;
    internal WorkspaceInitializer(IInitializationView view,IInitializationState state,WorkspaceNotifications notifications) {_view=view;_state=state;_notifications=notifications;}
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
    private System.Windows.Controls.DataGrid ArchiveItemsControl => _view.ArchiveItemsControl;
    private System.Windows.Controls.ItemsControl ContractorsListBox => _view.ContractorsListBox;
    private System.Windows.Controls.TextBox DiscountTextBox => _view.DiscountTextBox;
    private System.Windows.Controls.DatePicker EndDatePicker => _view.EndDatePicker;
    private System.Windows.Controls.TextBox GuideDailyPriceTextBox => _view.GuideDailyPriceTextBox;
    private System.Windows.Controls.TextBox GuideDiscountTextBox => _view.GuideDiscountTextBox;
    private System.Windows.Controls.TextBox GuidePriceDifferenceTextBox => _view.GuidePriceDifferenceTextBox;
    private System.Windows.Controls.TextBox GuideWorkDaysTextBox => _view.GuideWorkDaysTextBox;
    private System.Windows.Controls.DataGrid HistoryItemsControl => _view.HistoryItemsControl;
    private System.Windows.Controls.ComboBox HomeTenderListBox => _view.HomeTenderListBox;
    private System.Windows.Controls.TextBox InspectionPenaltyTextBox => _view.InspectionPenaltyTextBox;
    private System.Windows.Controls.TextBox MinimumWageSupportTextBox => _view.MinimumWageSupportTextBox;
    private System.Windows.Controls.DataGrid MultiRoutePaymentGrid => _view.MultiRoutePaymentGrid;
    private System.Windows.Controls.ComboBox OutputTenderListBox => _view.OutputTenderListBox;
    private System.Windows.Controls.ListBox ProgressRouteComboBox => _view.ProgressRouteComboBox;
    private System.Windows.Controls.ComboBox ProgressTenderListBox => _view.ProgressTenderListBox;
    private System.Windows.Controls.ListBox ReportItemsControl => _view.ReportItemsControl;
    private System.Windows.Controls.ComboBox ReportRouteComboBox => _view.ReportRouteComboBox;
    private System.Windows.Controls.ComboBox RouteTenderListBox => _view.RouteTenderListBox;
    private System.Windows.Controls.ItemsControl RoutesListBox => _view.RoutesListBox;
    private System.Windows.Controls.TextBox SocialSecurityDebtTextBox => _view.SocialSecurityDebtTextBox;
    private System.Windows.Controls.DatePicker StartDatePicker => _view.StartDatePicker;
    private System.Windows.Controls.ItemsControl SummaryItemsControl => _view.SummaryItemsControl;
    private System.Windows.Controls.TextBox TaxDebtTextBox => _view.TaxDebtTextBox;
    private ObservableCollection<ArchiveRow> _archiveRows {get=>_state._archiveRows;}
    private ObservableCollection<ContractorDraft> _contractors {get=>_state._contractors;}
    private ObservableCollection<ContractDraftData> _contracts {get=>_state._contracts;}
    private ObservableCollection<HistoryRow> _historyRows {get=>_state._historyRows;}
    private ObservableCollection<MultiRoutePaymentDraftRow> _multiRoutePaymentRows {get=>_state._multiRoutePaymentRows;}
    private ObservableCollection<ReportRow> _reportRows {get=>_state._reportRows;}
    private ObservableCollection<RouteDraft> _routes {get=>_state._routes;}
    private ObservableCollection<SummaryRow> _summaryRows {get=>_state._summaryRows;}
    private void ClearContractFormOnly() => Capabilities.ClearContractFormOnly();
    private void ClearProgressEntryFields(bool clearTenderSelection = true) => Capabilities.ClearProgressEntryFields(clearTenderSelection);
    private void ConfigureArchiveCorrectionChangeTracking() => Capabilities.ConfigureArchiveCorrectionChangeTracking();
    private void ConfigureContractDisplay() => Capabilities.ConfigureContractDisplay();
    private void ConfigureContractValidationInputs() => Capabilities.ConfigureContractValidationInputs();
    private void ConfigureLiveCalculationTrace() => Capabilities.ConfigureLiveCalculationTrace();
    private void ConfigureZeroValueInputs() => Capabilities.ConfigureZeroValueInputs();
    private void InitializeOperations() => Capabilities.InitializeOperations();
    private void LoadPersistedData() => Capabilities.LoadPersistedData();
    private void PopulateCalculationConstantsPanel() => Capabilities.PopulateCalculationConstantsPanel();
    private void RefreshPeriodManagementStatus() => Capabilities.RefreshPeriodManagementStatus();
    private void ResetEditorUiToCreateMode() => Capabilities.ResetEditorUiToCreateMode();
    private void SetMinimumWageSupportInputMode(

        TransportationProgramType? programType,

        bool restoreSavedValue = false,

        decimal savedAmount = 0m) => Capabilities.SetMinimumWageSupportInputMode(programType, restoreSavedValue, savedAmount);
    private void UpdateContractSelectors() => Capabilities.UpdateContractSelectors();
    private void UpdateProgressRouteDefaults() => Capabilities.UpdateProgressRouteDefaults();




    internal void Initialize()
    {

        ConfigureContractDisplay();
        ResetEditorUiToCreateMode();
        ConfigureZeroValueInputs();
        ConfigureContractValidationInputs();
        ConfigureArchiveCorrectionChangeTracking();
        ConfigureLiveCalculationTrace();
        StartDatePicker.SelectedDate = DateTime.Today;
        EndDatePicker.SelectedDate = DateTime.Today;
        TaxDebtTextBox.Text = "0";
        SocialSecurityDebtTextBox.Text = "0";
        MinimumWageSupportTextBox.Text = "0";
        SetMinimumWageSupportInputMode(null);
        InspectionPenaltyTextBox.Text = "0";
        DiscountTextBox.Text = "0";
        GuideWorkDaysTextBox.Text = "0";
        GuideDailyPriceTextBox.Text = "0";
        GuideDiscountTextBox.Text = "0";
        GuidePriceDifferenceTextBox.Text = "0";
        UpdateShellText("Ana Ekran");
        RoutesListBox.ItemsSource = _routes;
        ContractorsListBox.ItemsSource = _contractors;
        HomeTenderListBox.ItemsSource = _contracts;
        RouteTenderListBox.ItemsSource = _contracts;
        ProgressTenderListBox.ItemsSource = _contracts;
        HistoryItemsControl.ItemsSource = _historyRows;
        ArchiveItemsControl.ItemsSource = _archiveRows;
        SummaryItemsControl.ItemsSource = _summaryRows;
        ReportItemsControl.ItemsSource = _reportRows;
        ProgressRouteComboBox.ItemsSource = _routes;
        MultiRoutePaymentGrid.ItemsSource = _multiRoutePaymentRows;
        ReportRouteComboBox.ItemsSource = _routes;
        OutputTenderListBox.ItemsSource = _contracts;
        LoadPersistedData();
        PopulateCalculationConstantsPanel();

        UpdateContractSelectors();
        if (_routes.Count > 0)
            ReportRouteComboBox.SelectedIndex = 0;

        RefreshViews(ScreenRegion.RouteSummary, ScreenRegion.Contractors, ScreenRegion.ContractSummary, ScreenRegion.HomeSummary);
        UpdateProgressRouteDefaults();
        RefreshViews(ScreenRegion.History, ScreenRegion.Summary, ScreenRegion.Reports, ScreenRegion.Acceptance, ScreenRegion.Archives);
        
        // Açılışta kayıtlı veriler yalnızca listelerde/özetlerde görünür; giriş formları boş başlar.
        ClearContractFormOnly();
        ClearProgressEntryFields();
        UpdateProgressRouteDefaults();
        InitializeOperations();
        RefreshPeriodManagementStatus();
    }

}
