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
internal sealed class RecordsController
{
    private readonly IRecordsView _view;
    private readonly IRecordsState _state;
    private readonly WorkspaceNotifications _notifications;
    internal RecordsCapabilities Capabilities {private get;set;}=null!;
    internal RecordsController(IRecordsView view,IRecordsState state,WorkspaceNotifications notifications) {_view=view;_state=state;_notifications=notifications;}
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
    private System.Windows.Controls.TextBlock ArchiveCountTextBlock => _view.ArchiveCountTextBlock;
    private System.Windows.Controls.Border ArchiveEmptyStateBorder => _view.ArchiveEmptyStateBorder;
    private System.Windows.Controls.TextBlock ArchiveFilterSummary => _view.ArchiveFilterSummary;
    private System.Windows.Controls.TextBox ArchiveFirmFilter => _view.ArchiveFirmFilter;
    private System.Windows.Controls.DataGrid ArchiveItemsControl => _view.ArchiveItemsControl;
    private System.Windows.Controls.ComboBox ArchiveMonthFilter => _view.ArchiveMonthFilter;
    private System.Windows.Controls.TextBox ArchiveSearchBox => _view.ArchiveSearchBox;
    private System.Windows.Controls.CheckBox ArchiveShowRevisions => _view.ArchiveShowRevisions;
    private System.Windows.Controls.ComboBox ArchiveStatusFilter => _view.ArchiveStatusFilter;
    private System.Windows.Controls.TextBlock ArchiveStatusTextBlock => _view.ArchiveStatusTextBlock;
    private System.Windows.Controls.TextBox ArchiveTenderFilter => _view.ArchiveTenderFilter;
    private System.Windows.Controls.TextBlock CalculationStatusTextBlock => _view.CalculationStatusTextBlock;
    private System.Windows.Controls.TextBlock HistoryCountTextBlock => _view.HistoryCountTextBlock;
    private System.Windows.Controls.Border HistoryEmptyStateBorder => _view.HistoryEmptyStateBorder;
    private System.Windows.Controls.TextBlock HistoryFilterSummary => _view.HistoryFilterSummary;
    private System.Windows.Controls.TextBox HistoryFirmFilter => _view.HistoryFirmFilter;
    private System.Windows.Controls.DataGrid HistoryItemsControl => _view.HistoryItemsControl;
    private System.Windows.Controls.ComboBox HistoryMonthFilter => _view.HistoryMonthFilter;
    private System.Windows.Controls.TextBlock HistoryNetTotalTextBlock => _view.HistoryNetTotalTextBlock;
    private System.Windows.Controls.TextBlock HistoryOperationStatusTextBlock => _view.HistoryOperationStatusTextBlock;
    private System.Windows.Controls.TextBox HistorySearchBox => _view.HistorySearchBox;
    private System.Windows.Controls.ComboBox HistoryStatusFilter => _view.HistoryStatusFilter;
    private System.Windows.Controls.TextBox HistoryTenderFilter => _view.HistoryTenderFilter;
    private System.Windows.Controls.ComboBox RecordsProgramComboBox => _view.RecordsProgramComboBox;
    private System.Windows.Controls.TabControl RecordsTabs => _view.RecordsTabs;
    private ArchiveCorrectionSection _archiveCorrectionSection {get=>_state._archiveCorrectionSection;set=>_state._archiveCorrectionSection=value;}
    private ObservableCollection<ArchiveRow> _archiveRows {get=>_state._archiveRows;}
    private ProgressPaymentArchiveStore _archiveStore {get=>_state._archiveStore;}
    private ObservableCollection<ContractorDraft> _contractors {get=>_state._contractors;}
    private ObservableCollection<ContractDraftData> _contracts {get=>_state._contracts;}
    private ProgressPaymentArchive? _editingArchiveSnapshot {get=>_state._editingArchiveSnapshot;set=>_state._editingArchiveSnapshot=value;}
    private string? _editingArchiveSourcePath {get=>_state._editingArchiveSourcePath;set=>_state._editingArchiveSourcePath=value;}
    private Guid? _editingHistoryId {get=>_state._editingHistoryId;set=>_state._editingHistoryId=value;}
    private TransportationProgramType? _historyOperationProgram {get=>_state._historyOperationProgram;set=>_state._historyOperationProgram=value;}
    private ObservableCollection<HistoryRow> _historyRows {get=>_state._historyRows;}
    private Guid? _lastCalculatedHistoryId {get=>_state._lastCalculatedHistoryId;set=>_state._lastCalculatedHistoryId=value;}
    private bool _operationsReady {get=>_state._operationsReady;set=>_state._operationsReady=value;}
    private Guid? _periodEditingId {get=>_state._periodEditingId;set=>_state._periodEditingId=value;}
    private ProgressPaymentInput? _periodEditingInput {get=>_state._periodEditingInput;set=>_state._periodEditingInput=value;}
    private ObservableCollection<ProgressPaymentHistoryData> _progressHistory {get=>_state._progressHistory;}
    private ObservableCollection<RouteDraft> _routes {get=>_state._routes;}
    private void BeginProgressHistoryEdit(ProgressPaymentHistoryData item) => Capabilities.BeginProgressHistoryEdit(item);
    private void ClearArchiveCorrectionState() => Capabilities.ClearArchiveCorrectionState();
    private void ClearLiveHistoryCorrectionContext() => Capabilities.ClearLiveHistoryCorrectionContext();
    private void ClearProgressEntryFields(bool clearTenderSelection = true) => Capabilities.ClearProgressEntryFields(clearTenderSelection);
    private void EditProgressWithTarget(ProgressPaymentHistoryData item) => Capabilities.EditProgressWithTarget(item);
    private ContractDraftData? FindContract(

        string? tenderNumber,

        string? contractNumber,

        TransportationProgramType? programType = null) => Capabilities.FindContract(tenderNumber, contractNumber, programType);
    private ContractorDraft? FindContractor(

        string taxOrIdentityNumber,

        TransportationProgramType? programType = null) => Capabilities.FindContractor(taxOrIdentityNumber, programType);
    private ProgressPaymentHistoryData? GetLastCalculatedProgress() => Capabilities.GetLastCalculatedProgress();
    private ProgressPaymentHistoryData[] GetOutputBatchPayments(ProgressPaymentHistoryData selected) => Capabilities.GetOutputBatchPayments(selected);
    private TransportationProgramType GetSelectedTransportationProgramType() => Capabilities.GetSelectedTransportationProgramType();
    private bool HasLegacyContractVatExemption(string taxOrIdentityNumber, TransportationProgramType programType) => Capabilities.HasLegacyContractVatExemption(taxOrIdentityNumber, programType);
    private bool IsArchiveCorrectionFor(ArchiveCorrectionSection section) => Capabilities.IsArchiveCorrectionFor(section);
    private void RefreshViewsAfterPersistenceRollback() => Capabilities.RefreshViewsAfterPersistenceRollback();
    private void RestoreLiveDataCollections(

        IReadOnlyList<ContractDraftData> contracts,

        IReadOnlyList<ContractorDraft> contractors,

        IReadOnlyList<RouteDraft> routes,

        IReadOnlyList<ProgressPaymentHistoryData> history) => Capabilities.RestoreLiveDataCollections(contracts, contractors, routes, history);
    private bool SaveArchiveCorrectionSnapshot(ProgressPaymentArchive updatedArchive, string sectionName) => Capabilities.SaveArchiveCorrectionSnapshot(updatedArchive, sectionName);
    private bool SavePersistedData(bool showErrorDialog = true) => Capabilities.SavePersistedData(showErrorDialog);
    private void SetProgressEditorMode(bool editing, bool archiveCorrection = false) => Capabilities.SetProgressEditorMode(editing, archiveCorrection);
    private TransportationProgramType? HomeProgram => Capabilities.HomeProgram();

