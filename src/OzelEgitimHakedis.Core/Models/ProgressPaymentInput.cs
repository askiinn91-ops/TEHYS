namespace OzelEgitimHakedis.Core.Models;

public sealed record ProgressPaymentInput(
    decimal WorkDays,
    decimal DailyPrice,
    decimal DiscountAmount,
    decimal PriceDifference,
    decimal ContractAmount,
    bool IsVatExempt,
    decimal TaxDebt,
    decimal SocialSecurityDebt,
    decimal MinimumWageSupport,
    decimal InspectionPenalty = 0m,
    decimal GuideWorkDays = 0m,
    decimal GuideDailyPrice = 0m,
    decimal GuideDiscountAmount = 0m,
    decimal GuidePriceDifference = 0m,
    TransportationProgramType ProgramType = TransportationProgramType.SpecialEducation,
    IReadOnlyList<PaymentRatePeriod>? TransportPeriods = null,
    IReadOnlyList<PaymentRatePeriod>? GuidePeriods = null,
    bool HasPeriodChanges = false,
    DeductionOverrides? ManualDeductions = null,
    string? ConfirmedWorkIncreaseKey = null)
{
    public bool IncludeVat => !IsVatExempt;
}

public sealed record PaymentRatePeriod(decimal WorkDays, decimal DailyPrice, decimal PriceDifference = 0m, string Description = "");

public sealed record DeductionOverrides(
    decimal? Withholding = null,
    decimal? StampTax = null,
    decimal? TaxDebt = null,
    decimal? InspectionPenalty = null,
    decimal? SocialSecurityDebt = null,
    decimal? MinimumWageSupport = null,
    decimal? AdditionalGuarantee = null,
    decimal Adjustment = 0m,
    decimal? IncomeTax = null,
    decimal? EquipmentRent = null,
    decimal? DelayPenalty = null,
    decimal? AdvanceOffset = null,
    decimal? EnforcementDebt = null,
    decimal BatchAdjustment = 0m);
