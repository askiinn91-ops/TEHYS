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
internal sealed class ContractorsController
{
    private readonly IContractorsView _view;
    private readonly IContractorsState _state;
    private readonly WorkspaceNotifications _notifications;
    internal ContractorsCapabilities Capabilities {private get;set;}=null!;
    internal ContractorsController(IContractorsView view,IContractorsState state,WorkspaceNotifications notifications) {_view=view;_state=state;_notifications=notifications;}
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
    private System.Windows.Controls.Button CancelContractorEditButton => _view.CancelContractorEditButton;
    private System.Windows.Controls.Button ClearContractorButton => _view.ClearContractorButton;
    private System.Windows.Controls.TextBox ContractorBankTextBox => _view.ContractorBankTextBox;
    private System.Windows.Controls.TextBlock ContractorCountTextBlock => _view.ContractorCountTextBlock;
    private System.Windows.Controls.TextBlock ContractorEditingProgramTextBlock => _view.ContractorEditingProgramTextBlock;
    private System.Windows.Controls.TextBlock ContractorEditorTitleTextBlock => _view.ContractorEditorTitleTextBlock;
    private System.Windows.Controls.Border ContractorListEmptyBorder => _view.ContractorListEmptyBorder;
    private System.Windows.Controls.TextBlock ContractorListEmptyTextBlock => _view.ContractorListEmptyTextBlock;
    private System.Windows.Controls.TextBox ContractorNameTextBox => _view.ContractorNameTextBox;
    private System.Windows.Controls.ComboBox ContractorProgramComboBox => _view.ContractorProgramComboBox;
    private System.Windows.Controls.TextBox ContractorSearchTextBox => _view.ContractorSearchTextBox;
    private System.Windows.Controls.TextBlock ContractorStatusTextBlock => _view.ContractorStatusTextBlock;
    private System.Windows.Controls.TextBox ContractorTaxTextBox => _view.ContractorTaxTextBox;
    private System.Windows.Controls.Border ContractorValidationBanner => _view.ContractorValidationBanner;
    private System.Windows.Controls.TextBlock ContractorValidationMessageTextBlock => _view.ContractorValidationMessageTextBlock;
    private System.Windows.Controls.CheckBox ContractorVatExemptCheckBox => _view.ContractorVatExemptCheckBox;
    private System.Windows.Controls.ItemsControl ContractorsListBox => _view.ContractorsListBox;
    private System.Windows.Controls.ComboBox ProgressContractorComboBox => _view.ProgressContractorComboBox;
    private System.Windows.Controls.Button SaveContractorButton => _view.SaveContractorButton;
    private bool IsArchiveEditing {get=>_state.IsArchiveEditing;}
    private ArchiveCorrectionSection _archiveCorrectionSection {get=>_state._archiveCorrectionSection;set=>_state._archiveCorrectionSection=value;}
    private ObservableCollection<ContractorDraft> _contractors {get=>_state._contractors;}
    private ObservableCollection<ContractDraftData> _contracts {get=>_state._contracts;}
    private ProgressPaymentArchive? _editingArchiveSnapshot {get=>_state._editingArchiveSnapshot;set=>_state._editingArchiveSnapshot=value;}
    private string? _editingContractorKey {get=>_state._editingContractorKey;set=>_state._editingContractorKey=value;}
    private HistoryCorrectionSection _historyCorrectionSection {get=>_state._historyCorrectionSection;set=>_state._historyCorrectionSection=value;}
    private RouteDraftCache<MultiRoutePaymentDraftRow> _multiRouteDraftCache {get=>_state._multiRouteDraftCache;}
    private ObservableCollection<ProgressPaymentHistoryData> _progressHistory {get=>_state._progressHistory;}
    private ObservableCollection<RouteDraft> _routes {get=>_state._routes;}
    private bool _suppressArchiveDirtyTracking {get=>_state._suppressArchiveDirtyTracking;set=>_state._suppressArchiveDirtyTracking=value;}
    private bool _suppressSelectionEvents {get=>_state._suppressSelectionEvents;set=>_state._suppressSelectionEvents=value;}
    private void ClearArchiveCorrectionState() => Capabilities.ClearArchiveCorrectionState();
    private bool ConfirmLiveHistoryCorrection(string sectionName, ProgressPaymentHistoryData? proposedPayment = null) => Capabilities.ConfirmLiveHistoryCorrection(sectionName, proposedPayment);
    private ContractorDraft? FindContractor(

        string taxOrIdentityNumber,

        TransportationProgramType? programType = null) => Capabilities.FindContractor(taxOrIdentityNumber, programType);
    private ContractorDraft? FindContractorByKey(string? key) => Capabilities.FindContractorByKey(key);
    private bool IsArchiveCorrectionFor(ArchiveCorrectionSection section) => Capabilities.IsArchiveCorrectionFor(section);
    private void NavigateToArchives() => Capabilities.NavigateToArchives();
    private void RefreshViewsAfterHistoryCorrection() => Capabilities.RefreshViewsAfterHistoryCorrection();
    private void RefreshViewsAfterPersistenceRollback() => Capabilities.RefreshViewsAfterPersistenceRollback();
    private void RekeyHybridDrafts(RouteDraft oldRoute, RouteDraft updatedRoute) => Capabilities.RekeyHybridDrafts(oldRoute, updatedRoute);
    private void RestoreHybridDraftIdentitySnapshot(

        IReadOnlyList<HybridPaymentDraftData> saved,

        IReadOnlyList<KeyValuePair<string,MultiRoutePaymentDraftRow>> cache,

        IReadOnlyList<RouteDraft> routes) => Capabilities.RestoreHybridDraftIdentitySnapshot(saved, cache, routes);
    private void RestoreLiveDataCollections(

        IReadOnlyList<ContractDraftData> contracts,

        IReadOnlyList<ContractorDraft> contractors,

        IReadOnlyList<RouteDraft> routes,

        IReadOnlyList<ProgressPaymentHistoryData> history) => Capabilities.RestoreLiveDataCollections(contracts, contractors, routes, history);
    private bool SaveArchiveCorrectionSnapshot(ProgressPaymentArchive updatedArchive, string sectionName) => Capabilities.SaveArchiveCorrectionSnapshot(updatedArchive, sectionName);
    private bool SavePersistedData(bool showErrorDialog = true) => Capabilities.SavePersistedData(showErrorDialog);
    private void SetLiveHistoryCorrectionContext(Guid targetId, HistoryCorrectionSection section) => Capabilities.SetLiveHistoryCorrectionContext(targetId, section);
    private bool TryGetSelectedTransportationProgramType(out TransportationProgramType programType) => Capabilities.TryGetSelectedTransportationProgramType(out programType);
    private List<HybridPaymentDraftData> SavedHybridPaymentDrafts => Capabilities.SavedHybridPaymentDrafts();