    internal List<ProgressPaymentArchive> ReadOperationArchives()
    {
        var result=new List<ProgressPaymentArchive>();
        foreach(var file in _archiveStore.List())
        {
            try {result.Add(ProgressPaymentArchiveStore.Load(file.FullName));}
            catch(ProgressPaymentArchiveException) { /* Invalid files stay visible on the archive page. */ }
        }
        return result;
    }


    internal bool _clearingRecordFilters;


    internal PaymentFilter ReadRecordFilter(bool archive)
    {
        var date=((archive?ArchiveMonthFilter:HistoryMonthFilter).SelectedItem as ProgressPaymentMonthOption)?.PeriodDate;
        return new((archive?ArchiveSearchBox:HistorySearchBox).Text,date,
            (archive?ArchiveTenderFilter:HistoryTenderFilter).Text,(archive?ArchiveFirmFilter:HistoryFirmFilter).Text,
            RecordsProgram,Choice(archive?ArchiveStatusFilter:HistoryStatusFilter)=="Undated");
    }


    internal IReadOnlyList<ProgressPaymentHistoryData> FilterHistory()
    {
        if(!_operationsReady) return ProgressPaymentReportService.OrderByPaymentPeriod(_progressHistory);
        UpdateRecordPeriodOptions(false);
        var filter=ReadRecordFilter(false);var status=Choice(HistoryStatusFilter);
        var archived=ReadOperationArchives().Select(a=>(a.ProgressPayment.Id,a.ProgressPayment.Input.ProgramType)).ToHashSet();
        var items=_progressHistory.GroupBy(ProgressPaymentBatchService.GroupKey).Where(g=>g.Any(p=>PaymentOperationsService.Matches(p,filter) &&
            (status!="Archived" || archived.Contains((p.Id,p.Input.ProgramType))) && (status!="Unarchived" || !archived.Contains((p.Id,p.Input.ProgramType))))).SelectMany(g=>g).ToArray();
        HistoryFilterSummary.Text=$"{ProgramLabel(filter.Program)} · {items.GroupBy(ProgressPaymentBatchService.GroupKey).Count()} / {_progressHistory.GroupBy(ProgressPaymentBatchService.GroupKey).Count()} kayıt"+
            (items.Length==0?(_progressHistory.Count==0?" · Henüz kayıt yok.":" · Filtreye uyan kayıt yok."):"");
        return ProgressPaymentReportService.OrderByPaymentPeriod(items);
    }


