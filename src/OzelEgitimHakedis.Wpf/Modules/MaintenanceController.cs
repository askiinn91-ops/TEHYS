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
internal sealed class MaintenanceController
{
    private readonly MaintenanceLocations _locations;
    private readonly IMaintenanceView _view;
    private readonly IMaintenanceState _state;
    private readonly WorkspaceNotifications _notifications;
    internal MaintenanceCapabilities Capabilities {private get;set;}=null!;
    internal MaintenanceController(IMaintenanceView view,IMaintenanceState state,WorkspaceNotifications notifications,MaintenanceLocations? locations=null) {_view=view;_state=state;_notifications=notifications;_locations=locations??MaintenanceLocations.Current;}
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
    private WindowLayoutPreference _windowLayoutPreference {get=>_view.WindowPreference;set=>_view.WindowPreference=value;}
    private void ApplyWindowLayoutPreference(WindowLayoutPreference preference)=>Capabilities.ApplyWindowPreference(preference);
    private System.Windows.Controls.TextBlock BackupStatusText => _view.BackupStatusText;
    private System.Windows.Controls.TextBox ClosingPeriodTextBox => _view.ClosingPeriodTextBox;
    private System.Windows.Controls.TextBox NewPeriodTextBox => _view.NewPeriodTextBox;
    private System.Windows.Controls.TextBlock PeriodManagementStatusText => _view.PeriodManagementStatusText;
    private System.Windows.Controls.CheckBox PreservePeriodSettingsCheckBox => _view.PreservePeriodSettingsCheckBox;
    private System.Windows.Controls.Button StartNewPeriodButton => _view.StartNewPeriodButton;
    private bool IsArchiveEditing {get=>_state.IsArchiveEditing;}
    private MaintenanceCoordinator Maintenance {get=>_state.Maintenance;}
    private ObservableCollection<ContractorDraft> _contractors {get=>_state._contractors;}
    private ObservableCollection<ContractDraftData> _contracts {get=>_state._contracts;}
    private bool _dataLoadFailed {get=>_state._dataLoadFailed;set=>_state._dataLoadFailed=value;}
    private string? _editingContractTender {get=>_state._editingContractTender;set=>_state._editingContractTender=value;}
    private string? _editingContractorKey {get=>_state._editingContractorKey;set=>_state._editingContractorKey=value;}
    private Guid? _editingHistoryId {get=>_state._editingHistoryId;set=>_state._editingHistoryId=value;}
    private RouteDraft? _editingRoute {get=>_state._editingRoute;set=>_state._editingRoute=value;}
    private Guid? _historyCorrectionTargetId {get=>_state._historyCorrectionTargetId;set=>_state._historyCorrectionTargetId=value;}
    private ObservableCollection<MultiRoutePaymentDraftRow> _multiRoutePaymentRows {get=>_state._multiRoutePaymentRows;}
    private ObservableCollection<ProgressPaymentHistoryData> _progressHistory {get=>_state._progressHistory;}
    private ObservableCollection<RouteDraft> _routes {get=>_state._routes;}
    private void LoadPersistedData() => Capabilities.LoadPersistedData();
    private void LoadSignatoriesIntoFields() => Capabilities.LoadSignatoriesIntoFields();
    private void PopulateCalculationConstantsPanel() => Capabilities.PopulateCalculationConstantsPanel();
    private void SetHeaderSaveStatus(string status, bool isError) => Capabilities.SetHeaderSaveStatus(status, isError);
    private void UpdateContractSelectors() => Capabilities.UpdateContractSelectors();
    private void UpdateRouteSummary() => Capabilities.UpdateRouteSummary();

    internal async void BackupCreate_Click(object sender,RoutedEventArgs e)
    {
        var backupPath=Path.Combine(_locations.BackupRoot,"TamYedek",$"TEHYS-{DateTime.Now:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}.oehs-backup.zip");
        if(Maintenance.IsBusy)return;
        await Maintenance.RunAsync(async()=>
        {
        IsEnabled=false;
        try
        {
            WindowLayoutPreferenceStore.Save(_windowLayoutPreference);
            await Task.Run(()=>BackupService().Create(backupPath));
            BackupStatusText.Text=$"Son başarılı yedek: {DateTime.Now:dd.MM.yyyy HH:mm}\n{backupPath}";
            File.WriteAllText(Path.Combine(_locations.DataRoot,"last-backup.txt"),BackupStatusText.Text);
            NightMessageBox.Show(View,"Tam yedek oluşturuldu. Kaydedilmemiş form girdileri pakete dahil değildir.","OEHS — Yedek",MessageBoxButton.OK,MessageBoxImage.Information);
        }
        catch(Exception ex) {NightMessageBox.Show(View,"Yedek oluşturulamadı:\n"+ex.Message,"TEHYS",MessageBoxButton.OK,MessageBoxImage.Error);}
        finally {IsEnabled=true;}
        });
    }


