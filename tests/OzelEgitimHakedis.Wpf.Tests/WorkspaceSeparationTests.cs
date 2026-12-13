using System.IO;
using OzelEgitimHakedis.Core.Models;
using Xunit;
namespace OzelEgitimHakedis.Wpf.Tests;

public sealed class WorkspaceSeparationTests
{
    private enum Section { None, Payment }

    [Fact]
    public void ArchiveSourceStaysLockedEvenWhenSectionIsReset()
    {
        var edit=new CorrectionSession<Section,Section>();
        edit.ArchivePath="snapshot.json";
        edit.ArchiveSnapshot=ArchiveProgressEditorContextTests.CreateArchive();
        edit.ArchiveSection=Section.Payment;
        edit.ArchiveSection=Section.None;
        Assert.True(edit.IsArchiveLocked);
        Assert.False(edit.CanWriteLive);
        edit.ClearArchive();
        Assert.True(edit.CanWriteLive);
    }

    [Fact]
    public void SelectionPolicyDoesNotCrossProgramsOrAmbiguousContracts()
    {
        var a=ArchiveProgressEditorContextTests.CreateArchive().Contract;
        var basic=a with { ProgramType=TransportationProgramType.BasicOrSecondary };
        var other=a with { ContractNumber="OTHER" };
        Assert.Equal(basic,ContractSelectionPolicy.FindContract(new[]{a,basic},a.TenderNumber,a.ContractNumber,basic.ProgramType));
        Assert.Null(ContractSelectionPolicy.FindContract(new[]{a,other},a.TenderNumber,null,a.ProgramType));
        Assert.False(ContractSelectionPolicy.IsRouteForContract(new[]{a,basic},
            new RouteData("1","Hat",100,TenderNumber:a.TenderNumber,ContractNumber:a.ContractNumber,ProgramType:basic.ProgramType),a));
    }

    [Fact]
    public void RefreshNotificationsAreOrderedCoalescedAndCanBeReused()
    {
        var order=new List<string>();
        var refresh=new ScreenRefreshCoordinator();
        refresh.Register("history",()=>order.Add("history"));
        refresh.Register("home",()=>order.Add("home"));
        refresh.Notify("history","history","home");
        Assert.Equal(new[]{"history","home"},order);
        refresh.Notify("history");
        Assert.Equal(3,order.Count);
    }

    [Fact]
    public async Task MaintenanceLockRejectsOverlapAndReleasesAfterFailure()
    {
        var maintenance=new MaintenanceCoordinator();
        var entered=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var release=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var first=maintenance.RunAsync(async()=> {entered.SetResult();await release.Task;});
        await entered.Task;
        await Assert.ThrowsAsync<InvalidOperationException>(()=>maintenance.RunAsync(()=>Task.CompletedTask));
        release.SetResult();await first;
        await Assert.ThrowsAsync<IOException>(()=>maintenance.RunAsync(()=>Task.FromException(new IOException("disk"))));
        Assert.False(maintenance.IsBusy);
        await maintenance.RunAsync(()=>Task.CompletedTask);
    }

    [Fact]
    public void ScreenViewModelsKeepSelectionsAndCollectionsIndependent()
    {
        var payment=new PaymentWorkspaceViewModel<string>();
        var records=new RecordsWorkspaceViewModel<string,string,Section,Section>();
        var output=new OutputWorkspaceViewModel<string,string>();
        payment.Rows.Add("draft");
        payment.Selection.ContractKey="payment";
        output.Selection.ContractKey="output";
        Assert.Empty(records.History);
        Assert.Empty(output.Rows);
        Assert.Equal("payment",payment.Selection.ContractKey);
        Assert.Equal("output",output.Selection.ContractKey);
    }
    [Theory]
    [InlineData(false,false,true,"HAKEDİŞ HESAPLA/KAYDET",true,true)]
    [InlineData(true,false,true,"DÜZENLE",true,false)]
    [InlineData(true,true,true,"DÜZENLE",false,false)]
    public void PaymentEditorStatePreservesExistingButtons(bool editing,bool archived,bool calculated,string label,bool sourceEnabled,bool actionsVisible)
    {
        var model=new PaymentWorkspaceViewModel<string>();
        model.SetEditorMode(editing,archived,calculated);
        Assert.Equal(label,model.Editor.SubmitLabel);
        Assert.Equal(sourceEnabled,model.Editor.CanChooseSource);
        Assert.Equal(actionsVisible,model.Editor.ShowSavedActions);
    }

    [Theory]
    [InlineData("0",false)]
    [InlineData("0,0000",false)]
    [InlineData("12,5364",true)]
    [InlineData("bozuk",true)]
    public void MaintenanceGuardKeepsZeroInputsCleanAndInvalidInputsOpen(string amount,bool expected)
    {
        Assert.Equal(expected,MaintenanceCoordinator.HasOpenWork(false,Array.Empty<string>(),false,new[]{amount}));
        Assert.True(MaintenanceCoordinator.HasOpenWork(true,Array.Empty<string>(),false,new[]{"0"}));
        Assert.True(MaintenanceCoordinator.HasOpenWork(false,new[]{"İKN"},false,new[]{"0"}));
    }

    [Fact]
    public void RecordProjectionGroupsPaymentsWithoutMutatingCorrectionSource()
    {
        var a=ArchiveProgressEditorContextTests.CreateArchive();
        var id=Guid.NewGuid();
        var first=a.ProgressPayment with { BatchId=id,RouteNumber="01",BatchDisplayName="Firma",TenderNumber=a.Contract.TenderNumber,ContractNumber=a.Contract.ContractNumber,ContractorTaxOrIdentityNumber=a.Contractor.TaxOrIdentityNumber };
        var second=first with { Id=Guid.NewGuid(),RouteNumber="02" };
        var correction=new CorrectionSession<Section,Section>{ArchivePath="old.json",ArchiveSnapshot=a};
        var rows=RecordListProjection.BuildHistory(new[]{first,second},
            (Guid key,string title,string period,string total,string net,TransportationProgramType program)=>(key,title,total,net));
        Assert.Single(rows);
        Assert.Contains("2 hat",rows[0].title,StringComparison.Ordinal);
        Assert.Same(a,correction.ArchiveSnapshot);
        Assert.True(correction.IsArchiveLocked);
    }

    [Fact]
    public void RefreshQueueRecoversAfterSubscriberFailureAndDoesNotReenterItself()
    {
        var refresh=new ScreenRefreshCoordinator();
        var calls=0;
        refresh.Register("view",()=> {calls++;refresh.Notify("view");});
        refresh.Notify("view");
        Assert.Equal(1,calls);
        refresh.Register("bad",()=>throw new IOException("view failed"));
        Assert.Throws<IOException>(()=>refresh.Notify("bad","view"));
        refresh.Notify("view");
        Assert.Equal(2,calls);
    }

    [Fact]
    public void MainWindowOwnsOnlyViewShellState()
    {
        var fields=typeof(MainWindow).GetFields(System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance);
        Assert.DoesNotContain(fields,field=>field.Name is "_contracts" or "_progressHistory" or "_editingArchiveSnapshot");
        Assert.Contains(fields,field=>field.Name=="_workspace");
        Assert.False(typeof(System.Windows.Window).IsAssignableFrom(typeof(WorkspacePresenter)));
    }

}
