namespace OzelEgitimHakedis.Core.Models;

public enum RouteServiceChangeKind
{
    WorkIncrease,
    TimeExtension,
    GuideWorkIncrease
}

/// <summary>Approved route-specific change. EndDate is inclusive; null means the contract end.</summary>
public sealed record RouteServiceChange(
    RouteServiceChangeKind Kind,
    DateOnly StartDate,
    DateOnly? EndDate,
    decimal TransportDailyPrice,
    decimal GuideDailyPrice,
    decimal PriceDifference,
    decimal GuidePriceDifference,
    DateOnly? ApprovalDate,
    string ApprovalNumber,
    decimal AdditionalAmount,
    decimal? ApprovedWorkDays = null,
    bool SeparatePriceType = false);
