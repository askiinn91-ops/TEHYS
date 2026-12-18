using OzelEgitimHakedis.Core.Models;

namespace OzelEgitimHakedis.Core.Services;

public sealed record WorkIncreasePeriodPlan(string Key, IReadOnlyList<PaymentRatePeriod> Periods);

public static class WorkIncreasePeriodService
{
    public static WorkIncreasePeriodPlan? Build(RouteData route, IEnumerable<WorkIncreaseRecord> increases,
        DateOnly monthStart, DateOnly monthEnd, decimal workDays, decimal priceDifference)
    {
        var relevant = increases.Where(x => x.ProgramType == route.ProgramType &&
            string.Equals(x.TenderNumber, route.TenderNumber, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(x.ContractNumber, route.ContractNumber, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(x.RouteNumber, route.RouteNumber, StringComparison.OrdinalIgnoreCase) &&
            OehsIdentityService.NormalizeIdentity(x.ContractorTaxOrIdentityNumber) ==
            OehsIdentityService.NormalizeIdentity(route.ContractorTaxOrIdentityNumber) &&
            x.EffectiveDate <= monthEnd)
            .OrderBy(x => x.EffectiveDate).ThenBy(x => x.CreatedAt)
            .GroupBy(x => x.EffectiveDate).Select(g => g.Last()).ToArray();
        var inMonth = relevant.Where(x => x.EffectiveDate >= monthStart).ToArray();
        if (inMonth.Length == 0) return null;
        var price = relevant.LastOrDefault(x => x.EffectiveDate < monthStart)?.NewDailyPrice ?? route.DailyPrice;
        var parts = new List<PaymentRatePeriod>();
        if (inMonth[0].EffectiveDate > monthStart)
            parts.Add(new(workDays, price, 0m, "İlk bedel"));
        foreach (var change in inMonth)
            parts.Add(new(0m, change.NewDailyPrice, 0m, $"Artış {change.EffectiveDate:dd.MM.yyyy}"));
        if (parts.Count == 1) parts[0] = parts[0] with { WorkDays = workDays };
        parts[^1] = parts[^1] with { PriceDifference = priceDifference };
        return new(string.Join("+", inMonth.Select(x => x.Id.ToString("N"))), parts);
    }
}
