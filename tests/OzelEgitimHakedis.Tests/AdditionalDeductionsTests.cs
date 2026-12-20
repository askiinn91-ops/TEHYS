using OzelEgitimHakedis.Core.Models;
using OzelEgitimHakedis.Core.Services;
using Xunit;

namespace OzelEgitimHakedis.Tests;

public sealed class AdditionalDeductionsTests
{
    [Fact]
    public void AddedDeductions_UseEnteredRatesAndAdvanceStampBase()
    {
        var input = new ProgressPaymentInput(10, 1000, 0, 0, 100000, false, 20, 30, 40,
            GuideWorkDays: 5, GuideDailyPrice: 200,
            AdditionalDeductions: new(0.02m, 11, 12, 100, 13, 14, 0.5m));
        var result = ProgressPaymentCalculator.Calculate(input);
        Assert.Equal(220m, result.Deductions.IncomeTax);
        Assert.Equal(10900m * 0.00948m, result.StampTax);
        Assert.Equal(result.Vat * 0.5m, result.Withholding);
        Assert.Equal(11, result.Deductions.AdministrationRent);
        Assert.Equal(12, result.Deductions.DelayPenalty);
        Assert.Equal(100, result.Deductions.AdvanceRecovery);
        Assert.Equal(13, result.Deductions.EnforcementDebt);
        Assert.Equal(14, result.Deductions.OtherDeductions);
        Assert.Equal(result.GrossAmount - result.TotalDeductions, result.NetPayable);
    }

    [Fact]
    public void CentAllocation_IncludesNewDeductions()
    {
        var input = new ProgressPaymentInput(10, 1000, 0, 0, 100000, false, 0, 0, 0,
            AdditionalDeductions: new(0.02m, 10, 20, 30, 40, 50, 0.5m));
        var constants = ProgressPaymentCalculationConstants.Defaults;
        var initial = PaymentCentAllocationService.Totals(new[] { input }, constants);
        var target = initial with { IncomeTax = initial.IncomeTax + 0.01m, Net = initial.Net - 0.01m };
        var adjustments = PaymentCentAllocationService.Allocate(new[] { input }, target, constants);
        var actual = PaymentCentAllocationService.Totals(new[] { input with { CentAdjustments = adjustments[0] } }, constants);
        Assert.Equal(target, actual);
    }
}
