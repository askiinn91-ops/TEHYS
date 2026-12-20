using OzelEgitimHakedis.Core.Models;
using OzelEgitimHakedis.Core.Services;
using Xunit;

namespace OzelEgitimHakedis.Tests;

public sealed class RouteServiceChangeTests
{
    private static ProgressPaymentInput Input() => new(0, 1000, 0, 0, 100000, false, 0, 0, 0,
        GuideDailyPrice: 200);

    [Fact]
    public void Increase_SplitsOldAndNewPricesAndPreservesApprovedDifference()
    {
        var change = new RouteServiceChange(RouteServiceChangeKind.WorkIncrease, new(2027, 7, 15), null,
            1200, 250, 30, 5, new(2027, 7, 10), "123", 5000);
        var result = RouteServiceChangeService.Suggest(Input(), new(2027, 7, 31),
            new(2026, 9, 1), new(2027, 8, 31), new[] { change });
        Assert.Equal(2, result.TransportPeriods!.Count);
        Assert.Equal(1000, result.TransportPeriods[0].DailyPrice);
        Assert.Equal(1200, result.TransportPeriods[1].DailyPrice);
        Assert.Equal(30, result.PriceDifference);
        Assert.Equal(5, result.GuidePriceDifference);
        Assert.Equal(result.WorkDays, result.TransportPeriods.Sum(p => p.WorkDays));
    }

    [Fact]
    public void Extension_OffersApprovedDaysEvenWhenTheyIncludeWeekend()
    {
        var change = new RouteServiceChange(RouteServiceChangeKind.TimeExtension, new(2027, 7, 1), new(2027, 7, 3),
            1000, 200, 0, 0, null, "", 0, 3);
        Assert.Equal(new DateOnly(2027, 7, 3), RouteServiceChangeService.EffectiveEnd(new(2027, 6, 30), new[] { change }));
        var result = RouteServiceChangeService.Suggest(Input(), new(2027, 7, 3),
            new(2026, 9, 1), new(2027, 6, 30), new[] { change });
        Assert.Equal(3, result.WorkDays);
        Assert.Equal(3, result.GuideWorkDays);
    }

    [Fact]
    public void SeparateIncreases_ApplyOnlyToTheirOwnPrice()
    {
        var transport = new RouteServiceChange(RouteServiceChangeKind.WorkIncrease, new(2027, 7, 10), null,
            1200, 200, 30, 0, new(2027, 7, 1), "T", 5000, SeparatePriceType: true);
        var guide = new RouteServiceChange(RouteServiceChangeKind.GuideWorkIncrease, new(2027, 7, 20), null,
            1200, 250, 0, 5, new(2027, 7, 2), "R", 1000, SeparatePriceType: true);
        var result = RouteServiceChangeService.Suggest(Input(), new(2027, 7, 1),
            new(2027, 1, 1), new(2027, 12, 31), new[] { transport, guide });
        Assert.Equal(new decimal[] { 1000, 1200 }, result.TransportPeriods!.Select(p => p.DailyPrice));
        Assert.Equal(new decimal[] { 200, 250 }, result.GuidePeriods!.Select(p => p.DailyPrice));
        Assert.Equal(30, result.PriceDifference);
        Assert.Equal(5, result.GuidePriceDifference);
    }

    [Fact]
    public void GuideIncrease_DoesNotChangeTransportPrice()
    {
        var guide = new RouteServiceChange(RouteServiceChangeKind.GuideWorkIncrease, new(2027, 7, 15), null,
            9999, 250, 90, 5, null, "R", 1000, SeparatePriceType: true);
        var result = RouteServiceChangeService.Suggest(Input(), new(2027, 7, 1),
            new(2027, 1, 1), new(2027, 12, 31), new[] { guide });
        Assert.Equal(1000, result.DailyPrice);
        Assert.Equal(0, result.PriceDifference);
        Assert.Equal(250, result.GuideDailyPrice);
        Assert.True(RouteServiceChangeService.HasIncreaseStartingInMonth(new[] { guide }, new(2027, 7, 1)));
        Assert.False(RouteServiceChangeService.HasIncreaseStartingInMonth(new[] { guide }, new(2027, 8, 1)));
    }

    [Fact]
    public void OpeningIncreaseEditor_RefreshesStaleGuideDraftWithoutChangingTransport()
    {
        var guide = new RouteServiceChange(RouteServiceChangeKind.GuideWorkIncrease, new(2027, 7, 15), null,
            1000, 250, 0, 5, new(2027, 7, 1), "R", 1000, SeparatePriceType: true);
        var saved = Input() with { WorkDays = 12, GuideWorkDays = 16 };
        var result = RouteServiceChangeService.PrepareIncreaseEditor(saved, new(2027, 7, 1),
            new(2027, 1, 1), new(2027, 12, 31), new[] { guide }, 1000, 200);
        Assert.Equal(12, result.WorkDays);
        Assert.Equal(1000, result.DailyPrice);
        Assert.Equal(16, result.GuideWorkDays);
        Assert.Equal(new decimal[] { 200, 250 }, result.GuidePeriods!.Select(p => p.DailyPrice));
        Assert.Equal(5, result.GuidePriceDifference);
    }

    [Fact]
    public void CentAdjustments_AffectGrossDeductionsAndNetConsistently()
    {
        var input = Input() with { WorkDays = 10, CentAdjustments = new(Gross: 0.01m, StampTax: 0.02m, NetRounding: 0.01m) };
        var baseline = ProgressPaymentCalculator.Calculate(input with { CentAdjustments = new() });
        var adjusted = ProgressPaymentCalculator.Calculate(input);
        Assert.Equal(baseline.GrossAmount + 0.01m, adjusted.GrossAmount);
        Assert.Equal(baseline.StampTax + 0.02m, adjusted.StampTax);
        Assert.Equal(adjusted.Deductions.Total, adjusted.TotalDeductions);
        Assert.Equal(adjusted.GrossAmount - adjusted.TotalDeductions, adjusted.NetPayable);
        Assert.Throws<ArgumentException>(() => ProgressPaymentCalculator.Calculate(input with { CentAdjustments = new(Gross: 1m) }));
    }
}