    internal IReadOnlyList<ArchiveDisplayRow> FilterArchives()
    {
        var rows=ArchiveDisplayService.BuildRows(_archiveStore);
        if(!_operationsReady) return rows;
        UpdateRecordPeriodOptions(true);
        var filter=ReadRecordFilter(true);var status=Choice(ArchiveStatusFilter);
        var valid=new List<(ArchiveDisplayRow Row,ProgressPaymentArchive Archive)>();
        var invalid=new List<ArchiveDisplayRow>();
        foreach(var row in rows)
        {
            try {valid.Add((row,ProgressPaymentArchiveStore.Load(row.FullPath)));}
            catch(ProgressPaymentArchiveException) {invalid.Add(row);}
        }
        var latest=ArchiveShowRevisions.IsChecked==true?valid:valid.GroupBy(x=>(x.Archive.ProgressPayment.Id,x.Archive.ProgressPayment.Input.ProgramType))
            .Select(g=>g.OrderByDescending(x=>x.Archive.Revision).First()).ToList();
        var result=latest.GroupBy(x=>ProgressPaymentBatchService.GroupKey(x.Archive.ProgressPayment))
            .Where(g=>g.Any(x=>PaymentOperationsService.Matches(x.Archive.ProgressPayment,filter))&&status!="Invalid")
            .SelectMany(g=>g.Select(x=>x.Row)).ToList();
        // Unknown identities cannot safely be assigned to a program. Keep errors visible.
        if(status!="Valid") result.AddRange(invalid);
        var visibleCount=result.Count==0?0:GroupArchiveRows(result).Count;
        ArchiveFilterSummary.Text=$"{ProgramLabel(filter.Program)} · {visibleCount} sonuç · {invalid.Count} okunamayan dosya"+
            (result.Count==0?(rows.Count==0?" · Henüz arşiv yok.":" · Filtreye uyan arşiv yok."):"");
        return result;
    }


    internal void RecordsFilter_Changed(object sender,TextChangedEventArgs e) => RefreshRecordFilters();


    internal void RecordsDateFilter_Changed(object sender,SelectionChangedEventArgs e) => RefreshRecordFilters();


    internal void RecordsToggleFilter_Changed(object sender,RoutedEventArgs e) => RefreshRecordFilters();


    internal void RefreshRecordFilters()
    {if(_operationsReady&&!_clearingRecordFilters&&!_updatingRecordPeriods) {UpdateHistoryView();UpdateArchiveView();}}


    internal void ClearRecordFilters_Click(object sender,RoutedEventArgs e)
    {
        var archive=sender is Button{Tag:"Archive"};_clearingRecordFilters=true;
        try
        {
            (archive?ArchiveSearchBox:HistorySearchBox).Clear();(archive?ArchiveTenderFilter:HistoryTenderFilter).Clear();
            (archive?ArchiveFirmFilter:HistoryFirmFilter).Clear();(archive?ArchiveMonthFilter:HistoryMonthFilter).SelectedItem=null;
            (archive?ArchiveStatusFilter:HistoryStatusFilter).SelectedIndex=0;
            if(archive) ArchiveShowRevisions.IsChecked=false;
        }
        finally {_clearingRecordFilters=false;RefreshRecordFilters();}
    }


    internal RecordListProjection? _recordLists;


    internal RecordListProjection RecordLists => _recordLists ??= new();


    internal Dictionary<string,ArchiveDisplayRow[]> _archiveGroupMembers => RecordLists.ArchiveGroups;


    internal List<ArchiveDisplayRow> GroupArchiveRows(IReadOnlyList<ArchiveDisplayRow> rows) =>
        RecordLists.BuildArchives(rows,ArchiveShowRevisions.IsChecked==true,OutputPeriodText);



    internal ProgressPaymentHistoryData? ChooseHistoryMember(object? tag)
    {
        var payment=GetHistoryItemFromRow(tag);
        if(payment is null)return null;
        return PickRecordMember(GetOutputBatchPayments(payment),p=>$"Hat {p.RouteNumber} — {p.RouteName}");
    }



    internal ArchiveRow? ChooseArchiveMember(ArchiveRow row)
    {
        if(_archiveGroupMembers is null || !_archiveGroupMembers.TryGetValue(row.FullPath,out var members) || members.Length<2)return row;
        var chosen=PickRecordMember(members,r=>
        {
            var p=ProgressPaymentArchiveStore.Load(r.FullPath).ProgressPayment;
            return $"Hat {p.RouteNumber} — {p.RouteName} ({r.RevisionText})";
        });
        return chosen is null?null:new ArchiveRow(chosen.FullPath,chosen.DisplayTitle,chosen.DetailText,chosen.NetPayableText,chosen.RevisionText);
    }



