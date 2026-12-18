using OzelEgitimHakedis.Core.Models;
using OzelEgitimHakedis.Core.Services;
using Xunit;

namespace OzelEgitimHakedis.Tests;

public sealed class WorkIncreasePeriodTests
{
    private static RouteData Route => new("1", "Hat", 1000m, TenderNumber: "T",
        ContractorTaxOrIdentityNumber: "1234567890", ContractNumber: "C");

    private static WorkIncreaseRecord Increase(int day, decimal price) => new(Guid.NewGuid(),
        TransportationProgramType.SpecialEducation, "T", "C", "1234567890", "1", "Hat",
        new DateOnly(2026, 1, 1), "A", price, 0m, new DateOnly(2026, 1, day));

    [Fact]
    public void MonthSplitsAtChangesAndUsesPriorPrice()
    {
        var prior = Increase(2, 1100m) with { EffectiveDate = new DateOnly(2025, 12, 2) };
        var plan = WorkIncreasePeriodService.Build(Route, new[] { prior, Increase(10, 1200m), Increase(20, 1300m) },
            new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31), 20m, 42m)!;
        Assert.Equal(new[] { 1100m, 1200m, 1300m }, plan.Periods.Select(p => p.DailyPrice));
        Assert.Equal(new[] { 20m, 0m, 0m }, plan.Periods.Select(p => p.WorkDays));
        Assert.Equal(42m, plan.Periods.Sum(p => p.PriceDifference));
    }

    [Fact]
    public void OtherRoutesAndOtherMonthsDoNotTrigger()
    {
        var other = Increase(10, 1200m) with { RouteNumber = "2" };
        Assert.Null(WorkIncreasePeriodService.Build(Route, new[] { other },
            new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31), 0m, 0m));
    }

    [Fact]
    public void BatchAdjustmentChangesNetOnce()
    {
        var input = new ProgressPaymentInput(10m, 1000m, 0m, 0m, 100000m, true, 0m, 0m, 0m);
        var baseline = ProgressPaymentCalculator.Calculate(input);
        var adjusted = ProgressPaymentCalculator.Calculate(input with
        { ManualDeductions = new DeductionOverrides(BatchAdjustment: -0.05m) });
        Assert.Equal(baseline.NetPayable + 0.05m, adjusted.NetPayable);
    }
}
