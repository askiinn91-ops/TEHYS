using System.Windows.Controls;
using OzelEgitimHakedis.Wpf.Modules;
using Xunit;
namespace OzelEgitimHakedis.Wpf.Tests;

public sealed class ModuleBehaviorTests
{
    [Fact]
    public void BatchCommitRetainsRefreshOrderAndAllowsAdditionalSubscriber()
    {
        var notifications=new WorkspaceNotifications();
        var actual=new List<ScreenRegion>();
        foreach(var region in Enum.GetValues<ScreenRegion>())
        {var captured=region;notifications.Subscribe(region,()=>actual.Add(captured));}
        notifications.Subscribe(WorkspaceChange.PaymentBatchCommitted,ScreenRegion.HomeOperations);
        notifications.Subscribe(WorkspaceChange.PaymentBatchCommitted,ScreenRegion.HomeOperations);
        notifications.Publish(WorkspaceChange.PaymentBatchCommitted);
        Assert.Equal(new[]{ScreenRegion.History,ScreenRegion.Summary,ScreenRegion.Reports,ScreenRegion.HomeSummary,ScreenRegion.Acceptance,ScreenRegion.Archives,ScreenRegion.HomeOperations},actual);
        actual.Clear();
        notifications.Publish(WorkspaceChange.PaymentRolledBack);
        Assert.DoesNotContain(ScreenRegion.Archives,actual);
        Assert.DoesNotContain(ScreenRegion.HomeOperations,actual);
    }
    [Fact]
    public void TypedFormPreservesRawPrecisionAndNotifiesOnlyOnChange()
    {
        var model=new PaymentWorkspaceViewModel<object>();
        var changes=new List<string?>();
        model.PropertyChanged+=(_,e)=>changes.Add(e.PropertyName);
        var form=new PaymentFormData{DailyPriceText="1.234,5678",WorkDaysText="20"};
        model.Form=form;model.Form=form;
        model.EditingId=Guid.NewGuid();
        Assert.Equal("1.234,5678",model.Form.DailyPriceText);
        Assert.Equal(new[]{"Form","EditingId","IsEditing"},changes);
        Assert.True(model.IsEditing);
    }
    [Theory]
    [InlineData("1.234,5678",1234.5678,false)]
    [InlineData("1.234,5679",1234.5678,true)]
    [InlineData("geçersiz",0,true)]
    public void PureCorrectionComparisonRetainsPrecision(string text,double expected,bool differs)
    {
        Assert.Equal(differs,CorrectionPreviewWorkflow.DecimalDiffers(new EditorFieldValue(text),(decimal)expected));
    }
    [Fact]
    public void CorrectionAndPaymentPortsDoNotExposeForeignEditorOrNavigationControls()
    {
        Assert.DoesNotContain(typeof(ICorrectionsView).GetProperties(),p=>typeof(TextBox).IsAssignableFrom(p.PropertyType)||typeof(DatePicker).IsAssignableFrom(p.PropertyType)||typeof(ComboBox).IsAssignableFrom(p.PropertyType));
        Assert.DoesNotContain(typeof(IPaymentView).GetProperties(),p=>p.Name is "ContractAmountTextBox" or "ContractorVatExemptCheckBox" || p.Name.StartsWith("Nav"));
        Assert.DoesNotContain(typeof(IMaintenanceView).GetProperties(),p=>p.Name is "DailyPriceTextBox" or "TenderNumberTextBox" or "ContractorNameTextBox");
        Assert.DoesNotContain(typeof(IArchiveActionsView).GetProperties(),p=>p.Name.Contains("ListBox"));
    }
}
