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
internal sealed class OutputsController
{
    private readonly IOutputsView _view;
    private readonly IOutputsState _state;
    private readonly WorkspaceNotifications _notifications;
    internal OutputsCapabilities Capabilities {private get;set;}=null!;
    internal OutputsController(IOutputsView view,IOutputsState state,WorkspaceNotifications notifications) {_view=view;_state=state;_notifications=notifications;}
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
    private System.Windows.Controls.TextBlock AcceptanceContractTextBlock => _view.AcceptanceContractTextBlock;
    private System.Windows.Controls.TextBlock AcceptanceDetailTextBlock => _view.AcceptanceDetailTextBlock;
    private System.Windows.Controls.TextBlock AcceptanceNetTextBlock => _view.AcceptanceNetTextBlock;
    private System.Windows.Controls.TextBlock AcceptanceProgressTextBlock => _view.AcceptanceProgressTextBlock;
    private System.Windows.Controls.TextBlock CalculationStatusTextBlock => _view.CalculationStatusTextBlock;
    private System.Windows.Controls.Button OpenReportsFolderButton => _view.OpenReportsFolderButton;
    private System.Windows.Controls.ComboBox OutputTenderListBox => _view.OutputTenderListBox;
    private System.Windows.Controls.Button PrintReportsButton => _view.PrintReportsButton;
    private System.Windows.Controls.ListBox ProgressRouteComboBox => _view.ProgressRouteComboBox;
    private System.Windows.Controls.ComboBox ProgressTenderListBox => _view.ProgressTenderListBox;
    private System.Windows.Controls.TextBlock ReportCountTextBlock => _view.ReportCountTextBlock;
    private System.Windows.Controls.TextBlock ReportDetailMetaTextBlock => _view.ReportDetailMetaTextBlock;
    private System.Windows.Controls.TextBlock ReportDetailTitleTextBlock => _view.ReportDetailTitleTextBlock;
    private System.Windows.Controls.Border ReportEmptyStateBorder => _view.ReportEmptyStateBorder;
    private System.Windows.Controls.TextBlock ReportEmptyStateTextBlock => _view.ReportEmptyStateTextBlock;
    private System.Windows.Controls.TextBlock ReportGrossTextBlock => _view.ReportGrossTextBlock;
    private System.Windows.Controls.ListBox ReportItemsControl => _view.ReportItemsControl;
    private System.Windows.Controls.TextBlock ReportNetTextBlock => _view.ReportNetTextBlock;
    private System.Windows.Controls.TextBlock ReportOperationStatusTextBlock => _view.ReportOperationStatusTextBlock;
    private System.Windows.Controls.TextBlock ReportPdfTargetTextBlock => _view.ReportPdfTargetTextBlock;
    private System.Windows.Controls.Border ReportReadinessBorder => _view.ReportReadinessBorder;
    private System.Windows.Controls.TextBlock ReportReadinessTextBlock => _view.ReportReadinessTextBlock;
    private System.Windows.Controls.ComboBox ReportRouteComboBox => _view.ReportRouteComboBox;
    private System.Windows.Controls.Button SaveReportsPdfsButton => _view.SaveReportsPdfsButton;
    private System.Windows.Controls.TextBlock ServiceReportSheetNameTextBlock => _view.ServiceReportSheetNameTextBlock;
    private System.Windows.Controls.TextBlock SummaryCountTextBlock => _view.SummaryCountTextBlock;
    private System.Windows.Controls.Border SummaryEmptyStateBorder => _view.SummaryEmptyStateBorder;
    private System.Windows.Controls.TextBlock SummaryGrossTotalTextBlock => _view.SummaryGrossTotalTextBlock;
    private System.Windows.Controls.TextBlock SummaryLatestPeriodTextBlock => _view.SummaryLatestPeriodTextBlock;
    private System.Windows.Controls.TextBlock SummaryNetTotalTextBlock => _view.SummaryNetTotalTextBlock;
    private System.Windows.Controls.TextBlock SummaryOtherDeductionsTextBlock => _view.SummaryOtherDeductionsTextBlock;
    private System.Windows.Controls.TextBlock SummaryStampTextBlock => _view.SummaryStampTextBlock;
    private System.Windows.Controls.TextBlock SummaryWithholdingTextBlock => _view.SummaryWithholdingTextBlock;
    private OutputWorkspaceViewModel<ReportRow, SummaryRow> OutputWorkspace {get=>_state.OutputWorkspace;}
    private ApplicationSession<RouteDraft, ContractorDraft> Session {get=>_state.Session;}
    private OehsProgramScopedApplicationDataStore _dataStore {get=>_state._dataStore;set=>_state._dataStore=value;}
    private ProgressPaymentHistoryData? _homeOutputPayment {get=>_state._homeOutputPayment;set=>_state._homeOutputPayment=value;}
    private ObservableCollection<ProgressPaymentHistoryData> _progressHistory {get=>_state._progressHistory;}
    private ObservableCollection<ReportRow> _reportRows {get=>_state._reportRows;}
    private ObservableCollection<RouteDraft> _routes {get=>_state._routes;}
    private ObservableCollection<SummaryRow> _summaryRows {get=>_state._summaryRows;}
    private bool _suppressSelectionEvents {get=>_state._suppressSelectionEvents;set=>_state._suppressSelectionEvents=value;}
    private TransportationProgramType GetSelectedTransportationProgramType() => Capabilities.GetSelectedTransportationProgramType();
    private bool IsRouteForContract(RouteDraft route, ContractDraftData contract) => Capabilities.IsRouteForContract(route, contract);
    private IReadOnlyList<PaymentIssue> PaymentIssues(ProgressPaymentHistoryData payment) => Capabilities.PaymentIssues(payment);
    private void RefreshHomeOperations() => Capabilities.RefreshHomeOperations();

