namespace OzelEgitimHakedis.Core.Models;

public sealed record DeductionBreakdown(
    decimal Withholding,
    decimal StampTax,
    decimal TaxDebt,
    decimal InspectionPenalty,
    decimal SocialSecurityDebt,
    decimal MinimumWageSupport,
    decimal AdditionalGuarantee,
    decimal Adjustment = 0m,
    decimal IncomeTax = 0m,
    decimal EquipmentRent = 0m,
    decimal DelayPenalty = 0m,
    decimal AdvanceOffset = 0m,
    decimal EnforcementDebt = 0m)
{
    public decimal Total =>
        Withholding
        + StampTax
        + TaxDebt
        + InspectionPenalty
        + SocialSecurityDebt
        + MinimumWageSupport
        + AdditionalGuarantee
        + Adjustment + IncomeTax + EquipmentRent + DelayPenalty + AdvanceOffset + EnforcementDebt;
}