    internal void SaveArchivedContractorCorrection()
    {
        var archive = _editingArchiveSnapshot!;
        ClearContractorValidation();

        var name = ContractorNameTextBox.Text.Trim();
        var tax = OehsIdentityService.NormalizeIdentity(ContractorTaxTextBox.Text);

        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(tax))
        {
            if (string.IsNullOrWhiteSpace(name)) MarkInvalid(ContractorNameTextBox);
            if (string.IsNullOrWhiteSpace(tax)) MarkInvalid(ContractorTaxTextBox);
            ShowContractorValidation("Firma adı ve TC / Vergi No zorunludur.");
            return;
        }

        var updatedContractor = new Contractor(
            name,
            tax,
            archive.Contractor.Address,
            archive.Contractor.Phone,
            archive.Contractor.Email,
            ContractorBankTextBox.Text.Trim(),
            archive.Contractor.ContactPerson,
            archive.Contract.ProgramType,
            ContractorVatExemptCheckBox.IsChecked == true);

        var updatedContract = archive.Contract with
        {
            ContractorName = name,
            ContractorTaxOrIdentityNumber = tax,
            BankAccountNumber = updatedContractor.BankAccountNumber
        };

        var payment = archive.ProgressPayment with
        {
            ContractorName = name,
            ContractorTaxOrIdentityNumber = tax,
            BankAccountNumber = updatedContractor.BankAccountNumber
        };

        var route = archive.Route with { ContractorTaxOrIdentityNumber = tax };

        var updatedPreviousPayments = archive.PreviousPayments
            .Select(previous => previous with
            {
                ContractorName = name,
                ContractorTaxOrIdentityNumber = tax,
                BankAccountNumber = updatedContractor.BankAccountNumber
            })
            .ToArray();