    internal void UpdateAcceptanceView()
    {
        if (_dataStore is null)
            return;

        if (AcceptanceContractTextBlock is null)
            return;

        if (_progressHistory.Count == 0)
        {
            AcceptanceContractTextBlock.Text = "Kayıt yok";
            AcceptanceProgressTextBlock.Text = "Kayıt yok";
            AcceptanceNetTextBlock.Text = FormatMoney(0);
            AcceptanceDetailTextBlock.Text = "Sözleşme ve hakediş kaydı oluşturulduğunda bilgiler burada görünür.";
            return;
        }

        var selectedRoute = ReportRouteComboBox.SelectedItem as RouteDraft;
        var latest = _progressHistory
            .Where(x => selectedRoute is null ||
                        (string.Equals(x.TenderNumber, selectedRoute.TenderNumber, StringComparison.OrdinalIgnoreCase) &&
                         string.Equals(x.ContractNumber, selectedRoute.ContractNumber, StringComparison.OrdinalIgnoreCase) &&
                         string.Equals(x.RouteNumber, selectedRoute.RouteNumber, StringComparison.OrdinalIgnoreCase) &&
                         string.Equals(
                        OehsIdentityService.NormalizeIdentity(x.ContractorTaxOrIdentityNumber),
                        OehsIdentityService.NormalizeIdentity(selectedRoute.ContractorTaxOrIdentityNumber),
                        StringComparison.Ordinal)))
            .OrderByDescending(x => x.PeriodDate ?? DateOnly.MinValue)
            .ThenByDescending(x => x.CreatedAt)
            .FirstOrDefault();

        if (latest is null)
        {
            AcceptanceContractTextBlock.Text = "Kayıt yok";
            AcceptanceProgressTextBlock.Text = "Kayıt yok";
            AcceptanceNetTextBlock.Text = FormatMoney(0);
            AcceptanceDetailTextBlock.Text = selectedRoute is null
                ? "Hakediş kaydı oluşturulduğunda bilgiler burada görünür."
                : "Seçilen hat için henüz hakediş kaydı yok.";
            return;
        }

        AcceptanceContractTextBlock.Text = string.IsNullOrWhiteSpace(latest.ContractorName)
            ? (string.IsNullOrWhiteSpace(CurrentContractorName) ? "Sözleşme bilgisi" : CurrentContractorName.Trim())
            : latest.ContractorName.Trim();

        AcceptanceProgressTextBlock.Text = latest.ProgressPaymentNumber.HasValue
            ? $"Hakediş No {latest.ProgressPaymentNumber.Value}"
            : "Son hakediş";

        AcceptanceNetTextBlock.Text = FormatMoney(latest.Calculation.NetPayable);

        var period = latest.PeriodDate.HasValue
            ? latest.PeriodDate.Value.ToString("dd.MM.yyyy", CultureInfo.CurrentCulture)
            : "-";

        AcceptanceDetailTextBlock.Text =
            $"Dönem: {period} • Brüt: {FormatMoney(latest.Calculation.GrossAmount)} • " +
            $"Net: {FormatMoney(latest.Calculation.NetPayable)} • " +
            $"Toplam kesinti: {FormatMoney(latest.Calculation.TotalDeductions)}";
    }



