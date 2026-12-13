namespace OzelEgitimHakedis.Wpf;

/// <summary>One shared lock for backup, restore and period transition; independent of window lifetime.</summary>
internal sealed class MaintenanceCoordinator
{
    private int _busy;
    public bool IsBusy=>Volatile.Read(ref _busy)!=0;
    public async Task RunAsync(Func<Task> action)
    {
        if(Interlocked.CompareExchange(ref _busy,1,0)!=0)throw new InvalidOperationException("Başka bir bakım işlemi devam ediyor.");
        try {await action();} finally {Volatile.Write(ref _busy,0);}
    }
    public async Task<T> RunAsync<T>(Func<Task<T>> action)
    {
        T result=default!;
        await RunAsync(async()=> {result=await action();});
        return result;
    }
    public static bool HasOpenWork(bool editing,IEnumerable<string?> fields,bool hasRows,IEnumerable<string?> amounts) =>
        editing || hasRows || fields.Any(text=>!string.IsNullOrWhiteSpace(text))
        || amounts.Any(text=>!string.IsNullOrWhiteSpace(text)&&(!TurkishMoneyInput.TryParse(text,out var value)||value!=0m));
}
