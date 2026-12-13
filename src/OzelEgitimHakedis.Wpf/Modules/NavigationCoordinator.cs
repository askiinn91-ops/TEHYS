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
internal sealed class NavigationCoordinator
{
    private readonly INavigationView _view;
    private readonly INavigationState _state;
    private readonly WorkspaceNotifications _notifications;
    internal NavigationCapabilities Capabilities {private get;set;}=null!;
    internal NavigationCoordinator(INavigationView view,INavigationState state,WorkspaceNotifications notifications) {_view=view;_state=state;_notifications=notifications;}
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
    private bool IsArchiveCorrection {get=>_state.IsArchiveCorrection;}
    private ArchiveCorrectionSection _archiveCorrectionSection {get=>_state._archiveCorrectionSection;set=>_state._archiveCorrectionSection=value;}
    private bool _operationsReady {get=>_state._operationsReady;set=>_state._operationsReady=value;}
    private void LoadSignatoriesIntoFields() => Capabilities.LoadSignatoriesIntoFields();
    private void RefreshCalculationTraceLive() => Capabilities.RefreshCalculationTraceLive();
    private void SelectRecordsSection(string page) => Capabilities.SelectRecordsSection(page);

    internal bool TryNavigate(string page)
    {
        if (IsArchiveCorrection)
        {
            var correctionPage = _archiveCorrectionSection switch
            {
                ArchiveCorrectionSection.Contract => "Contract",
                ArchiveCorrectionSection.Contractor => "Contractors",
                ArchiveCorrectionSection.Route => "Lines",
                ArchiveCorrectionSection.ProgressPayment => "Progress",
                _ => string.Empty
            };

            if (!string.Equals(page, correctionPage, StringComparison.Ordinal) &&
                !(correctionPage == "Progress" && page == "Trace"))
            {
                NightMessageBox.Show(
                    "Arşiv düzeltmesi devam ediyor. Önce DÜZENLEME İPTAL veya düzenleme kaydetme işlemini tamamlayın.",
                    "OEHS — Düzenleme Devam Ediyor",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return false;
            }
        }

        if (page == "Signatories" && _operationsReady)
        {
            try
            {
                LoadSignatoriesIntoFields();
            }
            catch (Exception ex)
            {
                NightMessageBox.Show(
                    ex.Message,
                    "OEHS — İmzacı Ayarları Okunamadı",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                return false;
            }
        }

        return true;
    }


    internal void AfterNavigation(string page)
    {
        SelectRecordsSection(page);
        if(page=="Trace"&&_operationsReady)RefreshCalculationTraceLive();
    }

}