    internal void ShowPdfSaveInfoDialog(string targetFolder, string fileName, string targetPath)
    {
        var dialog = new Window
        {
            Title = "OEHS — PDF Kayıt Bilgisi",
            Owner = View,
            Width = 680,
            Height = fileName.Contains(Environment.NewLine, StringComparison.Ordinal) ? 470 : 390,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            ResizeMode = ResizeMode.NoResize,
            Background = NightTheme.Surface
        };

        var panel = new StackPanel { Margin = new Thickness(24) };
        panel.Children.Add(new TextBlock
        {
            Text = "PDF BAŞARIYLA KAYDEDİLDİ",
            FontSize = 20,
            FontWeight = FontWeights.Bold,
            Foreground = NightTheme.Text
        });
        panel.Children.Add(new TextBlock
        {
            Text = fileName.Contains(Environment.NewLine, StringComparison.Ordinal)
                ? "Dört resmî belge tek PDF dosyasında oluşturuldu. Yazıcı kullanılmadı; dosyalar vektör tabanlı belge motoruyla OEHS kayıt klasörüne kaydedildi."
                : "Dört belge belirtilen sırayla tek PDF dosyasında oluşturuldu. Bu işlemde yazıcı kullanılmadı; dosya doğrudan OEHS kayıt klasörüne kaydedildi.",
            FontSize = 13.5,
            Foreground = NightTheme.Muted,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 8, 0, 16)
        });
        panel.Children.Add(new TextBlock
        {
            Text = "KAYIT KLASÖRÜ",
            FontSize = 12,
            FontWeight = FontWeights.Bold,
            Foreground = NightTheme.Accent
        });
        panel.Children.Add(new TextBlock
        {
            Text = targetFolder,
            FontSize = 13.5,
            Foreground = NightTheme.Text,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 4, 0, 12)
        });
        panel.Children.Add(new TextBlock
        {
            Text = fileName.Contains(Environment.NewLine, StringComparison.Ordinal) ? "OLUŞTURULAN PDF DOSYALARI" : "ÖNERİLEN DOSYA ADI",
            FontSize = 12,
            FontWeight = FontWeights.Bold,
            Foreground = NightTheme.Accent
        });
        panel.Children.Add(new TextBlock
        {
            Text = fileName,
            FontSize = 14,
            FontWeight = FontWeights.SemiBold,
            Foreground = NightTheme.Text,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 4, 0, 18)
        });

        panel.Children.Add(new TextBlock
        {
            Text = fileName.Contains(Environment.NewLine, StringComparison.Ordinal)
                ? $"İlk PDF dosyası: {targetPath}"
                : $"Oluşturulan dosya: {targetPath}",
            FontSize = 11.5,
            Foreground = NightTheme.Muted,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 0, 0, 18)
        });

        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        var okButton = new Button
        {
            Content = "TAMAM",
            Width = 120,
            Height = 42,
            Style = (Style)FindResource("ModernButton")
        };
        okButton.Click += (_, _) =>
        {
            dialog.DialogResult = true;
            dialog.Close();
        };

        buttons.Children.Add(okButton);
        panel.Children.Add(buttons);

        dialog.Content = panel;
        dialog.ShowDialog();
        try
        {
            Process.Start(new ProcessStartInfo { FileName = targetFolder, UseShellExecute = true });
        }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException or IOException or UnauthorizedAccessException)
        {
            NightMessageBox.Show(View,
                $"PDF kaydedildi; ancak kayıt klasörü açılamadı.\n\n{targetFolder}\n\n{ex.Message}",
                "TEHYS — Klasör Açılamadı", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }


    internal ProgressPaymentHistoryData[] GetOutputBatchPayments(ProgressPaymentHistoryData selected) =>
        OutputScreenModel.BatchMembers(_progressHistory, selected);



    internal OehsOfficialDocumentContext? BuildSelectedOfficialDocumentContext()
    {
        if (_homeOutputPayment is null && !EnsureRouteForOutput()) return null;
        var latest = _homeOutputPayment ?? GetSelectedOutputPayment();
        if (latest is null || GetOutputBatchPayments(latest).Any(payment=>!EnsurePaymentPreflight(payment))) return null;
        return BuildOfficialDocumentContextForPayment(latest);
    }



    internal OehsOfficialDocumentContext? BuildOfficialDocumentContextForPayment(ProgressPaymentHistoryData latest)
    {
        return OfficialDocumentContextBuilder.BuildCombined(
            Session.Capture(null, ToRouteData, ToContractorData), latest,
            OehsOfficialDocumentSettingsStore.Load(), DateOnly.FromDateTime(DateTime.Today));
    }



    internal OehsOfficialDocumentContext? BuildSingleRouteDocumentContext(ProgressPaymentHistoryData latest)
    {
        return OfficialDocumentContextBuilder.BuildSingle(
            Session.Capture(null, ToRouteData, ToContractorData), latest,
            OehsOfficialDocumentSettingsStore.Load(), DateOnly.FromDateTime(DateTime.Today));
    }



    internal FixedDocument? BuildSelectedRouteOutputDocument()
    {
        var context = BuildSelectedOfficialDocumentContext();
        return context is null ? null : OfficialPdfPublicationService.Prepare(context);
    }



    internal void PrintAllRouteDocumentsButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var document = BuildSelectedRouteOutputDocument();
            if (document is null)
                return;

            var dialog = new PrintDialog();
            if (!WorkspacePrinting.ConfirmPhysicalQueue(dialog))
                return;

            var paginator = ((IDocumentPaginatorSource)document).DocumentPaginator;
            paginator.ComputePageCount();
            dialog.PrintDocument(paginator, "OEHS Hakediş Belgeleri");
        }
        catch (Exception ex)
        {
            NightMessageBox.Show(
                $"Yazdırma işlemi başlatılamadı.\n\n{ex.Message}",
                "OEHS — Yazdırma",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }



    internal bool EnsureRouteForOutput()
    {
        if (GetSelectedOutputPayment() is not null) return true;
        UpdateReportView();
        ShowOutputStatus("İhale, yüklenici ve hakediş seçimini kontrol edin. Kayıt güncellendiyse bilgileri tekrar doğrulayıp işlemi yineleyin.", warning: true);
        return false;
    }



    internal void CreateSaveAllRouteDocumentsButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var context = BuildSelectedOfficialDocumentContext();
            if (context is null) return;
            var latest = _homeOutputPayment ?? GetSelectedOutputPayment();
            if (latest is null) return;
            var targetFolder = OehsOutputPathService.BuildOfficialPdfDirectory(OehsRuntimePaths.DesktopRoot, latest);
            Directory.CreateDirectory(targetFolder);

            var document = OfficialPdfPublicationService.Prepare(context);

            var targetPaths = new[] { OehsOutputPathService.BuildPaymentDocumentsPdfFilePath(OehsRuntimePaths.DesktopRoot, latest) };

            var existingPaths = targetPaths.Where(File.Exists).ToArray();
            if (existingPaths.Length > 0)
            {
                var existingNames = string.Join(
                    Environment.NewLine,
                    existingPaths.Select(Path.GetFileName));

                var choice = NightMessageBox.Show(
                    View,
                    "Bu hakediş için aynı isimde PDF dosyaları zaten var. Onay verirsen yalnızca listelenen mevcut dosyalar yenileriyle değiştirilecek. Devam etmeden önce var olan dosyaların yedeği geçici olarak alınacak.\n\n" +
                    existingNames +
                    "\n\nMevcut PDF dosyalarının üzerine yazılsın mı?",
                    "OEHS — Mevcut PDF Dosyaları",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning,
                    MessageBoxResult.No);

                if (choice != MessageBoxResult.Yes)
                    return;
            }

            var publication = new OfficialPdfPublicationService().Publish(
                document, targetPaths[0], OehsRuntimePaths.WorkingFolderPath,
                paths =>
                {
                    foreach (var member in GetOutputBatchPayments(latest))
                    {
                        SaveRouteDocumentsArchiveMetadata(member, paths);
                        OutputEvidenceStore.Save(OehsRuntimePaths.DesktopRoot, member.Id,
                            BuildOutputFingerprint(context), paths, member.Input.ProgramType);
                    }
                    RefreshHomeOperations();
                });
            var metadataSaved = publication.MetadataSaved;
            var metadataError = publication.MetadataError;

            CalculationStatusTextBlock.Text =
                $"Dört sayfalı tek PDF oluşturuldu: {Path.GetFileName(targetPaths[0])}.";

            if (!metadataSaved)
            {
                NightMessageBox.Show(
                    View,
                    "Dört sayfalı PDF oluşturuldu; ancak arşiv bilgi dosyası güncellenemedi. PDF kayıt klasöründedir. Arşiv bilgi dosyası hatası:\n\n" + metadataError,
                    "OEHS — PDF Kaydedildi, Arşiv Bilgisi Uyarısı",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }

            var savedNames = string.Join(Environment.NewLine, targetPaths.Select(Path.GetFileName));
            if (_homeOutputPayment is null)
            {
                RefreshOutputSelection(clearOperationStatus: false);
                ShowOutputStatus(metadataSaved ? "Dört sayfalı tek PDF kaydedildi."
                    : $"Dört sayfalı tek PDF kaydedildi; arşiv bilgi kaydı tamamlanamadı: {metadataError}", warning: !metadataSaved);
            }
            ShowPdfSaveInfoDialog(targetFolder, savedNames, targetPaths[0]);
        }
        catch (Exception ex)
        {
            var recoveryNote = ex is OfficialPdfPublicationException { RecoveryDirectory: { } recovery }
                ? $"\n\nGeri alma işlemi tam tamamlanamadı. Kurtarma kopyaları şu klasörde korundu:\n{recovery}"
                : string.Empty;
            if (_homeOutputPayment is null)
                ShowOutputStatus($"PDF kaydedilemedi: {ex.Message}{recoveryNote}", warning: true);
            else
                NightMessageBox.Show($"Resmî PDF belgeleri oluşturulurken hata oluştu.\n\n{ex.Message}{recoveryNote}",
                    "OEHS PDF Çıktı Hatası", MessageBoxButton.OK, MessageBoxImage.Error);
        }

    }


    internal bool EnsurePaymentPreflight(ProgressPaymentHistoryData payment)
    {
        var issues=PaymentIssues(payment);
        if(issues.Count==0) return true;
        NightMessageBox.Show(View,"Belge oluşturmadan önce şu bilgileri tamamlayın:\n\n"+string.Join("\n",issues.Select(i=>"• "+i.Message)),
            "OEHS — Belge kontrolü",MessageBoxButton.OK,MessageBoxImage.Information);
        return false;
    }


    internal bool HasCurrentOutput(ProgressPaymentHistoryData payment)
    {
        try
        {
            var context=BuildOfficialDocumentContextForPayment(payment);
            return context is not null && OutputEvidenceStore.IsCurrent(OehsRuntimePaths.DesktopRoot,payment.Id,BuildOutputFingerprint(context),payment.Input.ProgramType);
        }
        catch(Exception ex) when(ex is IOException or UnauthorizedAccessException or JsonException or InvalidOperationException) {return false;}
    }


    internal bool _outputRefreshing { get => OutputWorkspace.IsRefreshing; set => OutputWorkspace.IsRefreshing=value; }



    internal bool TryGetOutputRoute(out RouteDraft? route)
    {
        route = ReportRouteComboBox.SelectedItem as RouteDraft;
        return route is not null && OutputTenderListBox.SelectedItem is ContractDraftData contract && IsRouteForContract(route, contract);
    }



    internal ProgressPaymentHistoryData? GetSelectedOutputPayment()
    {
        if (!TryGetOutputRoute(out var route) || ReportItemsControl.SelectedItem is not ReportRow row) return null;
        var current = _progressHistory.FirstOrDefault(payment => payment.Id == row.Payment.Id && IsOutputPaymentForRoute(payment, route!));
        return current == row.Payment ? current : null;
    }



    internal void RefreshOutputRecords()
    {
        if (_outputRefreshing) return;
        _outputRefreshing = true;
        try
        {
            var previous = (ReportItemsControl.SelectedItem as ReportRow)?.Payment;
            ReportItemsControl.ItemsSource = _reportRows;
            _reportRows.Clear();
            foreach (var record in OutputScreenModel.Records(GetSelectedRoutePayments()))
            {
                var payment = record.Payment;
                var title = $"Hakediş No {payment.ProgressPaymentNumber?.ToString(CultureInfo.CurrentCulture) ?? "—"}";
                _reportRows.Add(new ReportRow(payment, title, OutputPeriodText(payment), FormatMoney(record.Gross), FormatMoney(record.Net)));
            }
            ReportItemsControl.SelectedItem = _reportRows.FirstOrDefault(row => previous is not null && row.Payment.Id == previous.Id && row.Payment.Input.ProgramType == previous.Input.ProgramType)
                ?? _reportRows.FirstOrDefault();
        }
        finally { _outputRefreshing = false; }
        RefreshOutputSelection();
    }



    internal void ReportPayment_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (IsInitialized && !_outputRefreshing && !_suppressSelectionEvents) RefreshOutputSelection();
    }



    internal void RefreshOutputSelection(bool clearOperationStatus = true)
    {
        var payment = GetSelectedOutputPayment();
        ReportCountTextBlock.Text = _reportRows.Count.ToString(CultureInfo.CurrentCulture);
        ReportItemsControl.Visibility = _reportRows.Count == 0 ? Visibility.Collapsed : Visibility.Visible;
        var selectedMembers=payment is null?Array.Empty<ProgressPaymentHistoryData>():GetOutputBatchPayments(payment);
        ReportGrossTextBlock.Text = FormatMoney(selectedMembers.Sum(p=>p.Calculation.GrossAmount));
        ReportNetTextBlock.Text = FormatMoney(selectedMembers.Sum(p=>p.Calculation.NetPayable));
        ServiceReportSheetNameTextBlock.Text = OfficialTemplateProfile.For(payment?.Input.ProgramType ??
            (ReportRouteComboBox.SelectedItem as RouteDraft)?.ProgramType ?? GetSelectedTransportationProgramType()).ServiceReportSheetName;
        ReportEmptyStateBorder.Visibility = _reportRows.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        ReportEmptyStateTextBlock.Text = TryGetOutputRoute(out _) ? "Bu yükleniciye kayıtlı hakediş yok. Önce Hakediş Oluştur ekranından bir kayıt oluşturun."
            : "Kayıtları görmek için üstten ihale ve yüklenici seçin.";
        if (clearOperationStatus) ReportOperationStatusTextBlock.Text = string.Empty;

        var ready = false;
        if (payment is null)
        {
            ReportDetailTitleTextBlock.Text = "Hakediş seçilmedi";
            ReportDetailMetaTextBlock.Text = "Dönem listesinden çıktı alacağınız kaydı seçin.";
            ReportPdfTargetTextBlock.Text = "Kayıt seçildiğinde PDF klasörü burada gösterilir.";
            ReportPdfTargetTextBlock.ToolTip = null;
            ReportReadinessBorder.Background = Brushes.AliceBlue;
            ReportReadinessTextBlock.Foreground = Brushes.SlateGray;
            ReportReadinessTextBlock.Text = "Belge işlemleri kayıt seçildiğinde kullanılabilir.";
            OpenReportsFolderButton.IsEnabled = false;
        }
        else
        {
            var issues = selectedMembers.SelectMany(PaymentIssues).Distinct().ToArray();
            ready = issues.Length == 0;
            ReportDetailTitleTextBlock.Text = $"{OutputPeriodText(payment)} • Hakediş No {payment.ProgressPaymentNumber?.ToString(CultureInfo.CurrentCulture) ?? "—"}";
            var program = payment.Input.ProgramType == TransportationProgramType.SpecialEducation ? "Özel Eğitim Taşıma" : "Temel Eğitim/Ortaöğretim Taşıma";
            ReportDetailMetaTextBlock.Text = $"{program}\nYüklenici: {payment.ContractorName ?? "—"}";
            var folder = OutputDirectoryForPayment(payment);
            ReportPdfTargetTextBlock.Text = $"Klasör: {folder}"; ReportPdfTargetTextBlock.ToolTip = folder;
            OpenReportsFolderButton.IsEnabled = Directory.Exists(folder);
            ReportReadinessBorder.Background = ready ? Brushes.Honeydew : Brushes.MistyRose;
            ReportReadinessTextBlock.Foreground = ready ? Brushes.DarkGreen : Brushes.Firebrick;
            ReportReadinessTextBlock.Text = ready ? "Seçili kayıt için dört belge hazır." : "Önce tamamlayın:\n" + string.Join("\n", issues.Select(issue => "• " + issue.Message));
        }
        PrintReportsButton.IsEnabled = SaveReportsPdfsButton.IsEnabled = ready;
    }



    internal void ShowOutputStatus(string message, bool warning = false)
    {
        ReportOperationStatusTextBlock.Text = message;
        ReportOperationStatusTextBlock.Foreground = warning ? Brushes.Gold : Brushes.LightSteelBlue;
    }



    internal void OpenReportsFolder_Click(object sender, RoutedEventArgs e)
    {
        var payment = GetSelectedOutputPayment();
        if (payment is null) { ShowOutputStatus("Önce bir hakediş kaydı seçin.", warning: true); return; }
        var folder = OutputDirectoryForPayment(payment);
        if (!Directory.Exists(folder)) { ShowOutputStatus("Bu kayıt için klasör henüz oluşturulmadı. Önce birleşik PDF'yi kaydedin.", warning: true); return; }
        try { Process.Start(new ProcessStartInfo { FileName = folder, UseShellExecute = true }); }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException)
        { ShowOutputStatus($"Klasör açılamadı: {ex.Message}", warning: true); }
    }


    internal void OutputTenderListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_suppressSelectionEvents)
            return;

        UpdateOutputRoutesForContract(OutputTenderListBox.SelectedItem as ContractDraftData);
        RefreshViews(ScreenRegion.Reports, ScreenRegion.Acceptance);
        }



    internal void UpdateOutputRoutesForContract(ContractDraftData? contract)
    {
        OutputWorkspace.Selection.ContractKey = contract is null ? null
            : OehsIdentityService.BuildContractKey(contract.TenderNumber,contract.ContractNumber,contract.ProgramType);

        var routes = contract is null
            ? Array.Empty<RouteDraft>()
            : _routes.Where(x => IsRouteForContract(x, contract))
                .GroupBy(x=>string.IsNullOrWhiteSpace(x.ContractorTaxOrIdentityNumber)?HybridRouteKey(x):OehsIdentityService.NormalizeIdentity(x.ContractorTaxOrIdentityNumber))
                .Select(g=>g.First()).ToArray();

        var previous = ReportRouteComboBox.SelectedItem as RouteDraft;
        ReportRouteComboBox.ItemsSource = routes;
        if (previous is not null)
            ReportRouteComboBox.SelectedItem = routes.FirstOrDefault(x =>
                string.Equals(x.ContractNumber, previous.ContractNumber, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(
                    OehsIdentityService.NormalizeIdentity(x.ContractorTaxOrIdentityNumber),
                    OehsIdentityService.NormalizeIdentity(previous.ContractorTaxOrIdentityNumber),
                    StringComparison.Ordinal));
        if (ReportRouteComboBox.SelectedItem is null && routes.Length > 0)
            ReportRouteComboBox.SelectedIndex = 0;
    }



    internal void ReportRouteComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!IsInitialized)
            return;

        RefreshViews(ScreenRegion.Reports, ScreenRegion.Acceptance);
        }



    internal string CurrentContractorName =>
        (ReportRouteComboBox.SelectedItem as RouteDraft)?.ContractorName
        ?? (ProgressRouteComboBox.SelectedItem as RouteDraft)?.ContractorName
        ?? string.Empty;



    internal ProgressPaymentHistoryData? GetSelectedProgressLatestPayment()
    {
        var contract = ProgressTenderListBox.SelectedItem as ContractDraftData;
        var route = ProgressRouteComboBox.SelectedItem as RouteDraft;
        if (contract is null || route is null)
            return null;

        return PaymentScreenModel.LatestForRoute(_progressHistory, contract,
            new RouteData(route.RouteNumber, route.Name, route.DailyPrice,
                TenderNumber: route.TenderNumber, ContractorTaxOrIdentityNumber: route.ContractorTaxOrIdentityNumber,
                ContractNumber: route.ContractNumber, ProgramType: route.ProgramType));
    }



    internal ProgressPaymentHistoryData? GetSelectedRouteLatestPayment() => GetSelectedRoutePayments().LastOrDefault();



    internal List<ProgressPaymentHistoryData> GetSelectedRoutePayments()
    {
        if (!TryGetOutputRoute(out var route)) return new List<ProgressPaymentHistoryData>();
        return _progressHistory.Where(payment => IsOutputPaymentForRoute(payment, route!))
            .OrderBy(payment => payment.PeriodDate ?? DateOnly.MinValue).ThenBy(payment => payment.CreatedAt).ToList();
    }


    internal void UpdateSummaryView()
    {
        _summaryRows.Clear();

        var ordered = _progressHistory
            .OrderBy(x => x.PeriodDate ?? DateOnly.MaxValue)
            .ThenBy(x => x.ProgressPaymentNumber ?? int.MaxValue)
            .ThenBy(x => x.CreatedAt)
            .ToArray();

        foreach (var item in ordered)
        {
            var title = !string.IsNullOrWhiteSpace(item.BatchDisplayName)
                ? $"{item.BatchDisplayName} • Hat {item.RouteNumber ?? "-"} • Hakediş No {item.ProgressPaymentNumber?.ToString(CultureInfo.CurrentCulture) ?? "-"}"
                : item.ProgressPaymentNumber.HasValue
                    ? $"Hakediş No {item.ProgressPaymentNumber.Value}"
                    : "Hakediş Hesaplama";

            var period = item.PeriodDate.HasValue
                ? $"Dönem: {CultureInfo.GetCultureInfo("tr-TR").TextInfo.ToTitleCase(item.PeriodDate.Value.ToString("MMMM yyyy", CultureInfo.GetCultureInfo("tr-TR")))}"
                : $"Kayıt: {item.CreatedAt:dd.MM.yyyy HH:mm}";

            _summaryRows.Add(new SummaryRow(
                title,
                period,
                FormatMoney(item.Calculation.GrossAmount),
                FormatMoney(item.Calculation.NetPayable)));
        }

        var latest = _progressHistory
            .Where(x => x.PeriodDate.HasValue)
            .OrderByDescending(x => x.PeriodDate)
            .FirstOrDefault();

        SummaryLatestPeriodTextBlock.Text = latest?.PeriodDate?.ToString("MM.yyyy", CultureInfo.CurrentCulture) ?? "—";
        SummaryCountTextBlock.Text = $"{_progressHistory.Count.ToString(CultureInfo.CurrentCulture)} hakediş";
        SummaryGrossTotalTextBlock.Text = FormatMoney(_progressHistory.Sum(x => x.Calculation.GrossAmount));
        SummaryNetTotalTextBlock.Text = FormatMoney(_progressHistory.Sum(x => x.Calculation.NetPayable));
        SummaryWithholdingTextBlock.Text = FormatMoney(_progressHistory.Sum(x => x.Calculation.Deductions.Withholding));
        SummaryStampTextBlock.Text = FormatMoney(_progressHistory.Sum(x => x.Calculation.Deductions.StampTax));
        SummaryOtherDeductionsTextBlock.Text = FormatMoney(_progressHistory.Sum(x =>
            x.Calculation.Deductions.TaxDebt
            + x.Calculation.Deductions.SocialSecurityDebt
            + x.Calculation.Deductions.MinimumWageSupport
            + x.Calculation.Deductions.InspectionPenalty
            + x.Calculation.Deductions.AdditionalGuarantee));

        SummaryEmptyStateBorder.Visibility = _summaryRows.Count == 0
            ? Visibility.Visible
            : Visibility.Collapsed;
    }



    internal void UpdateReportView()
    {
        RefreshOutputRecords();
    }

}
