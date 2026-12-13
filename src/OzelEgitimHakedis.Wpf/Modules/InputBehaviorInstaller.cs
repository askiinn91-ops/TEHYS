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
internal sealed class InputBehaviorInstaller
{
    private readonly IInputsView _view;
    private readonly IInputsState _state;
    private readonly WorkspaceNotifications _notifications;
    internal InputsCapabilities Capabilities {private get;set;}=null!;
    private System.Windows.Controls.TextBox ContractTransportDailyPriceTextBox => _view.ContractTransportDailyPriceTextBox;
    private System.Windows.Controls.TextBox ContractAmountTextBox => _view.ContractAmountTextBox;
    private System.Windows.Controls.DatePicker TenderDatePicker => _view.TenderDatePicker;
    private System.Windows.Controls.DatePicker ContractDatePicker => _view.ContractDatePicker;
    private System.Windows.Controls.ComboBox ProgressPeriodMonthComboBox => _view.ProgressPeriodMonthComboBox;
    private System.Windows.Controls.TextBox ContractWorkDaysTextBox => _view.ContractWorkDaysTextBox;
    private System.Windows.Controls.TextBox ContractorNameTextBox => _view.ContractorNameTextBox;
    private System.Windows.Controls.DatePicker EndDatePicker => _view.EndDatePicker;
    private System.Windows.Controls.TextBox ContractorBankTextBox => _view.ContractorBankTextBox;
    private System.Windows.Controls.TextBox ContractorTaxTextBox => _view.ContractorTaxTextBox;
    private System.Windows.Controls.DatePicker StartDatePicker => _view.StartDatePicker;
    private System.Windows.Controls.TextBox RouteContractAmountTextBox => _view.RouteContractAmountTextBox;
    private System.Windows.Controls.DatePicker RouteContractDatePicker => _view.RouteContractDatePicker;
    private System.Windows.Controls.TextBox RouteDailyPriceTextBox => _view.RouteDailyPriceTextBox;
    private System.Windows.Controls.TextBox RouteNameTextBox => _view.RouteNameTextBox;
    private System.Windows.Controls.CheckBox ContractorVatExemptCheckBox => _view.ContractorVatExemptCheckBox;
    private System.Windows.Controls.TextBox ContractNumberTextBox => _view.ContractNumberTextBox;
    private System.Windows.Controls.TextBox TenderNumberTextBox => _view.TenderNumberTextBox;
    private System.Windows.Controls.TextBox ProgressNumberTextBox => _view.ProgressNumberTextBox;
    private System.Windows.Controls.TextBox RouteNumberTextBox => _view.RouteNumberTextBox;
    internal InputBehaviorInstaller(IInputsView view,IInputsState state,WorkspaceNotifications notifications) {_view=view;_state=state;_notifications=notifications;}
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
    private System.Windows.Controls.TextBox DailyPriceTextBox => _view.DailyPriceTextBox;
    private System.Windows.Controls.TextBox DiscountTextBox => _view.DiscountTextBox;
    private System.Windows.Controls.TextBox GuideDailyPriceTextBox => _view.GuideDailyPriceTextBox;
    private System.Windows.Controls.TextBox GuideDiscountTextBox => _view.GuideDiscountTextBox;
    private System.Windows.Controls.TextBox GuidePriceDifferenceTextBox => _view.GuidePriceDifferenceTextBox;
    private System.Windows.Controls.TextBox GuideWorkDaysTextBox => _view.GuideWorkDaysTextBox;
    private System.Windows.Controls.TextBox InspectionPenaltyTextBox => _view.InspectionPenaltyTextBox;
    private System.Windows.Controls.TextBox MinimumWageSupportTextBox => _view.MinimumWageSupportTextBox;
    private System.Windows.Controls.TextBox PriceDifferenceTextBox => _view.PriceDifferenceTextBox;
    private System.Windows.Controls.TextBox RouteGuideDailyPriceTextBox => _view.RouteGuideDailyPriceTextBox;
    private System.Windows.Controls.TextBox SocialSecurityDebtTextBox => _view.SocialSecurityDebtTextBox;
    private System.Windows.Controls.TextBox TaxDebtTextBox => _view.TaxDebtTextBox;
    private System.Windows.Controls.TextBox WorkDaysTextBox => _view.WorkDaysTextBox;

    internal void ConfigureZeroValueInputs()
    {
        foreach (var textBox in new[]
        {
            WorkDaysTextBox,
            DailyPriceTextBox,
            GuideWorkDaysTextBox,
            GuideDailyPriceTextBox,
            GuideDiscountTextBox,
            GuidePriceDifferenceTextBox,
            TaxDebtTextBox,
            SocialSecurityDebtTextBox,
            MinimumWageSupportTextBox,
            InspectionPenaltyTextBox,
            DiscountTextBox,
            PriceDifferenceTextBox,

            RouteGuideDailyPriceTextBox
        })
        {
            textBox.GotFocus += ZeroValueTextBox_GotFocus;
        }
    }


    internal void ConfigureArchiveCorrectionChangeTracking()
    {
        foreach (var textBox in new TextBox[]
        {
            TenderNumberTextBox, ContractNumberTextBox,
            ContractAmountTextBox, ContractWorkDaysTextBox, ContractTransportDailyPriceTextBox,
            ContractorNameTextBox, ContractorTaxTextBox, ContractorBankTextBox,
            RouteNumberTextBox, RouteNameTextBox, RouteDailyPriceTextBox, RouteContractAmountTextBox,
            RouteGuideDailyPriceTextBox,
            WorkDaysTextBox, DailyPriceTextBox, GuideWorkDaysTextBox, GuideDailyPriceTextBox,
            DiscountTextBox, GuideDiscountTextBox, PriceDifferenceTextBox, GuidePriceDifferenceTextBox,
            TaxDebtTextBox, SocialSecurityDebtTextBox, MinimumWageSupportTextBox, InspectionPenaltyTextBox,
            ProgressNumberTextBox
        })
        {
            textBox.TextChanged += (_,_)=>Capabilities.InputChanged();
        }

        foreach (var datePicker in new DatePicker[]
        {
            StartDatePicker, EndDatePicker, TenderDatePicker, ContractDatePicker, RouteContractDatePicker
        })
        {
            datePicker.SelectedDateChanged += (_,_)=>Capabilities.InputChanged();
        }

        ProgressPeriodMonthComboBox.SelectionChanged += (_,_)=>Capabilities.InputChanged();
        ContractorVatExemptCheckBox.Checked += (_,_)=>Capabilities.InputChanged();
        ContractorVatExemptCheckBox.Unchecked += (_,_)=>Capabilities.InputChanged();
    }

}
