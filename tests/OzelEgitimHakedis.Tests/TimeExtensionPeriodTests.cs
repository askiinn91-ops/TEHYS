using OzelEgitimHakedis.Core.Models;
using OzelEgitimHakedis.Core.Services;
using Xunit;

namespace OzelEgitimHakedis.Tests;

public sealed class TimeExtensionPeriodTests
{
    private static ContractDraftData Contract(DateOnly? extendedEnd = null) => new(
        "2026/1", "S1", "Taşıma", "Firma", 10000m,
        new DateOnly(2026, 9, 1), new DateOnly(2027, 6, 30), false,
        TimeExtension: extendedEnd.HasValue
            ? new ContractTimeExtension(new DateOnly(2027, 6, 20), "42", 3, extendedEnd)
            : null);

    [Fact]
    public void JulyExtension_IsSelectableAndClippedToJulyThird()
    {
        var options = ProgressPaymentMonthService.BuildContractPeriodOptions(Contract(new DateOnly(2027, 7, 3)));
        var july = Assert.Single(options.Where(x => x.StartDate.Month == 7 && x.StartDate.Year == 2027));
        Assert.Equal(new DateOnly(2027, 7, 1), july.StartDate);
        Assert.Equal(new DateOnly(2027, 7, 3), july.EndDate);
        Assert.Contains("Temmuz 2027", july.DisplayText);
        Assert.Null(ProgressPaymentMonthService.GetCalendarCapacityError(july, 3, 0));
        Assert.NotNull(ProgressPaymentMonthService.GetCalendarCapacityError(july, 4, 0));
        Assert.DoesNotContain(options, x => x.StartDate == new DateOnly(2027, 8, 1));
    }

    [Fact]
    public void ExtensionAcrossMonthsAndYears_ListsEachActualMonth()
    {
        var options = ProgressPaymentMonthService.BuildContractPeriodOptions(Contract(new DateOnly(2028, 1, 3)));
        Assert.Equal(new DateOnly(2028, 1, 3), options[^1].EndDate);
        Assert.NotNull(ProgressPaymentMonthService.FindForPeriod(options, new DateOnly(2027, 12, 31)));
        Assert.NotNull(ProgressPaymentMonthService.FindForPeriod(options, new DateOnly(2028, 1, 3)));
        Assert.Null(ProgressPaymentMonthService.FindForPeriod(options, new DateOnly(2028, 2, 1)));
    }

    [Fact]
    public void WithoutExtension_EndsAtOriginalContractEnd()
    {
        var options = ProgressPaymentMonthService.BuildContractPeriodOptions(Contract());
        Assert.Equal(new DateOnly(2027, 6, 30), options[^1].EndDate);
        Assert.Null(ProgressPaymentMonthService.FindForPeriod(options, new DateOnly(2027, 7, 3)));
    }
}
