using OzelEgitimHakedis.Core.Models;

namespace OzelEgitimHakedis.Core.Services;

public sealed record WorkIncreasePeriodPlan(string Key, IReadOnlyList<PaymentRatePeriod> Periods,
    Guid FirstIncreaseId = default, bool RequiresPreviousPrice = false);

public static class WorkIncreasePeriodService
{
    public static bool Matches(RouteData route, WorkIncreaseRecord change) =>
        change.ProgramType == route.ProgramType &&
        string.Equals(change.TenderNumber?.Trim(), route.TenderNumber?.Trim(), StringComparison.OrdinalIgnoreCase) &&
        (string.IsNullOrWhiteSpace(route.ContractNumber) ||
         string.Equals(change.ContractNumber?.Trim(), route.ContractNumber.Trim(), StringComparison.OrdinalIgnoreCase)) &&
        string.Equals(change.RouteNumber?.Trim(), route.RouteNumber?.Trim(), StringComparison.OrdinalIgnoreCase) &&
        OehsIdentityService.NormalizeIdentity(change.ContractorTaxOrIdentityNumber) ==
        OehsIdentityService.NormalizeIdentity(route.ContractorTaxOrIdentityNumber);

    public static decimal? PreviousPrice(RouteData route, WorkIncreaseRecord change,
        IEnumerable<WorkIncreaseRecord> increases, IEnumerable<ProgressPaymentHistoryData>? payments = null,
        IEnumerable<HybridPaymentDraftData>? drafts = null)
    {
        if (change.PreviousDailyPrice is decimal saved) return saved;
        var earlier = increases.Where(x => Matches(route, x) && x.Id != change.Id && x.EffectiveDate < change.EffectiveDate)
            .OrderByDescending(x => x.EffectiveDate).ThenByDescending(x => x.CreatedAt).FirstOrDefault();
        if (earlier is not null) return earlier.NewDailyPrice;

        var key = PaymentOperationsService.RouteKey(route);
        var month = new DateOnly(change.EffectiveDate.Year, change.EffectiveDate.Month, 1);
        var prior = (payments ?? Array.Empty<ProgressPaymentHistoryData>())
            .Where(p => p.PeriodDate.HasValue && p.PeriodDate.Value < month && PaymentOperationsService.RouteKey(p) == key)
            .Select(p => (Date: p.PeriodDate!.Value, At: p.CreatedAt, Price: p.Input.DailyPrice))
            .Concat((drafts ?? Array.Empty<HybridPaymentDraftData>())
                .Where(d => d.PeriodMonth < month && d.RouteKey == key)
                .Select(d => (Date: d.PeriodMonth, At: d.SavedAt, Price: d.Input.DailyPrice)))
            .OrderByDescending(p => p.Date).ThenByDescending(p => p.At).ToArray();
        if (prior.Length > 0 && prior[0].Price != change.NewDailyPrice) return prior[0].Price;
        return route.DailyPrice != change.NewDailyPrice ? route.DailyPrice : null;
    }

    public static WorkIncreasePeriodPlan? Build(RouteData route, IEnumerable<WorkIncreaseRecord> increases,
        DateOnly monthStart, DateOnly monthEnd, decimal workDays, decimal priceDifference,
        IEnumerable<ProgressPaymentHistoryData>? payments = null, IEnumerable<HybridPaymentDraftData>? drafts = null)
    {
        var all = increases.ToArray();
        var relevant = all.Where(x => Matches(route, x) && x.EffectiveDate <= monthEnd)
            .OrderBy(x => x.EffectiveDate).ThenBy(x => x.CreatedAt)
            .GroupBy(x => x.EffectiveDate).Select(g => g.Last()).ToArray();
        var inMonth = relevant.Where(x => x.EffectiveDate >= monthStart).ToArray();
        if (inMonth.Length == 0) return null;

        var previous = PreviousPrice(route, inMonth[0], all, payments, drafts);
        var parts = new List<PaymentRatePeriod> { new(workDays, previous ?? 0m, 0m, "Önceki bedel") };
        foreach (var change in inMonth)
            parts.Add(new(0m, change.NewDailyPrice, 0m, $"Artış {change.EffectiveDate:dd.MM.yyyy}"));
        parts[^1] = parts[^1] with { PriceDifference = priceDifference };
        return new(string.Join("+", inMonth.Select(x => x.Id.ToString("N"))), parts, inMonth[0].Id, previous is null);
    }
}
