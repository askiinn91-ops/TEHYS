using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using OzelEgitimHakedis.Core.Models;
using OzelEgitimHakedis.Core.Services;
namespace OzelEgitimHakedis.Wpf;

internal abstract class ObservableWorkspaceModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;
    protected bool Set<T>(ref T field,T value,[CallerMemberName]string? name=null)
    {
        if(EqualityComparer<T>.Default.Equals(field,value))return false;
        field=value;Changed(name);return true;
    }
    protected void Changed(string? name)=>PropertyChanged?.Invoke(this,new(name));
}

internal sealed class PaymentWorkspaceViewModel<TRow> : ObservableWorkspaceModel where TRow:class
{
    public ObservableCollection<TRow> Rows { get; }=new();
    public RouteDraftCache<TRow> Drafts { get; }=new();
    public ScreenSelectionState Selection { get; }=new();
    private Guid? _editingId;
    public Guid? EditingId {get=>_editingId;set {if(Set(ref _editingId,value))Changed(nameof(IsEditing));}}
    private Guid? _lastCalculatedId;
    public Guid? LastCalculatedId {get=>_lastCalculatedId;set=>Set(ref _lastCalculatedId,value);}
    private string _validationMessage="";
    public string ValidationMessage {get=>_validationMessage;set=>Set(ref _validationMessage,value);}
    private ProgressPaymentCalculation? _result;
    public ProgressPaymentCalculation? Result {get=>_result;set=>Set(ref _result,value);}
    public bool IsEditing=>EditingId.HasValue;
    private PaymentEditorPresentation _editor=new(false,false,false);
    public PaymentEditorPresentation Editor {get=>_editor;private set=>Set(ref _editor,value);}
    public void SetEditorMode(bool editing,bool archived,bool calculated)=>Editor=new(editing,archived,calculated);
    private PaymentFormData _form=new();
    public PaymentFormData Form {get=>_form;set=>Set(ref _form,value);}
}

internal sealed class RecordsWorkspaceViewModel<THistory,TArchive,TArchiveSection,THistorySection> : ObservableWorkspaceModel
    where TArchiveSection:struct,Enum where THistorySection:struct,Enum
{
    public ObservableCollection<THistory> History { get; }=new();
    public ObservableCollection<TArchive> Archives { get; }=new();
    public CorrectionSession<TArchiveSection,THistorySection> Corrections { get; }=new();
    public ScreenSelectionState Selection { get; }=new();
}

internal sealed class OutputWorkspaceViewModel<TRow,TSummary> : ObservableWorkspaceModel
{
    public ObservableCollection<TRow> Rows { get; }=new();
    public ObservableCollection<TSummary> Summary { get; }=new();
    public ScreenSelectionState Selection { get; }=new();
    private bool _refreshing;
    public bool IsRefreshing {get=>_refreshing;set=>Set(ref _refreshing,value);}
    private ProgressPaymentHistoryData? _homePayment;
    public ProgressPaymentHistoryData? HomePayment {get=>_homePayment;set=>Set(ref _homePayment,value);}
}

internal sealed record PaymentEditorPresentation(bool Editing,bool Archived,bool HasCalculatedPayment)
{
    public string SubmitLabel=>Editing?"DÜZENLE":"HAKEDİŞ HESAPLA/KAYDET";
    public string Title=>Editing?(Archived?"ARŞİV HAKEDİŞ DÜZENLE":"HAKEDİŞ DÜZENLE"):"HAT BAZINDA HAKEDİŞ GİRDİLERİ";
    public bool CanChooseSource=>!(Editing&&Archived);
    public bool ShowSavedActions=>!Editing&&HasCalculatedPayment;
}