        SaveArchiveCorrectionSnapshot(
            archive with
            {
                Contract = updatedContract,
                Contractor = updatedContractor,
                Route = route,
                ProgressPayment = payment,
                PreviousPayments = updatedPreviousPayments,
                PdfFileName = BuildArchivePdfFileName(payment)
            },
            "Yüklenici firma");
    }


    internal void SaveContractorButton_Click(object sender, RoutedEventArgs e)
    {
        ClearContractorValidation();
        if (IsArchiveEditing)
        {
            if (IsArchiveCorrectionFor(ArchiveCorrectionSection.Contractor))
            {
                SaveArchivedContractorCorrection();
            }
            else
            {
                ShowAlreadyRegistered("Arşiv düzeltmesi devam ediyor. Önce ilgili düzenleme panelindeki DÜZENLEME İPTAL işlemini tamamlayın.");
            }
            return;
        }


        var name = ContractorNameTextBox.Text.Trim();
        var tax = OehsIdentityService.NormalizeIdentity(ContractorTaxTextBox.Text);
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(tax))
        {
            if (string.IsNullOrWhiteSpace(name)) MarkInvalid(ContractorNameTextBox);
            if (string.IsNullOrWhiteSpace(tax)) MarkInvalid(ContractorTaxTextBox);
            ShowContractorValidation("Firma adı ve TC / Vergi No zorunludur.");
            return;
        }

        var editingContractor = FindContractorByKey(_editingContractorKey);
        if (!string.IsNullOrWhiteSpace(_editingContractorKey) && editingContractor is null)
        {
            ShowContractorValidation("Düzenlenen firma bulunamadı. Düzenlemeyi iptal edip yeni kayıt açın; firma kaydedilmedi.");
            return;
        }
        if (editingContractor is null &&
            !TryGetSelectedTransportationProgramType(out _))
        {
            MarkInvalid(ContractorProgramComboBox);
            ShowContractorValidation("Önce TAŞIMA PROGRAMI alanından Özel Eğitim Taşıma veya Temel Eğitim/Ortaöğretim Taşıma programını seçin. Firma kaydedilmedi.");
            return;
        }

        var contractorProgramType = editingContractor?.ProgramType ??
            (TryGetSelectedTransportationProgramType(out var selectedContractorProgram)
                ? selectedContractorProgram
                : throw new InvalidOperationException("Yeni firma için taşıma programı seçilmelidir."));
        var duplicate = _contractors.FirstOrDefault(x =>
            x.ProgramType == contractorProgramType &&
            string.Equals(
                OehsIdentityService.NormalizeIdentity(x.TaxOrIdentityNumber),
                tax,
                StringComparison.Ordinal) &&
            !ReferenceEquals(x, editingContractor));

        if (duplicate is not null)
        {
            MarkInvalid(ContractorTaxTextBox);
            ShowContractorValidation($"Bu TC / Vergi No ile '{duplicate.Name}' aynı programda zaten kayıtlı. Listeden DÜZENLE düğmesini kullanın; mükerrer firma oluşturulmadı.");
            return;
        }

        var updated = new ContractorDraft(
            name,
            tax,
            editingContractor?.Address ?? string.Empty,
            editingContractor?.Phone ?? string.Empty,
            editingContractor?.Email ?? string.Empty,
            ContractorBankTextBox.Text.Trim(),
            editingContractor?.ContactPerson ?? string.Empty,
            contractorProgramType,
            ContractorVatExemptCheckBox.IsChecked == true);

        if (!ConfirmLiveHistoryCorrection("Yüklenici bilgileri"))
            return;

        var contractsBeforeSave = _contracts.ToArray();
        var contractorsBeforeSave = _contractors.ToArray();
        var routesBeforeSave = _routes.ToArray();
        var hybridDraftsBeforeSave = SavedHybridPaymentDrafts.ToArray();
        var hybridKeysBeforeSave = _multiRouteDraftCache.ToArray();
        var historyBeforeSave = _progressHistory.ToArray();
        var editingContractorKeyBeforeSave = _editingContractorKey;

        if (_editingContractorKey is null)
        {
            _contractors.Add(updated);
        }
        else
        {
            var existing = FindContractorByKey(_editingContractorKey);

            if (existing is null)
                _contractors.Add(updated);
            else
            {
                var index = _contractors.IndexOf(existing);
                try
                {
                    UpdateReferencesForContractorEdit(existing, updated);
                    _contractors[index] = updated;
                }
                catch (ProgressPaymentPropagationException ex)
                {
                    ContractorStatusTextBlock.Text = $"Firma kaydedilmedi: {ex.Message}";
                    return;
                }
            }
        }

        if (!SavePersistedData())
        {
            RestoreHybridDraftIdentitySnapshot(hybridDraftsBeforeSave,hybridKeysBeforeSave,routesBeforeSave);
            RestoreLiveDataCollections(
                contractsBeforeSave, contractorsBeforeSave, routesBeforeSave, historyBeforeSave);
            _editingContractorKey = editingContractorKeyBeforeSave;
            RefreshViewsAfterPersistenceRollback();
            SetContractorEditorMode(!string.IsNullOrWhiteSpace(editingContractorKeyBeforeSave));
            ContractorStatusTextBlock.Text =
                "Firma kaydı diske yazılamadı. Bellekteki değişiklik geri alındı; form bilgileri yeniden deneyebilmeniz için korundu.";
            return;
        }

        _editingContractorKey = null;
        _notifications.Publish(WorkspaceChange.ContractorCommitted);
        if (_historyCorrectionSection == HistoryCorrectionSection.Contractor)
            RefreshViewsAfterHistoryCorrection();

        ClearContractorButton_Click(sender, e);
        ContractorStatusTextBlock.Text = $"Firma ve KDV istisnası kaydedildi: {name}.";
    }



    internal bool IsVatExemptForCurrentFirm(ContractDraftData? contract)
    {
        if (_editingArchiveSnapshot is not null)
            return _editingArchiveSnapshot.ProgressPayment.Input.IsVatExempt;

        if (ProgressContractorComboBox.SelectedItem is ContractorDraft selectedFirm)
            return selectedFirm.VatExempt;

        return contract?.VatExempt == true;
    }



    internal bool HasLegacyContractVatExemption(string taxOrIdentityNumber, TransportationProgramType programType)
    {
        var normalizedIdentity = OehsIdentityService.NormalizeIdentity(taxOrIdentityNumber);
        return _contracts.Any(contract =>
            contract.VatExempt && contract.ProgramType == programType &&
            string.Equals(
                OehsIdentityService.NormalizeIdentity(contract.ContractorTaxOrIdentityNumber),
                normalizedIdentity,
                StringComparison.Ordinal));
    }



    internal void ContractorVatExemptCheckBox_Changed(object sender, RoutedEventArgs e)
    {
        if (!IsInitialized || _suppressSelectionEvents || IsArchiveEditing)
            return;

        var selectedState = ContractorVatExemptCheckBox.IsChecked == true ? "İSTİSNA VAR" : "İSTİSNA YOK";
        ContractorStatusTextBlock.Text =
            $"KDV istisnası firma kartında {selectedState} olarak seçildi; kalıcı olması için FİRMA KAYDET düğmesine basın.";
    }



    internal void EditContractorButton_Click(object sender, RoutedEventArgs e)
    {
        if (IsArchiveEditing)
        {
            ShowContractorValidation("Arşiv düzeltmesi sürüyor. Önce değişiklikleri kaydedin veya düzenlemeyi iptal edin.");
            return;
        }
        if (sender is not Button { Tag: ContractorDraft contractor })
            return;
        ClearArchiveCorrectionState();
        ClearContractorValidation();

        _editingContractorKey = BuildContractorKey(contractor);
        SetContractorEditorMode(true);
        ContractorNameTextBox.Text = contractor.Name;
        ContractorTaxTextBox.Text = contractor.TaxOrIdentityNumber;
        ContractorBankTextBox.Text = contractor.BankAccountNumber;
        ContractorVatExemptCheckBox.IsChecked = contractor.VatExempt;
        ContractorStatusTextBlock.Text = $"Düzenlenen firma: {contractor.Name}. Programı korunur; değişiklikleri kaydederek tamamlayın.";
    }



    internal void CancelContractorEditButton_Click(object sender, RoutedEventArgs e)
    {
        var archiveCorrection = IsArchiveCorrectionFor(ArchiveCorrectionSection.Contractor);
        ClearArchiveCorrectionState();
        _editingContractorKey = null;
        ClearContractorEditorFields();
        SetContractorEditorMode(false);

        if (archiveCorrection)
        {
            NavigateToArchives();
            return;
        }

        ContractorStatusTextBlock.Text = "Firma düzenlemesi iptal edildi; kayıt değiştirilmedi.";
    }



    internal void DeleteContractorButton_Click(object sender, RoutedEventArgs e)
    {
        if (IsArchiveEditing)
        {
            ShowContractorValidation("Arşiv düzeltmesi sürerken kayıtlı firma silinemez. Önce düzenlemeyi tamamlayın veya iptal edin.");
            return;
        }
        if (sender is not Button { Tag: ContractorDraft contractor })
            return;
        ClearContractorValidation();

        var normalizedContractorIdentity = OehsIdentityService.NormalizeIdentity(contractor.TaxOrIdentityNumber);
        var usedByContract = _contracts.Any(x => x.ProgramType == contractor.ProgramType && string.Equals(
            OehsIdentityService.NormalizeIdentity(x.ContractorTaxOrIdentityNumber),
            normalizedContractorIdentity, StringComparison.Ordinal));
        var usedByRoute = _routes.Any(x => x.ProgramType == contractor.ProgramType && string.Equals(
            OehsIdentityService.NormalizeIdentity(x.ContractorTaxOrIdentityNumber),
            normalizedContractorIdentity, StringComparison.Ordinal));
        var usedByHistory = _progressHistory.Any(x => x.Input.ProgramType == contractor.ProgramType && string.Equals(
            OehsIdentityService.NormalizeIdentity(x.ContractorTaxOrIdentityNumber),
            normalizedContractorIdentity, StringComparison.Ordinal));

        if (usedByContract || usedByRoute || usedByHistory)
        {
            ShowContractorValidation($"'{contractor.Name}' kayıtlı ihale, hat veya hakedişte kullanılıyor. Önce ilişkili kayıtları düzeltin; firma silinmedi.");
            return;
        }

        var result = NightMessageBox.Show(
            $"'{contractor.Name}' firması silinsin mi? Bu işlem geri alınamaz.",
            "Yüklenici Firmayı Sil", MessageBoxButton.YesNo, MessageBoxImage.Warning);
        if (result != MessageBoxResult.Yes)
            return;

        var wasEditingDeletedFirm = ReferenceEquals(FindContractorByKey(_editingContractorKey), contractor);
        var index = _contractors.IndexOf(contractor);
        if (index < 0) return;
        _contractors.RemoveAt(index);

        if (!SavePersistedData())
        {
            _contractors.Insert(index, contractor);
            RefreshViewsAfterPersistenceRollback();
            ContractorStatusTextBlock.Text =
                "Firma silinemedi: disk kaydı başarısız oldu; firma tekrar listeye alındı.";
            return;
        }

        _notifications.Publish(WorkspaceChange.ContractorCommitted);
        if (wasEditingDeletedFirm)
            ClearContractorButton_Click(sender, e);
        ContractorStatusTextBlock.Text = $"Firma silindi: {contractor.Name}.";
    }



    internal void ClearContractorButton_Click(object sender, RoutedEventArgs e)
    {
        ClearArchiveCorrectionState();
        _editingContractorKey = null;
        ClearContractorEditorFields();
        SetContractorEditorMode(false);
        ContractorStatusTextBlock.Text = "Yeni firma kaydı için alanlar temizlendi.";
    }



    internal void UpdateContractorSummary()
    {
        RefreshContractorList();
    }



    internal void TransportProgramTypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!IsInitialized || _suppressSelectionEvents || IsArchiveEditing)
            return;

        RefreshViews(ScreenRegion.ContractSelection, ScreenRegion.Routes, ScreenRegion.ContractSummary, ScreenRegion.HomeSummary, ScreenRegion.Contractors, ScreenRegion.RouteSummary);
        }



    internal void UpdateReferencesForContractorEdit(ContractorDraft oldContractor, ContractorDraft updated)
    {
        var oldCore = new Contractor(
            oldContractor.Name,
            oldContractor.TaxOrIdentityNumber,
            oldContractor.Address,
            oldContractor.Phone,
            oldContractor.Email,
            oldContractor.BankAccountNumber,
            oldContractor.ContactPerson,
            oldContractor.ProgramType,
            oldContractor.VatExempt);

        var newCore = new Contractor(
            updated.Name,
            updated.TaxOrIdentityNumber,
            updated.Address,
            updated.Phone,
            updated.Email,
            updated.BankAccountNumber,
            updated.ContactPerson,
            updated.ProgramType,
            updated.VatExempt);

        // Önce tüm türetilmiş hakedişler doğrulanır; hata halinde hiçbir kaynak
        // koleksiyonu değiştirilmez.
        var propagated = ProgressPaymentPropagationService.RecalculateForContractorChange(
            _progressHistory.ToArray(),
            oldCore,
            newCore);

        var normalizedOld = OehsIdentityService.NormalizeIdentity(oldContractor.TaxOrIdentityNumber);
        var routeUpdates = _routes
            .Select((route, index) => (route, index))
            .Where(x => x.route.ProgramType == oldContractor.ProgramType)
            .Where(x => string.Equals(
                OehsIdentityService.NormalizeIdentity(x.route.ContractorTaxOrIdentityNumber),
                normalizedOld,
                StringComparison.Ordinal))
            .Select(x => (x.index, route: x.route with
            {
                ContractorTaxOrIdentityNumber = newCore.TaxOrIdentityNumber,
                ContractorName = newCore.Name
            }))
            .ToArray();

        foreach (var item in routeUpdates)
        {
            RekeyHybridDrafts(_routes[item.index],item.route);
            _routes[item.index] = item.route;
        }

        for (var index = 0; index < _contracts.Count; index++)
        {
            var contract = _contracts[index];
            if (contract.ProgramType == oldContractor.ProgramType &&
                string.Equals(
                    OehsIdentityService.NormalizeIdentity(contract.ContractorTaxOrIdentityNumber),
                    normalizedOld,
                    StringComparison.Ordinal))
            {
                _contracts[index] = contract with
                {
                    ContractorName = newCore.Name,
                    ContractorTaxOrIdentityNumber = newCore.TaxOrIdentityNumber,
                    BankAccountNumber = newCore.BankAccountNumber
                };
            }
        }

        _progressHistory.Clear();
        foreach (var item in propagated)
            _progressHistory.Add(item);
    }


    internal void ContractorSearch_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (IsInitialized && !_suppressSelectionEvents) RefreshContractorList();
    }



    internal void RefreshContractorList()
    {
        var hasProgram = TryGetSelectedTransportationProgramType(out var program);
        var scope = _contractors.Where(firm => !hasProgram || firm.ProgramType == program).ToArray();
        var search = ContractorSearchTextBox.Text.Trim();
        var normalizedSearch = OehsIdentityService.NormalizeIdentity(search);
        var shown = scope.Where(firm => search.Length == 0 ||
            PanelSearchCulture.CompareInfo.IndexOf(firm.Name, search, CompareOptions.IgnoreCase) >= 0 ||
            normalizedSearch.Length > 0 && (
                OehsIdentityService.NormalizeIdentity(firm.TaxOrIdentityNumber).Contains(normalizedSearch, StringComparison.Ordinal) ||
                OehsIdentityService.NormalizeIdentity(firm.BankAccountNumber).Contains(normalizedSearch, StringComparison.Ordinal)))
            .OrderBy(firm => firm.Name, PanelNameComparer).ToArray();
        ContractorsListBox.ItemsSource = shown;
        ContractorCountTextBlock.Text = $"{shown.Length} / {scope.Length} firma";
        ContractorListEmptyBorder.Visibility = shown.Length == 0 ? Visibility.Visible : Visibility.Collapsed;
        ContractorListEmptyTextBlock.Text = scope.Length == 0
            ? "Henüz kayıt yok. Firma bilgilerini doldurup kaydedin."
            : "Aramanıza uygun firma bulunamadı.";
    }



    internal void ClearContractorValidation()
    {
        ContractorValidationBanner.Visibility = Visibility.Collapsed;
        ContractorValidationMessageTextBlock.Text = string.Empty;
        ClearInvalid(ContractorNameTextBox);
        ClearInvalid(ContractorTaxTextBox);
        ClearInvalid(ContractorProgramComboBox);
    }



    internal void ShowContractorValidation(string message)
    {
        ContractorValidationMessageTextBlock.Text = message;
        ContractorValidationBanner.Visibility = Visibility.Visible;
        ContractorStatusTextBlock.Text = message;
    }



    internal void ClearContractorEditorFields()
    {
        ContractorNameTextBox.Clear();
        ContractorTaxTextBox.Clear();
        ContractorBankTextBox.Clear();
        ContractorVatExemptCheckBox.IsChecked = false;
        ClearContractorValidation();
    }



    internal void SetContractorEditorMode(bool editing)
    {
        SaveContractorButton.Content = editing ? "DEĞİŞİKLİKLERİ KAYDET" : "FİRMAYI KAYDET";
        CancelContractorEditButton.Visibility = editing ? Visibility.Visible : Visibility.Collapsed;
        ClearContractorButton.IsEnabled = !editing;
        ClearContractorButton.Visibility = editing ? Visibility.Collapsed : Visibility.Visible;
        ContractorEditorTitleTextBlock.Text = editing ? "Firma kaydını düzenle" : "Firma bilgileri";
        ContractorProgramComboBox.Visibility = editing ? Visibility.Collapsed : Visibility.Visible;
        ContractorEditingProgramTextBlock.Visibility = editing ? Visibility.Visible : Visibility.Collapsed;
        var program = IsArchiveCorrectionFor(ArchiveCorrectionSection.Contractor)
            ? _editingArchiveSnapshot!.Contract.ProgramType
            : FindContractorByKey(_editingContractorKey)?.ProgramType;
        ContractorEditingProgramTextBlock.Text = program == TransportationProgramType.BasicOrSecondary
            ? "Temel Eğitim/Ortaöğretim Taşıma" : program.HasValue ? "Özel Eğitim Taşıma" : string.Empty;
    }



    internal void BeginContractorHistoryEdit(ProgressPaymentHistoryData item)
    {
        if (IsArchiveEditing)
        {
            _suppressArchiveDirtyTracking = true;
            _archiveCorrectionSection = ArchiveCorrectionSection.Contractor;
            var archivedContractor = _editingArchiveSnapshot!.Contractor;
            _editingContractorKey = null;
            ContractorNameTextBox.Text = archivedContractor.Name;
            ContractorTaxTextBox.Text = archivedContractor.TaxOrIdentityNumber;
            ContractorBankTextBox.Text = archivedContractor.BankAccountNumber;
            ContractorVatExemptCheckBox.IsChecked = archivedContractor.VatExempt ?? _editingArchiveSnapshot.ProgressPayment.Input.IsVatExempt;
            ClearContractorValidation();
            NavigateTo("Contractors");
            // Panel geçişinden sonra editör modunu son kez uygula.
            SetContractorEditorMode(true);
            ContractorStatusTextBlock.Text =
                "ARŞİV DÜZELTME MODU: firma bilgilerini güncelleyin. Değişiklikleri kaydettiğinizde bu arşivin yeni revizyonu oluşturulur.";
            _suppressArchiveDirtyTracking = false;
            return;
        }

        var contractor = FindContractor(item.ContractorTaxOrIdentityNumber ?? string.Empty, item.Input.ProgramType);

        if (contractor is null)
        {
            ShowAlreadyRegistered("Bu hakedişin bağlı olduğu yüklenici firma bulunamadı.");
            return;
        }

        _editingContractorKey = BuildContractorKey(contractor);
        SetContractorEditorMode(true);
        ContractorNameTextBox.Text = contractor.Name;
        ContractorTaxTextBox.Text = contractor.TaxOrIdentityNumber;
        ContractorBankTextBox.Text = contractor.BankAccountNumber;
        ContractorVatExemptCheckBox.IsChecked = contractor.VatExempt;
        ClearContractorValidation();
        NavigateTo("Contractors");
        ContractorStatusTextBlock.Text = "Hakedişten gelen düzenleme: Firma bilgilerini değiştirip DEĞİŞİKLİKLERİ KAYDET düğmesini kullanın.";
        SetLiveHistoryCorrectionContext(item.Id, HistoryCorrectionSection.Contractor);
    }

    
    internal ContractorsEditorInput ReadCorrectionInput()=>new(
        new EditorFieldValue(ContractorNameTextBox.Text),
        new EditorFieldValue(ContractorTaxTextBox.Text),
        new EditorFieldValue(ContractorBankTextBox.Text),
        new EditorFieldValue(IsChecked:ContractorVatExemptCheckBox.IsChecked));
    internal void ClearArchivedContractorInputs() { _editingContractorKey=null;ContractorNameTextBox.Clear();ContractorTaxTextBox.Clear();ContractorBankTextBox.Clear();
ContractorStatusTextBlock.Text="Arşiv yüklenicisi güncellendi; giriş alanları temizlendi."; }
    internal void ObserveContractorTraceChanges(Action refresh)
    {ContractorVatExemptCheckBox.Checked+=(_,_)=>refresh();ContractorVatExemptCheckBox.Unchecked+=(_,_)=>refresh();}
    internal IEnumerable<string?> ReadOpenDefinitionFields()=>new[]{ContractorNameTextBox.Text,ContractorTaxTextBox.Text};
}