    internal bool HasOpenWorkForRestore() => Maintenance.IsBusy || MaintenanceCoordinator.HasOpenWork(
        IsArchiveEditing || _editingHistoryId.HasValue || _historyCorrectionTargetId.HasValue ||
        _editingContractTender is not null || _editingContractorKey is not null || _editingRoute is not null,
        Capabilities.ReadDefinitionFields(),
        _multiRoutePaymentRows.Count>0, PaymentAmountFields());


    internal IEnumerable<string?> PaymentAmountFields() => Capabilities.ReadPaymentAmounts();


    internal bool HasUnsavedPaymentAmounts() => MaintenanceCoordinator.HasOpenWork(false,Array.Empty<string>(),false,PaymentAmountFields());


    internal async void BackupRestore_Click(object sender,RoutedEventArgs e)
    {
        if(HasOpenWorkForRestore()) {NightMessageBox.Show(View,"Önce açık düzenlemeyi kaydedin veya formu temizleyin. Geri yükleme kaydedilmemiş girdileri değiştirebilir.","TEHYS",MessageBoxButton.OK,MessageBoxImage.Information);return;}
        var dialog=new WorkspaceOpenFileDialog {Filter="OEHS tam yedek|*.oehs-backup.zip|ZIP|*.zip"};
        if(dialog.ShowDialog(View)!=true) return;
        if(Maintenance.IsBusy)return;
        await Maintenance.RunAsync(async()=>
        {
        IsEnabled=false;
        try
        {
            var service=BackupService();var summary=await Task.Run(()=>OehsBackupService.Inspect(dialog.FileName,_locations.WorkingRoot));
            var message=$"Yedek tarihi: {summary.CreatedAt.ToLocalTime():dd.MM.yyyy HH:mm}\n"+
                $"Sözleşme: {summary.ContractCount} · Hat: {summary.RouteCount} · Hakediş: {summary.PaymentCount}\n"+
                $"Arşiv revizyonu: {summary.ArchiveCount} · PDF: {summary.PdfCount} · Dosya: {summary.FileCount}\n\n"+
                "İki programın mevcut kayıtları ve çıktı klasörü bu yedekle değiştirilecek. Önce mevcut veriler için otomatik kurtarma yedeği alınır. Devam edilsin mi?";
            if(NightMessageBox.Show(View,message,"OEHS — Yedeği incele",MessageBoxButton.YesNo,MessageBoxImage.Warning,MessageBoxResult.No)!=MessageBoxResult.Yes) return;
            var recovery=await Task.Run(()=>
            {
                if(OutputEvidenceStore.FileHash(dialog.FileName)!=summary.PackageHash) throw new IOException("İncelenen paket değişmiş. Yeniden seçin.");
                return service.Restore(dialog.FileName);
            });
            _dataLoadFailed=false;LoadPersistedData();
            if(_dataLoadFailed) throw new IOException("Geri yüklenen veri açılamadı. Kurtarma yedeği: "+recovery);
            PopulateCalculationConstantsPanel();UpdateContractSelectors();UpdateRouteSummary();
            RefreshViews(ScreenRegion.Contractors, ScreenRegion.ContractSummary, ScreenRegion.Summary, ScreenRegion.Reports, ScreenRegion.Acceptance, ScreenRegion.History, ScreenRegion.Archives, ScreenRegion.HomeOperations);
            LoadSignatoriesIntoFields();
            _windowLayoutPreference=WindowLayoutPreferenceStore.Load();ApplyWindowLayoutPreference(_windowLayoutPreference);
            RefreshPeriodManagementStatus();
            BackupStatusText.Text="Yedek geri yüklendi. Önceki verilerin kurtarma paketi:\n"+recovery;
            NightMessageBox.Show(View,BackupStatusText.Text,"OEHS — Geri yükleme",MessageBoxButton.OK,MessageBoxImage.Information);
        }
        catch(Exception ex) {NightMessageBox.Show(View,"Geri yükleme tamamlanamadı:\n"+ex.Message,"TEHYS",MessageBoxButton.OK,MessageBoxImage.Error);}
        finally {IsEnabled=true;}
        });
    }


