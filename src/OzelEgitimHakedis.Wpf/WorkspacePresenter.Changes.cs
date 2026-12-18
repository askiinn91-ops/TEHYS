using System.Windows;
using System.Windows.Controls;
using OzelEgitimHakedis.Core.Models;
using static OzelEgitimHakedis.Wpf.WorkspaceModels;

namespace OzelEgitimHakedis.Wpf;

internal sealed partial class WorkspacePresenter
{
    internal void OpenContractChange(bool increase)
    {
        if (State.IsArchiveEditing)
        {
            NightMessageBox.Show("Önce arşiv düzeltmesini tamamlayın veya iptal edin.", "TEHYS", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (State._contracts.Count == 0)
        {
            NightMessageBox.Show("Önce bir ihale kaydı oluşturun.", "TEHYS", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var picker = new ContractChangeSelectionWindow(State._contracts, increase) { Owner = _view };
        if (picker.ShowDialog() != true || picker.SelectedContract is not { } contract) return;
        var routes = State._routes.Where(r => ContractSelectionPolicy.IsRouteForContract(
            State._contracts, WorkspaceIdentity.ToCoreRoute(r), contract)).ToArray();
        if (increase && routes.Length == 0)
        {
            NightMessageBox.Show("Bu ihaleye bağlı hat bulunamadı.", "TEHYS", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var dialog = new ContractChangeWindow(contract, increase ? routes : null, State.Session.WorkIncreases) { Owner = _view };
        if (dialog.ShowDialog() != true) return;
        if (increase && dialog.Increase is { } item)
        {
            State.Session.WorkIncreases.Add(item);
            if (!_data.SavePersistedData()) State.Session.WorkIncreases.Remove(item);
            return;
        }
        var index = State._contracts.IndexOf(contract);
        if (index < 0) return;
        State._contracts[index] = contract with { TimeExtension = dialog.Extension };
        if (!_data.SavePersistedData()) State._contracts[index] = contract;
    }

    internal void TotalPaymentAdjustment_Click() => _payment.EditTotalPaymentAdjustment();

    internal void PaymentAdjustment_Click(object sender, RoutedEventArgs e)
        => _payment.EditPaymentAdjustment(sender);
}
