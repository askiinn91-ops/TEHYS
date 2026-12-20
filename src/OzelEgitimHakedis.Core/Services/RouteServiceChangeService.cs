using OzelEgitimHakedis.Core.Models;

namespace OzelEgitimHakedis.Core.Services;

public static class RouteServiceChangeService
{
    public static bool HasIncreaseStartingInMonth(IReadOnlyList<RouteServiceChange>? changes, DateOnly month) =>
        (changes ?? Array.Empty<RouteServiceChange>()).Any(c =>
            c.Kind is RouteServiceChangeKind.WorkIncrease or RouteServiceChangeKind.GuideWorkIncrease &&
            c.StartDate.Year == month.Year && c.StartDate.Month == month.Month);

    // Saved payment drafts can predate a route increase. Refresh the affected
    // price sections when opening the increase editor, retaining entered totals.
    public static ProgressPaymentInput PrepareIncreaseEditor(ProgressPaymentInput input, DateOnly month,
        DateOnly contractStart, DateOnly contractEnd, IReadOnlyList<RouteServiceChange>? changes,
        decimal baseTransportPrice, decimal baseGuidePrice)
    {
        if (!HasIncreaseStartingInMonth(changes, month)) return input;
        var inMonth = (changes ?? Array.Empty<RouteServiceChange>()).Where(c =>
            c.StartDate.Year == month.Year && c.StartDate.Month == month.Month).ToArray();
        var suggested = Suggest(input with { DailyPrice = baseTransportPrice, GuideDailyPrice = baseGuidePrice,
            TransportPeriods = null, GuidePeriods = null, PriceDifference = 0, GuidePriceDifference = 0 },
            month, contractStart, contractEnd, changes);
        IReadOnlyList<PaymentRatePeriod>? Adjust(IReadOnlyList<PaymentRatePeriod>? current,
            IReadOnlyList<PaymentRatePeriod>? proposed, decimal days, decimal difference)
        {
            if (proposed is null || proposed.Count == 0) return current;
            // Keep an already edited split. Its values remain under user control.
            if (current is { Count: > 1 } && current[^1].DailyPrice == proposed[^1].DailyPrice) return current;
            var result = proposed.ToArray();
            if (days > 0 && result.Sum(p => p.WorkDays) > 0)
            {
                var total = result.Sum(p => p.WorkDays);
                decimal allocated = 0;
                for (var i = 0; i < result.Length; i++)
                {
                    var part = i == result.Length - 1 ? days - allocated : Math.Min(days - allocated,
                        decimal.Round(days * result[i].WorkDays / total, 2, MidpointRounding.AwayFromZero));
                    result[i] = result[i] with { WorkDays = part };
                    allocated += part;
                }
            }
            if (difference != 0)
            {
                for (var i = 0; i < result.Length; i++) result[i] = result[i] with { PriceDifference = 0 };
                result[^1] = result[^1] with { PriceDifference = difference };
            }
            return result;
        }
        var transportChanged = inMonth.Any(c => c.Kind == RouteServiceChangeKind.WorkIncrease);
        var guideChanged = input.ProgramType == TransportationProgramType.SpecialEducation && inMonth.Any(c =>
            c.Kind == RouteServiceChangeKind.GuideWorkIncrease ||
            (c.Kind == RouteServiceChangeKind.WorkIncrease && !c.SeparatePriceType));
        var proposedTransport = suggested.TransportPeriods ?? new[] { new PaymentRatePeriod(suggested.WorkDays, suggested.DailyPrice, suggested.PriceDifference) };
        var proposedGuide = suggested.GuidePeriods ?? new[] { new PaymentRatePeriod(suggested.GuideWorkDays, suggested.GuideDailyPrice, suggested.GuidePriceDifference) };
        var transport = transportChanged ? Adjust(input.TransportPeriods, proposedTransport,
            input.WorkDays, input.PriceDifference) : input.TransportPeriods;
        var guide = guideChanged ? Adjust(input.GuidePeriods, proposedGuide,
            input.GuideWorkDays, input.GuidePriceDifference) : input.GuidePeriods;
        return PaymentRatePeriodService.Apply(input, transport ?? new[] { new PaymentRatePeriod(input.WorkDays, input.DailyPrice, input.PriceDifference) },
            input.ProgramType == TransportationProgramType.SpecialEducation
                ? guide ?? new[] { new PaymentRatePeriod(input.GuideWorkDays, input.GuideDailyPrice, input.GuidePriceDifference) } : null);
    }

