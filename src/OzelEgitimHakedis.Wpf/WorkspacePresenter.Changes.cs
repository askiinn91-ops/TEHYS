using System.Windows;
using System.Windows.Controls;
using OzelEgitimHakedis.Core.Models;
using OzelEgitimHakedis.Core.Services;
using static OzelEgitimHakedis.Wpf.WorkspaceModels;

namespace OzelEgitimHakedis.Wpf;

internal sealed partial class WorkspacePresenter
{
    internal void DeleteTenderData() => _records.DeleteTenderData();

    internal ContractChangePage CreateContractChangePage(bool increase)
        => new(increase, State._contracts,
            contract => State._routes.Where(r => ContractSelectionPolicy.IsRouteForContract(
                State._contracts, WorkspaceIdentity.ToCoreRoute(r), contract)).ToArray(),
            State.Session.WorkIncreases, SaveContractChange);

    private bool SaveContractChange(ContractDraftData contract, WorkIncreaseRecord? increase, ContractTimeExtension? extension)
    {
        if (State.IsArchiveEditing) return false;
        if (increase is not null)
        {
            var route = State._routes.Select(WorkspaceIdentity.ToCoreRoute)
                .Where(r => ContractSelectionPolicy.IsRouteForContract(State._contracts, r, contract))
                .FirstOrDefault(r => WorkIncreasePeriodService.Matches(r, increase));
            if (route is null) return false;
            increase = increase with { PreviousDailyPrice = WorkIncreasePeriodService.PreviousPrice(
                route, increase, State.Session.WorkIncreases, State._progressHistory, State.Session.SavedDrafts) };
            State.Session.WorkIncreases.Add(increase);
            if (_data.SavePersistedData(false)) return true;
            State.Session.WorkIncreases.Remove(increase);
            return false;
        }
        var index = State._contracts.IndexOf(contract);
        if (index < 0) return false;
        State._contracts[index] = contract with { TimeExtension = extension };
        if (_data.SavePersistedData(false))
        {
            _notifications.Publish(WorkspaceChange.ContractCommitted);
            return true;
        }
        State._contracts[index] = contract;
        return false;
    }

    internal void TotalPaymentAdjustment_Click() => _payment.EditTotalPaymentAdjustment();

    internal void PaymentAdjustment_Click(object sender, RoutedEventArgs e)
        => _payment.EditPaymentAdjustment(sender);
}
