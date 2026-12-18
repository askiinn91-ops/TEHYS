using OzelEgitimHakedis.Core.Models;
using OzelEgitimHakedis.Wpf;
using Xunit;
using static OzelEgitimHakedis.Wpf.WorkspaceModels;

namespace OzelEgitimHakedis.Wpf.Tests;

public sealed class PaymentAdjustmentItemTests
{
    private static MultiRoutePaymentDraftRow Row(decimal debt)
    {
        var row = new MultiRoutePaymentDraftRow { WorkDays = 10, DailyPrice = 1000, TaxDebt = debt };
        row.Configure(TransportationProgramType.BasicOrSecondary, 100000, true, ProgressPaymentCalculationConstants.Defaults);
        return row;
    }

    [Fact]
    public void SelectedDeduction_ChangesOnlyThatItemAndNet()
    {
        var first = Row(10); var second = Row(20);
        var originalNet = first.Preview!.NetPayable + second.Preview!.NetPayable;
        PaymentAdjustmentItems.Apply(new("Firma", new[] { first, second }), PaymentAdjustmentItem.TaxDebt, -15);
        Assert.Equal(0m, first.Preview!.Deductions.TaxDebt);
        Assert.Equal(15m, second.Preview!.Deductions.TaxDebt);
        Assert.Equal(originalNet + 15, first.Preview.NetPayable + second.Preview.NetPayable);
    }

    [Fact]
    public void ExcessReduction_DoesNotPartiallyApply()
    {
        var first = Row(10); var second = Row(20);
        Assert.Throws<ArgumentException>(() => PaymentAdjustmentItems.Apply(
            new("Firma", new[] { first, second }), PaymentAdjustmentItem.TaxDebt, -31));
        Assert.Equal(10m, first.Preview!.Deductions.TaxDebt);
        Assert.Equal(20m, second.Preview!.Deductions.TaxDebt);
    }

    [Fact]
    public void NetAdjustment_AppliedOnceToGroup()
    {
        var first = Row(10); var second = Row(20);
        var originalNet = first.Preview!.NetPayable + second.Preview!.NetPayable;
        PaymentAdjustmentItems.Apply(new("Firma", new[] { first, second }), PaymentAdjustmentItem.NetAdjustment, 0.05m);
        Assert.Equal(originalNet + 0.05m, first.Preview!.NetPayable + second.Preview!.NetPayable);
    }
}