    internal T? PickRecordMember<T>(IReadOnlyList<T> members,Func<T,string> title) where T:class
    {
        if(members.Count==1)return members[0];
        if(members.Count==0)return null;
        var dialog=new Window {Title="Hat ayrıntısını seç",Width=650,Height=380,MinWidth=450,MinHeight=280,
            WindowStartupLocation=WindowStartupLocation.CenterOwner,Background=new SolidColorBrush(Color.FromRgb(6,28,50)),Owner = View};
        var panel=new DockPanel {Margin=new Thickness(18)};
        var heading=new TextBlock {Text="Bu kayıttaki hangi hat için işlem yapmak istiyorsunuz?",Foreground=Brushes.White,TextWrapping=TextWrapping.Wrap,Margin=new Thickness(0,0,0,14)};
        DockPanel.SetDock(heading,Dock.Top);panel.Children.Add(heading);
        var buttons=new StackPanel {Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Right,Margin=new Thickness(0,12,0,0)};
        var cancel=new Button {Content="Vazgeç",IsCancel=true,Padding=new Thickness(16,7,16,7),Margin=new Thickness(0,0,8,0)};
        var open=new Button {Content="Seçili hatla devam et",IsDefault=true,Padding=new Thickness(16,7,16,7)};
        buttons.Children.Add(cancel);buttons.Children.Add(open);DockPanel.SetDock(buttons,Dock.Bottom);panel.Children.Add(buttons);
        var list=new ListBox {ItemsSource=members.Select(title).ToArray(),SelectedIndex=0,Foreground=NightTheme.Text,Background=NightTheme.Surface,BorderBrush=NightTheme.Accent};panel.Children.Add(list);
        open.Click+=(_,_)=>{if(list.SelectedIndex>=0)dialog.DialogResult=true;};
        dialog.Content=panel;
        return dialog.ShowDialog()==true?members[list.SelectedIndex]:null;
    }


    internal bool _updatingRecordPeriods;



    internal void UpdateRecordPeriodOptions(bool archive)
    {
        var box=archive?ArchiveMonthFilter:HistoryMonthFilter;
        var previous=(box.SelectedItem as ProgressPaymentMonthOption)?.PeriodDate;
        var program=RecordsProgram;
        var tender=(archive?ArchiveTenderFilter:HistoryTenderFilter).Text;
        var periods=new List<ProgressPaymentMonthOption>();
        foreach(var contract in _contracts.Where(c=>c.EndDate>=c.StartDate && c.ProgramType==program && PaymentOperationsService.Contains(c.TenderNumber,tender)))
            periods.AddRange(ProgressPaymentMonthService.BuildOptions(contract.StartDate,contract.EndDate));
        IEnumerable<ProgressPaymentHistoryData> payments=_progressHistory;
        if(archive)
        {
            var snapshots=ReadOperationArchives().Where(a=>a.Contract.ProgramType==program && PaymentOperationsService.Contains(a.Contract.TenderNumber,tender)).ToArray();
            foreach(var snapshot in snapshots.Where(a=>a.Contract.EndDate>=a.Contract.StartDate))
                periods.AddRange(ProgressPaymentMonthService.BuildOptions(snapshot.Contract.StartDate,snapshot.Contract.EndDate));
            payments=snapshots.Select(a=>a.ProgressPayment);
        }
        foreach(var payment in payments.Where(p=>p.Input.ProgramType==program && PaymentOperationsService.Contains(p.TenderNumber,tender)))
        {
            if(payment.ContractStartDate is {} start && payment.ContractEndDate is {} end && end>=start)
                periods.AddRange(ProgressPaymentMonthService.BuildOptions(start,end));
            // A legacy payment with no contract dates must still be filterable.
            if(payment.PeriodDate is {} period && !periods.Any(p=>p.StartDate.Year==period.Year && p.StartDate.Month==period.Month))
                periods.AddRange(ProgressPaymentMonthService.BuildOptions(new DateOnly(period.Year,period.Month,1),new DateOnly(period.Year,period.Month,DateTime.DaysInMonth(period.Year,period.Month))));
        }
        var options=periods.GroupBy(p=>(p.StartDate.Year,p.StartDate.Month))
            .Select(g=>new ProgressPaymentMonthOption(g.Min(p=>p.StartDate),g.Max(p=>p.EndDate)))
            .OrderBy(p=>p.StartDate).ToArray();
        _updatingRecordPeriods=true;
        try
        {
            box.ItemsSource=options;
            box.SelectedItem=previous.HasValue?ProgressPaymentMonthService.FindForPeriod(options,previous.Value):null;
        }
        finally {_updatingRecordPeriods=false;}
    }



    internal void UpdateArchiveView()
    {
        var selectedPath = (ArchiveItemsControl.SelectedItem as ArchiveRow)?.FullPath;
        _archiveRows.Clear();

        foreach (var row in GroupArchiveRows(FilterArchives()))
        {
            _archiveRows.Add(new ArchiveRow(
                row.FullPath,
                row.DisplayTitle,
                row.DetailText,
                row.NetPayableText,
                row.RevisionText));
        }

        ArchiveCountTextBlock.Text = _archiveRows.Count.ToString(CultureInfo.CurrentCulture);

        ArchiveItemsControl.SelectedItem = _archiveRows.FirstOrDefault(row => row.FullPath == selectedPath);
        ArchiveStatusTextBlock.Text = "İşlem yapmak için bir arşiv satırı seçin. Önceki revizyonlar korunur.";
        ArchiveEmptyStateBorder.Visibility = _archiveRows.Count == 0
            ? Visibility.Visible
            : Visibility.Collapsed;
    }



