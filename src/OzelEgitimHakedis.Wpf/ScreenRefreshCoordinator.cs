namespace OzelEgitimHakedis.Wpf;

/// <summary>Ordered view subscriptions. Reentrant requests are queued, duplicate pending views are coalesced.</summary>
internal class ScreenRefreshCoordinator<TKey> where TKey:notnull
{
    private readonly Dictionary<TKey,Action> _subscriptions=new();
    private readonly Queue<TKey> _pending=new();
    private readonly HashSet<TKey> _queued=new();
    private bool _refreshing;
    public void Register(TKey view,Action refresh)=>_subscriptions[view]=refresh;
    public void Notify(params TKey[] views)
    {
        foreach(var view in views) if(_queued.Add(view)) _pending.Enqueue(view);
        if(_refreshing)return;
        _refreshing=true;
        var processed=new HashSet<TKey>();
        try
        {
            while(_pending.TryDequeue(out var view))
            {
                _queued.Remove(view);
                if(processed.Add(view))_subscriptions[view]();
            }
        }
        finally {_refreshing=false;_pending.Clear();_queued.Clear();}
    }
}

internal sealed class ScreenRefreshCoordinator : ScreenRefreshCoordinator<string> { }
