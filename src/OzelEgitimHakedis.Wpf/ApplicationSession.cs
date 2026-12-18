using System.Collections.ObjectModel;
using System.IO;
using OzelEgitimHakedis.Core.Models;
using OzelEgitimHakedis.Core.Services;

namespace OzelEgitimHakedis.Wpf;

/// <summary>Shared live data and persistence boundary. Generic editor rows keep this session independent of windows and controls.</summary>
internal sealed class ApplicationSession<TRoute, TContractor>
{
    public ObservableCollection<ContractDraftData> Contracts { get; } = new();
    public ObservableCollection<TRoute> Routes { get; } = new();
    public ObservableCollection<TContractor> Contractors { get; } = new();
    public ObservableCollection<ProgressPaymentHistoryData> Payments { get; } = new();
    public ProgressPaymentCalculationConstants Constants { get; set; } = ProgressPaymentCalculationConstants.Defaults;
    public List<ProgressPaymentCalculationConstantsChange> ConstantsHistory { get; set; } = new();
    public List<WorkIncreaseRecord> WorkIncreases { get; set; } = new();
    public List<HybridPaymentDraftData> SavedDrafts { get; set; } = new();
    public OehsProgramScopedApplicationDataStore Store { get; set; } = new();
    public bool LoadFailed { get; set; }

    public OehsApplicationData Load()
    {
        try
        {
            var data = Store.Load();
            var constants = data.CalculationConstants ?? ProgressPaymentCalculationConstants.Defaults;
            if (!constants.TryValidate(out var error))
                throw new OehsApplicationDataStoreException(
                    "Kaydedilmiş hesaplama sabitleri geçersiz. Güvenlik nedeniyle kayıt ve hesaplama durduruldu: " + error,
                    new InvalidDataException(error));
            WorkIncreases = (data.WorkIncreases ?? Array.Empty<WorkIncreaseRecord>()).ToList();
            Constants = constants;
            ConstantsHistory = (data.CalculationConstantsHistory ?? Array.Empty<ProgressPaymentCalculationConstantsChange>()).ToList();
            SavedDrafts = (data.HybridPaymentDrafts ?? Array.Empty<HybridPaymentDraftData>()).ToList();
            LoadFailed = false;
            return data;
        }
        catch (OehsApplicationDataStoreException) { LoadFailed = true; throw; }
    }

    public OehsApplicationData Capture(ContractDraftData? activeContract,
        Func<TRoute, RouteData> route, Func<TContractor, Contractor> contractor) => new(
            activeContract, Routes.Select(route).ToArray(), Contractors.Select(contractor).ToArray(),
            Payments.ToArray(), Contracts.ToArray(), Constants, ConstantsHistory.ToArray(), SavedDrafts.ToArray(), WorkIncreases.ToArray());

    public void Save(ContractDraftData? activeContract,
        Func<TRoute, RouteData> route, Func<TContractor, Contractor> contractor)
    {
        if (LoadFailed) throw new InvalidOperationException("Veri güvenli olarak yüklenemedi; kaydetme durduruldu.");
        Store.Save(Capture(activeContract, route, contractor));
    }
}
