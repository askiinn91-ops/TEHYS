namespace OzelEgitimHakedis.Wpf;
internal enum ScreenRegion { HomeOperations, Acceptance, Archives, ContractSelection, ContractSummary, Contractors, History, HomeSummary, Reports, Routes, RouteSummary, Summary }
internal enum WorkspaceChange { PaymentBatchCommitted, PaymentCommitted, PaymentRolledBack, ContractCommitted, ContractorCommitted, RouteCommitted, ContractRemoved }

/// <summary>Semantic commit notifications are published only after successful persistence and editor-state reconciliation.</summary>
internal sealed class WorkspaceNotifications
{
    private readonly ScreenRefreshCoordinator<ScreenRegion> _refresh=new();
    private readonly Dictionary<WorkspaceChange,List<ScreenRegion>> _subscriptions=new()
    {
        [WorkspaceChange.PaymentBatchCommitted]=new(){ScreenRegion.History, ScreenRegion.Summary, ScreenRegion.Reports, ScreenRegion.HomeSummary, ScreenRegion.Acceptance, ScreenRegion.Archives},
        [WorkspaceChange.PaymentCommitted]=new(){ScreenRegion.History, ScreenRegion.Summary, ScreenRegion.Reports, ScreenRegion.HomeSummary, ScreenRegion.Acceptance},
        [WorkspaceChange.PaymentRolledBack]=new(){ScreenRegion.History, ScreenRegion.Summary, ScreenRegion.Reports, ScreenRegion.HomeSummary, ScreenRegion.Acceptance},
        [WorkspaceChange.ContractCommitted]=new(){ScreenRegion.ContractSelection, ScreenRegion.HomeSummary, ScreenRegion.ContractSummary},
        [WorkspaceChange.ContractorCommitted]=new(){ScreenRegion.Contractors, ScreenRegion.ContractSelection, ScreenRegion.HomeSummary},
        [WorkspaceChange.RouteCommitted]=new(){ScreenRegion.RouteSummary, ScreenRegion.Routes},
        [WorkspaceChange.ContractRemoved]=new(){ScreenRegion.ContractSelection, ScreenRegion.Routes, ScreenRegion.RouteSummary, ScreenRegion.ContractSummary, ScreenRegion.HomeSummary, ScreenRegion.Acceptance},
    };
    public void Subscribe(ScreenRegion region,Action action)=>_refresh.Register(region,action);
    public void Subscribe(WorkspaceChange change,ScreenRegion region)
    {
        var views=_subscriptions[change];
        if(!views.Contains(region))views.Add(region);
    }
    public void Refresh(params ScreenRegion[] regions)=>_refresh.Notify(regions);
    public void Publish(WorkspaceChange change)=>_refresh.Notify(_subscriptions[change].ToArray());
}
