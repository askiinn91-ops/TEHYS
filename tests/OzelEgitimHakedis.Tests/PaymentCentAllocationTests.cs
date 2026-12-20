using OzelEgitimHakedis.Core.Models;
using OzelEgitimHakedis.Core.Services;
using Xunit;

namespace OzelEgitimHakedis.Tests;

public sealed class PaymentCentAllocationTests
{
    private static ProgressPaymentInput Input(decimal price) => new(10, price, 0, 0, 100000, false, 0, 0, 0);

    [Fact]
    public void Totals_AreAllocatedAcrossRoutesAndNetReconciles()
    {
        var inputs = new[] { Input(1000), Input(1200) };
        var constants = ProgressPaymentCalculationConstants.Defaults;
        var before = PaymentCentAllocationService.Totals(inputs, constants);
        var target = before with { Gross = before.Gross + 0.03m, StampTax = before.StampTax + 0.02m,
            Net = before.Net + 0.01m };
        var adjustments = PaymentCentAllocationService.Allocate(inputs, target, constants);
        var updated = inputs.Select((input,i) => input with { CentAdjustments = adjustments[i] }).ToArray();
        Assert.Equal(target, PaymentCentAllocationService.Totals(updated, constants));
        Assert.All(adjustments, a => Assert.InRange(Math.Abs(a!.Gross), 0m, 0.99m));
        Assert.All(adjustments, a => Assert.InRange(Math.Abs(a!.StampTax), 0m, 0.99m));
    }

    [Fact]
    public void Allocation_RejectsExcessiveOrNegativeAmounts()
    {
        var inputs = new[] { Input(1000) };
        var constants = ProgressPaymentCalculationConstants.Defaults;
        var before = PaymentCentAllocationService.Totals(inputs, constants);
        Assert.Throws<ArgumentException>(() => PaymentCentAllocationService.Allocate(inputs,
            before with { Gross = before.Gross + 1 }, constants));
        Assert.Throws<ArgumentException>(() => PaymentCentAllocationService.Allocate(inputs,
            before with { TaxDebt = -0.01m }, constants));
    }
}