    public static DateOnly EffectiveEnd(DateOnly contractEnd, IReadOnlyList<RouteServiceChange>? changes) =>
        (changes ?? Array.Empty<RouteServiceChange>())
            .Where(c => c.Kind == RouteServiceChangeKind.TimeExtension && c.EndDate.HasValue)
            .Select(c => c.EndDate!.Value).Append(contractEnd).Max();

    public static IReadOnlyList<RouteServiceChange> InMonth(IReadOnlyList<RouteServiceChange>? changes, DateOnly month)
    {
        var first = new DateOnly(month.Year, month.Month, 1);
        var last = first.AddMonths(1).AddDays(-1);
        return (changes ?? Array.Empty<RouteServiceChange>())
            .Where(c => c.StartDate <= last && (!c.EndDate.HasValue || c.EndDate.Value >= first))
            .OrderBy(c => c.StartDate).ToArray();
    }

    // Weekdays are suggestions. The operator must confirm actual service days.
    public static ProgressPaymentInput Suggest(ProgressPaymentInput input, DateOnly month,
        DateOnly contractStart, DateOnly contractEnd, IReadOnlyList<RouteServiceChange>? changes)
    {
        if (changes is null || changes.Count == 0) return input;
        var first = new DateOnly(month.Year, month.Month, 1);
        var last = first.AddMonths(1).AddDays(-1);
        if (first < contractStart) first = contractStart;
        var end = EffectiveEnd(contractEnd, changes);
        if (last > end) last = end;
        if (last < first || InMonth(changes, month).Count == 0) return input;
        var ordered = changes.OrderBy(c => c.StartDate).ToArray();
        bool Active(RouteServiceChange c, DateOnly day) =>
            c.StartDate <= day && (!c.EndDate.HasValue || c.EndDate >= day);
        RouteServiceChange? Extension(DateOnly day) => ordered.LastOrDefault(c =>
            c.Kind == RouteServiceChangeKind.TimeExtension && Active(c, day));
        decimal Days(DateOnly start, DateOnly finish)
        {
            var count = 0;
            for (var day = start; day <= finish; day = day.AddDays(1))
                if (day.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday)) count++;
            return count;
        }
        decimal SegmentDays(DateOnly start, DateOnly finish, RouteServiceChange? change)
        {
            if (change?.ApprovedWorkDays is not decimal approved || change.EndDate is not DateOnly end)
                return Days(start, finish);
            var length = end.DayNumber - change.StartDate.DayNumber + 1;
            if (length <= 0) return 0m;
            decimal Portion(int days) => decimal.Round(approved * days / length, 2, MidpointRounding.AwayFromZero);
            return Portion(finish.DayNumber - change.StartDate.DayNumber + 1)
                - Portion(start.DayNumber - change.StartDate.DayNumber);
        }
        PaymentRatePeriod[] BuildPeriods(bool guide)
        {
            var segments = new List<(DateOnly Start, DateOnly End, RouteServiceChange? Change, RouteServiceChange? Extension)>();
            for (var day = first; day <= last; day = day.AddDays(1))
            {
                var extension = Extension(day);
                if (day > contractEnd && extension is null) continue;
                var active = ordered.LastOrDefault(c => Active(c, day) && (guide
                    ? c.Kind == RouteServiceChangeKind.GuideWorkIncrease ||
                      (c.Kind == RouteServiceChangeKind.WorkIncrease && !c.SeparatePriceType)
                    : c.Kind == RouteServiceChangeKind.WorkIncrease));
                // An extension preserves the prices in force when it was approved.
                active ??= extension;
                if (segments.Count > 0 && ReferenceEquals(segments[^1].Change, active) &&
                    ReferenceEquals(segments[^1].Extension, extension))
                    segments[^1] = (segments[^1].Start, day, active, extension);
                else segments.Add((day, day, active, extension));
            }
            return segments.Select(s => new PaymentRatePeriod(SegmentDays(s.Start, s.End, s.Extension ?? s.Change),
                guide ? s.Change?.GuideDailyPrice ?? input.GuideDailyPrice : s.Change?.TransportDailyPrice ?? input.DailyPrice,
                guide ? s.Change?.GuidePriceDifference ?? 0m : s.Change?.PriceDifference ?? 0m,
                $"{s.Start:dd.MM.yyyy}–{s.End:dd.MM.yyyy}")).ToArray();
        }
        var transport = BuildPeriods(false);
        if (transport.Length == 0) return input;
        var guide = BuildPeriods(true);
        return PaymentRatePeriodService.Apply(input, transport,
            input.ProgramType == TransportationProgramType.SpecialEducation ? guide : null);
    }
}