    internal void EditArchiveButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: ArchiveRow row } && ChooseArchiveMember(row) is {} chosen)
            BeginCorrectionFromArchive(chosen);
    }



    internal void BeginCorrectionFromArchive(ArchiveRow row)
    {
        try
        {
            var archive = ProgressPaymentArchiveStore.Load(row.FullPath);
            ClearLiveHistoryCorrectionContext();
            _editingArchiveSourcePath = row.FullPath;
            _periodEditingId = null; _periodEditingInput = null;
            _editingArchiveSnapshot = archive;
            _archiveCorrectionSection = ArchiveCorrectionSection.None;

            EditProgressWithTarget(archive.ProgressPayment);
        }
        catch (ProgressPaymentArchiveException ex)
        {
            ClearArchiveCorrectionState();
            NightMessageBox.Show(ex.Message, "TEHYS", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }



    internal void UpdateHistoryView()
    {
        var selected = HistoryItemsControl.SelectedItem as HistoryRow;
        _historyRows.Clear();

        var orderedHistory = FilterHistory();

        foreach(var row in RecordListProjection.BuildHistory(orderedHistory,
            (Guid id,string title,string period,string total,string net,TransportationProgramType program)=>
                new HistoryRow(id,title,period,total,net,program))) _historyRows.Add(row);

        HistoryCountTextBlock.Text = _historyRows.Count.ToString(CultureInfo.CurrentCulture);
        HistoryNetTotalTextBlock.Text = FormatMoney(orderedHistory.Sum(x => x.Calculation.NetPayable));
        HistoryItemsControl.SelectedItem = _historyRows.FirstOrDefault(row => selected is not null && row.Id == selected.Id && row.ProgramType == selected.ProgramType);
        HistoryOperationStatusTextBlock.Text = string.Empty;
        HistoryOperationStatusTextBlock.Visibility = Visibility.Collapsed;
        HistoryEmptyStateBorder.Visibility = orderedHistory.Count == 0
            ? Visibility.Visible
            : Visibility.Collapsed;
    }



    internal ProgressPaymentHistoryData? GetHistoryItemFromRow(object? tag)
    {
        return tag is HistoryRow row
            ? _progressHistory.FirstOrDefault(x => x.Id == row.Id && x.Input.ProgramType == row.ProgramType)
            : null;
    }



    internal void OpenHistoryFolderButton_Click(object sender, RoutedEventArgs e)
    {
        var item = GetHistoryItemFromRow((sender as Button)?.Tag);
        if (item is null)
            return;

        OpenRecordsFolder(GetHistoryArchiveFolder(item), archive: false);
    }



    internal void EditHistoryButton_Click(object sender, RoutedEventArgs e)
    {
        ClearArchiveCorrectionState();
        if (sender is Button { Tag: HistoryRow row })
        {
            var item = ChooseHistoryMember(row);
            if (item is not null)
                BeginHistoryOrArchiveCorrection(item);
        }
    }



    internal void BeginHistoryOrArchiveCorrection(ProgressPaymentHistoryData item)
    {
        _historyOperationProgram = item.Input.ProgramType;
        ClearLiveHistoryCorrectionContext();
        ArchiveRow? matchingArchiveRow = null;
        var matchingRevision = 0;

        try
        {
            foreach (var file in _archiveStore.List())
            {
                ProgressPaymentArchive archive;
                try
                {
                    archive = ProgressPaymentArchiveStore.Load(file.FullName);
                }
                catch (ProgressPaymentArchiveException)
                {
                    // Invalid archives remain visible in the archive panel, but cannot be edited as a snapshot.
                    continue;
                }

                if (archive.ProgressPayment.Id != item.Id || archive.ProgressPayment.Input.ProgramType != item.Input.ProgramType || archive.Revision <= matchingRevision)
                    continue;

                matchingRevision = archive.Revision;
                var payment = archive.ProgressPayment;
                matchingArchiveRow = new ArchiveRow(
                    file.FullName,
                    $"İhale/Dosya: {payment.TenderNumber ?? "-"} • Hat {payment.RouteNumber ?? "-"} • Hakediş {payment.ProgressPaymentNumber?.ToString(CultureInfo.CurrentCulture) ?? "-"}",
                    $"Dönem: {payment.PeriodDate?.ToString("dd.MM.yyyy", CultureInfo.CurrentCulture) ?? "-"} • Yüklenici: {archive.Contractor.Name}",
                    FormatMoney(payment.Calculation.NetPayable),
                    $"v{archive.Revision:00}");
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ProgressPaymentArchiveException)
        {
            NightMessageBox.Show(
                $"Hakedişin arşiv kaydı aranamadı; herhangi bir kayıt değiştirilmedi.\n\n{ex.Message}",
                "OEHS — Arşiv Arama Hatası",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
            return;
        }

        if (matchingArchiveRow is not null)
        {
            BeginCorrectionFromArchive(matchingArchiveRow);
            return;
        }

        // If this history row has never been archived, keep the regular live-record editing flow.
        EditProgressWithTarget(item);
    }



    internal ProgressCorrectionTarget? AskHistoryEditTarget(ProgressPaymentHistoryData item)
    {
        ProgressCorrectionTarget? selected = null;
        var dialog = new Window
        {
            Title = !string.IsNullOrWhiteSpace(_editingArchiveSourcePath) ? "Arşiv Kaydı Düzelt" : "Hakediş Düzelt",
            Owner = View,
            Width = 500,
            Height = 430,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            ResizeMode = ResizeMode.NoResize,
            Background = NightTheme.Surface
        };

        var panel = new StackPanel { Margin = new Thickness(24) };
        panel.Children.Add(new TextBlock
        {
            Text = !string.IsNullOrWhiteSpace(_editingArchiveSourcePath)
                ? "Arşiv kaydında hangi bölümü düzeltmek istiyorsunuz?"
                : "Hangi bölümde düzeltme yapmak istiyorsunuz?",
            FontSize = 19,
            FontWeight = FontWeights.Bold,
            Foreground = NightTheme.Text,
            Margin = new Thickness(0, 0, 0, 6)
        });
        panel.Children.Add(new TextBlock
        {
            Text = $"İhale/Dosya: {item.TenderNumber ?? "-"} • Hat: {item.RouteNumber ?? "-"} • Hakediş: {item.ProgressPaymentNumber?.ToString(CultureInfo.CurrentCulture) ?? "-"}",
            FontSize = 12.5,
            Foreground = NightTheme.Muted,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 0, 0, 16)
        });

        foreach (var option in new[]
        {
            ("İHALE BİLGİLERİ", ProgressCorrectionTarget.Tender),
            ("YÜKLENİCİ FİRMA", ProgressCorrectionTarget.Contractor),
            ("HAT BİLGİLERİ", ProgressCorrectionTarget.Route),
            ("HAKEDİŞ GİRDİLERİ", ProgressCorrectionTarget.ProgressPayment),
            ("VAZGEÇ", ProgressCorrectionTarget.Cancel)
        })
        {
            var button = new Button
            {
                Content = option.Item1,
                Width = 420,
                Height = 42,
                Margin = new Thickness(0, 4, 0, 4),
                Style = (Style)FindResource(option.Item2 == ProgressCorrectionTarget.Cancel ? "SecondaryButton" : "ModernButton")
            };
            button.Click += (_, _) =>
            {
                selected = option.Item2;
                dialog.DialogResult = true;
                dialog.Close();
            };
            panel.Children.Add(button);
        }

        dialog.Content = panel;
        dialog.ShowDialog();
        return selected;
    }



    internal void DeleteHistoryButton_Click(object sender, RoutedEventArgs e)
    {
        if (HistoryItemsControl.SelectedItems.Count > 1)
        {
            var grouped = HistoryItemsControl.SelectedItems.Cast<HistoryRow>().Select(GetHistoryItemFromRow)
                .Where(p => p is not null).SelectMany(p => GetOutputBatchPayments(p!)).DistinctBy(p => p.Id).ToArray();
            if (grouped.Length > 0) DeleteSelectedHistory(grouped);
            return;
        }
        if (sender is not Button { Tag: HistoryRow row }) return;
        var payment = GetHistoryItemFromRow(row);
        if (payment is null) return;
        var members = GetOutputBatchPayments(payment).DistinctBy(p => p.Id).ToArray();
        if (members.Length == 0) return;
        var selected = members.Length == 1 ? members : SelectPaymentsToDelete(members);
        if (selected.Length == 0) return;
        DeleteSelectedHistory(selected);
    }

    private void DeleteSelectedHistory(ProgressPaymentHistoryData[] selected, bool all = false)
    {
        var result = NightMessageBox.Show(
            $"{(all ? "Seçili eğitim türündeki tüm dönemlere ait " : "")}{selected.Length} hat hakedişi silinsin mi? Bu işlem geri alınamaz.",
            "Hakediş Kaydını Sil", MessageBoxButton.YesNo, MessageBoxImage.Warning);
        if (result != MessageBoxResult.Yes) return;

        var before = _progressHistory.ToArray();
        var previousEditingHistoryId = _editingHistoryId;
        var ids = selected.Select(p => p.Id).ToHashSet();
        foreach (var item in _progressHistory.Where(p => ids.Contains(p.Id)).ToArray())
            _progressHistory.Remove(item);
        if (_editingHistoryId is Guid editing && ids.Contains(editing)) _editingHistoryId = null;
        if (!SavePersistedData())
        {
            _progressHistory.Clear();
            foreach (var item in before) _progressHistory.Add(item);
            _editingHistoryId = previousEditingHistoryId;
            RefreshViewsAfterPersistenceRollback();
            CalculationStatusTextBlock.Text = "Hakedişler silinmedi. Disk kaydı başarısız olduğu için kayıtlar geri yüklendi.";
            return;
        }
        RefreshViews(ScreenRegion.History, ScreenRegion.Summary, ScreenRegion.Reports, ScreenRegion.HomeSummary, ScreenRegion.Acceptance);
        CalculationStatusTextBlock.Text = $"{selected.Length} hat hakedişi silindi.";
    }

    internal void DeletePeriodHistory_Click(object sender, RoutedEventArgs e)
    {
        var payments = _progressHistory.Where(p => p.PeriodDate.HasValue &&
            (RecordsProgram is null || p.Input.ProgramType == RecordsProgram)).ToArray();
        var items = payments.Select(p => new PeriodDeletionItem(p.Id.ToString(), p.PeriodDate!.Value,
            $"{p.TenderNumber} · {p.ContractorName} · Hat {p.RouteNumber} — {p.RouteName} · No {p.ProgressPaymentNumber}")).ToArray();
        if (items.Length == 0) { NightMessageBox.Show("Silinebilir dönem kaydı bulunamadı.", "Dönem kayıtları"); return; }
        var dialog = new PeriodDeletionWindow("Dönem hakedişlerini sil", items,
            (HistoryMonthFilter.SelectedItem as ProgressPaymentMonthOption)?.PeriodDate) { Owner = View };
        if (dialog.ShowDialog() != true) return;
        var keys = dialog.SelectedKeys.ToHashSet(StringComparer.Ordinal);
        var selected = payments.Where(p => keys.Contains(p.Id.ToString())).ToArray();
        if (selected.Length > 0) DeleteSelectedHistory(selected);
    }

    internal void DeletePeriodArchives_Click(object sender, RoutedEventArgs e)
    {
        var items = new List<PeriodDeletionItem>();
        foreach (var file in _archiveStore.List())
        {
            try
            {
                var payment = ProgressPaymentArchiveStore.Load(file.FullName).ProgressPayment;
                if (payment.PeriodDate is not DateOnly period || (RecordsProgram is not null && payment.Input.ProgramType != RecordsProgram)) continue;
                items.Add(new(file.FullName, period, $"{payment.TenderNumber} · {payment.ContractorName} · Hat {payment.RouteNumber} · {file.Name}"));
            }
            catch (ProgressPaymentArchiveException) { /* Unreadable archives cannot be assigned to a period. */ }
        }
        if (items.Count == 0) { NightMessageBox.Show("Dönemi belirlenebilen arşiv bulunamadı.", "Arşivler"); return; }
        var dialog = new PeriodDeletionWindow("Dönem arşivlerini sil", items,
            (ArchiveMonthFilter.SelectedItem as ProgressPaymentMonthOption)?.PeriodDate) { Owner = View };
        if (dialog.ShowDialog() != true || dialog.SelectedKeys.Length == 0) return;
        DeleteArchivePaths(dialog.SelectedKeys);
    }

    internal void DeleteRecords_Click(object sender, bool all)
    {
        if (sender is not Button { Tag: string section }) return;
        var history = section == "History";
        var items = new List<RecordDeletionItem>();
        if (history)
        {
            items.AddRange(_progressHistory.Where(p => RecordsProgram is null || p.Input.ProgramType == RecordsProgram)
                .Select(p => new RecordDeletionItem(p.Id.ToString(),
                    $"{p.PeriodDate?.ToString("MM.yyyy") ?? "Dönem belirsiz"} · {p.TenderNumber} · {p.ContractorName} · Hat {p.RouteNumber} — {p.RouteName}")));
        }
        else
        {
            foreach (var file in _archiveStore.List())
            {
                try
                {
                    var p = ProgressPaymentArchiveStore.Load(file.FullName).ProgressPayment;
                    if (RecordsProgram is not null && p.Input.ProgramType != RecordsProgram) continue;
                    items.Add(new(file.FullName, $"{p.PeriodDate?.ToString("MM.yyyy") ?? "Dönem belirsiz"} · {p.TenderNumber} · {p.ContractorName} · Hat {p.RouteNumber} · {file.Name}"));
                }
                catch (ProgressPaymentArchiveException)
                {
                    items.Add(new(file.FullName, $"Eğitim türü belirsiz, okunamayan arşiv · {file.Name}"));
                }
            }
        }
        if (items.Count == 0) { NightMessageBox.Show("Bu eğitim türünde silinebilir kayıt bulunamadı.", "Kayıtlar"); return; }
        var keys = items.Select(i => i.Key).ToArray();
        if (!all)
        {
            var dialog = new RecordDeletionWindow(items) { Owner = View };
            if (dialog.ShowDialog() != true) return;
            keys = dialog.SelectedKeys;
        }
        if (keys.Length == 0) return;
        if (history)
        {
            var ids = keys.ToHashSet(StringComparer.Ordinal);
            DeleteSelectedHistory(_progressHistory.Where(p => ids.Contains(p.Id.ToString())).ToArray(), all);
        }
        else DeleteArchivePaths(keys, all);
    }

    private void DeleteArchivePaths(string[] paths, bool all = false)
    {
        if (NightMessageBox.Show($"{(all ? "Seçili eğitim türünün tüm dönemlerindeki kayıtlar ve eğitim türü belirsiz arşivler dahil " : "")}{paths.Length} arşiv etkin listeden kaldırılıp Silinenler klasörüne taşınsın mı?",
            "Arşivleri sil", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
        var moved = new List<(string Source, string Destination)>();
        try
        {
            foreach (var source in paths)
            {
                var folder = Path.Combine(Path.GetDirectoryName(source)!, "Silinenler");
                Directory.CreateDirectory(folder);
                var destination = Path.Combine(folder, Guid.NewGuid().ToString("N") + "_" + Path.GetFileName(source));
                File.Move(source, destination); moved.Add((source, destination));
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            foreach (var item in moved.AsEnumerable().Reverse())
            {
                try { File.Move(item.Destination, item.Source); }
                catch (Exception rollback) when (rollback is IOException or UnauthorizedAccessException)
                { /* The remaining file stays in Silinenler. */ }
            }
            UpdateArchiveView();
            NightMessageBox.Show("Arşiv işlemi tamamlanamadı. Silinenler klasörünü kontrol edin. " + ex.Message,
                "Arşiv işlemi", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        UpdateArchiveView();
        ArchiveStatusTextBlock.Text = $"{moved.Count} arşiv Silinenler klasörüne taşındı.";
    }


    private ProgressPaymentHistoryData[] SelectPaymentsToDelete(ProgressPaymentHistoryData[] members)
    {
        var dialog = new Window
        {
            Title = "Silinecek hatları seç", Width = 560, Height = 400,
            WindowStartupLocation = WindowStartupLocation.CenterOwner, Owner = View,
            Background = NightTheme.Surface, Foreground = NightTheme.Text
        };
        var panel = new DockPanel { Margin = new Thickness(18) };
        var heading = new TextBlock { Text = "Silmek istediğiniz hat hakedişlerini seçin.", Foreground = NightTheme.Text,
            TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0,0,0,12) };
        DockPanel.SetDock(heading, Dock.Top); panel.Children.Add(heading);
        var actions = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        var cancel = new Button { Content = "Vazgeç", IsCancel = true, Padding = new Thickness(12,6,12,6) };
        var confirm = new Button { Content = "Seçilenlerle devam et", IsEnabled = false,
            Padding = new Thickness(12,6,12,6), Margin = new Thickness(8,0,0,0) };
        actions.Children.Add(cancel); actions.Children.Add(confirm);
        DockPanel.SetDock(actions, Dock.Bottom); panel.Children.Add(actions);
        var list = new ListBox { ItemsSource = members.Select(p => $"Hat {p.RouteNumber} — {p.RouteName}").ToArray(),
            SelectionMode = SelectionMode.Multiple, Background = NightTheme.Surface, Foreground = NightTheme.Text,
            Margin = new Thickness(0,0,0,10) };
        list.SelectionChanged += (_,_) => confirm.IsEnabled = list.SelectedItems.Count > 0;
        confirm.Click += (_,_) => dialog.DialogResult = true;
        panel.Children.Add(list); dialog.Content = panel;
        return dialog.ShowDialog() == true
            ? list.SelectedItems.Cast<string>().Select(s => Array.IndexOf((string[])list.ItemsSource, s))
                .Where(i => i >= 0).Select(i => members[i]).ToArray()
            : Array.Empty<ProgressPaymentHistoryData>();
    }

    internal bool _changingRecordsTab;



    internal TransportationProgramType? RecordsProgram =>
        Enum.TryParse<TransportationProgramType>(Choice(RecordsProgramComboBox), out var program)
            ? program
            : HomeProgram ?? GetSelectedTransportationProgramType();



    internal void SelectRecordsSection(string page)
    {
        if (page is not ("History" or "Archives")) return;
        _changingRecordsTab = true;
        try { RecordsTabs.SelectedIndex = page == "Archives" ? 1 : 0; }
        finally { _changingRecordsTab = false; }
    }



    internal void RecordsTabs_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!IsInitialized || _changingRecordsTab || !ReferenceEquals(e.OriginalSource, RecordsTabs)) return;
        if (RecordsTabs.SelectedItem is TabItem { Tag: string page })
            NavigateTo(page);
    }



    internal void NavigateToArchives() =>
        NavigateTo("Archives");



    internal void RecordsGrid_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        if (sender is DataGrid grid) FitRecordColumns(grid);
    }



    internal void RecordsGrid_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (sender is DataGrid grid && grid.IsVisible) FitRecordColumns(grid);
    }



    internal void OpenRecordsFolder(string? folder, bool archive)
    {
        var status = archive ? ArchiveStatusTextBlock : HistoryOperationStatusTextBlock;
        status.Visibility = Visibility.Visible;
        if (string.IsNullOrWhiteSpace(folder) || !Directory.Exists(folder))
        {
            status.Text = archive ? "Arşiv klasörü bulunamadı. Listeyi yenileyip kaydı kontrol edin."
                : "Bu hakediş için çıktı klasörü henüz yok. Çıktılar ekranından PDF'leri kaydedebilirsiniz.";
            return;
        }
        try { Process.Start(new ProcessStartInfo { FileName = folder, UseShellExecute = true }); }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or System.ComponentModel.Win32Exception or InvalidOperationException)
        { status.Text = $"Klasör açılamadı: {error.Message}"; }
    }

}
