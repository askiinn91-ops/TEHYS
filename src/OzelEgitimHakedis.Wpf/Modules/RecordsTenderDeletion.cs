using System.Windows;
using OzelEgitimHakedis.Core.Models;

namespace OzelEgitimHakedis.Wpf.Modules;

internal sealed partial class RecordsController
{
    internal void DeleteTenderData()
    {
        var targets = _progressHistory
            .Where(p => !string.IsNullOrWhiteSpace(p.TenderNumber))
            .Select(p => new TenderDeletionTarget(p.TenderNumber!.Trim().ToUpperInvariant(), p.Input.ProgramType))
            .Distinct().ToArray();
        if (targets.Length == 0)
        {
            NightMessageBox.Show(View, "Silinebilecek hesaplanmış hakediş bulunamadı.", "Tümünü sil");
            return;
        }
        var picker = new TenderDeletionWindow(targets) { Owner = View };
        if (picker.ShowDialog() != true || picker.SelectedTarget is not { } target) return;
        var before = _progressHistory.ToArray();
        var selected = before.Where(p => p.Input.ProgramType == target.ProgramType &&
            string.Equals(p.TenderNumber?.Trim(), target.TenderNumber, StringComparison.OrdinalIgnoreCase)).ToArray();
        if (selected.Length == 0) return;
        var answer = NightMessageBox.Show(View,
            $"{target.DisplayText}\n\nYalnızca {selected.Length} hesaplanmış hakediş satırı silinecek. İhale, sözleşme, hat, yüklenici, iş artışı, taslak ve arşivler korunacak. İşlem geri alınamaz. Devam edilsin mi?",
            "Hesaplanmış hakedişleri sil", MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No);
        if (answer != MessageBoxResult.Yes) return;
        foreach (var payment in selected) _progressHistory.Remove(payment);
        if (!SavePersistedData(false))
        {
            _progressHistory.Clear();
            foreach (var payment in before) _progressHistory.Add(payment);
            RefreshViewsAfterPersistenceRollback();
            NightMessageBox.Show(View, "Hakedişler silinmedi. Kayıtlar geri alındı.", "Silme hatası", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }
        var ids = selected.Select(p => p.Id).ToHashSet();
        if (_state._editingHistoryId is Guid editing && ids.Contains(editing)) _state._editingHistoryId = null;
        if (_state._lastCalculatedHistoryId is Guid last && ids.Contains(last)) _state._lastCalculatedHistoryId = null;
        if (_state._periodEditingId is Guid period && ids.Contains(period))
        { _state._periodEditingId = null; _state._periodEditingInput = null; }
        _notifications.Refresh(ScreenRegion.History, ScreenRegion.Summary, ScreenRegion.Reports, ScreenRegion.HomeSummary, ScreenRegion.Acceptance);
        NightMessageBox.Show(View, $"{selected.Length} hesaplanmış hakediş satırı silindi.", "Silme tamamlandı");
    }
}