    internal void RefreshPeriodManagementStatus()
    {
        try
        {
            ClosingPeriodTextBox.Clear();
            NewPeriodTextBox.Clear();
            StartNewPeriodButton.IsEnabled = true;
            PeriodManagementStatusText.Text = "Eski döneme dönmek için Yedeği İncele ve Geri Yükle işlemini kullanabilirsiniz.";
            var info = OehsPeriodTransitionService.ReadCurrentPeriod(_locations.DataRoot);
            if (info is null) return;
            ClosingPeriodTextBox.Text = info.CurrentPeriod;
            var start = int.Parse(info.CurrentPeriod.AsSpan(0, 4), CultureInfo.InvariantCulture);
            NewPeriodTextBox.Text = FormattableString.Invariant($"{start + 1:0000}-{start + 2:0000}");
            PeriodManagementStatusText.Text = $"Aktif dönem: {info.CurrentPeriod}\nÖnceki dönem arşivi: {info.ArchivePath}\nEski döneme dönmek için Yedeği İncele ve Geri Yükle işlemini kullanın.";
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            StartNewPeriodButton.IsEnabled = false;
            PeriodManagementStatusText.Text = "Dönem bilgisi okunamadı; yeni döneme geçiş durduruldu: " + ex.Message;
        }
    }



    internal async void StartNewPeriod_Click(object sender, RoutedEventArgs e)
    {
        if (_dataLoadFailed || HasOpenWorkForRestore())
        {
            NightMessageBox.Show(View,
                "Önce açık düzenlemeleri kaydedin veya formları temizleyin. Veri yükleme hatası varsa dönem geçişi yapılamaz.",
                "TEHYS — Dönem Yönetimi", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        var oldPeriod = ClosingPeriodTextBox.Text.Trim();
        var newPeriod = NewPeriodTextBox.Text.Trim();
        try { OehsPeriodTransitionService.ValidatePeriods(oldPeriod, newPeriod); }
        catch (ArgumentException ex)
        {
            NightMessageBox.Show(View, ex.Message, "TEHYS — Eğitim Yılını Kontrol Edin", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        var archivePath=Path.Combine(_locations.BackupRoot,"Donemler",$"TEHYS-{oldPeriod}-{DateTime.Now:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}.oehs-backup.zip");
        var preserve = PreservePeriodSettingsCheckBox.IsChecked == true;
        var confirm = $"{oldPeriod} arşivlenecek, {newPeriod} boş başlatılacak.\n\n" +
            $"İKİ TAŞIMA TÜRÜ BİRLİKTE: {_contracts.Count} ihale, {_contractors.Count} firma, {_routes.Count} hat, {_progressHistory.Count} hakediş.\n" +
            "Taslaklar, PDF'ler ve arşiv kayıtları da eski dönem yedeğinde saklanacak. Yeni dönemde hesaplama sabitleri varsayılana dönecek.\n\n" +
            (preserve ? "İmzacı ve pencere ayarları korunacak.\n" : "İmzacı ve pencere ayarları varsayılana dönecek.\n") +
            $"Arşiv: {archivePath}\n\nYedek doğrulanmadan mevcut kayıtlar kaldırılmaz. Devam edilsin mi?";
        if (NightMessageBox.Show(View, confirm, "TEHYS — Dönem Geçişini Onayla",
            MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No) != MessageBoxResult.Yes) return;

        if(Maintenance.IsBusy)return;
        await Maintenance.RunAsync(async()=>
        {
        IsEnabled = false;
        var committed = false;
        try
        {
            var service = new OehsPeriodTransitionService(_locations.DataRoot, _locations.DocumentsRoot);
            var result = await Task.Run(() => service.Start(oldPeriod, newPeriod, archivePath, preserve));
            committed = true;
            // A fresh window prevents old selections, caches or drafts from being saved into the new period.
            var nextWindow = Capabilities.CreateFreshWindow();
            if (nextWindow.LoadFailed)
            {
                nextWindow.Close();
                throw new IOException("Yeni dönem verisi açılamadı. Programı kapatıp yeniden açın. Arşiv: " + result.ArchivePath);
            }
            NightMessageBox.Show(View,
                $"{oldPeriod} arşivlendi; {newPeriod} boş olarak hazırlandı.\n\nArşiv: {result.ArchivePath}\n\nEski döneme Yedeği İncele ve Geri Yükle ile dönebilirsiniz.",
                "TEHYS — Yeni Dönem Hazır", MessageBoxButton.OK, MessageBoxImage.Information);
            Application.Current.MainWindow = nextWindow.Window;
            nextWindow.Show();
            Close();
        }
        catch (Exception ex)
        {
            // After any filesystem error require a clean reload before another save.
            _dataLoadFailed = true;
            SetHeaderSaveStatus("Kaydetme durduruldu — programı yeniden açın", isError: true);
            NightMessageBox.Show(View,
                (committed ? "Yeni dönem diskte hazır; eski ekran yeniden kullanılmayacak. Programı kapatıp yeniden açın.\n\n"
                    : "Dönem geçişi tamamlanamadı. Kayıtları ve varsa oluşturulan arşivi koruyun. Devam etmeden programı yeniden açın.\n\n") + ex.Message,
                "TEHYS — Dönem Geçişi", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally { if (!committed) IsEnabled = true; }
        });
    }

    private OehsBackupService BackupService()=>new(_locations.DataRoot,_locations.DocumentsRoot);
}
