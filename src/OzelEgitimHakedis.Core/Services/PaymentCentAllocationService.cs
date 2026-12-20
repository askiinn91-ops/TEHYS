using OzelEgitimHakedis.Core.Models;

namespace OzelEgitimHakedis.Core.Services;

public sealed record PaymentCentTotals(decimal Gross, decimal Withholding, decimal StampTax, decimal TaxDebt,
    decimal InspectionPenalty, decimal SocialSecurityDebt, decimal MinimumWageSupport, decimal AdditionalGuarantee,
    decimal Net, decimal IncomeTax = 0m, decimal AdministrationRent = 0m, decimal DelayPenalty = 0m,
    decimal AdvanceRecovery = 0m, decimal EnforcementDebt = 0m, decimal OtherDeductions = 0m)
{
    public decimal[] Components() => new[] { Gross, Withholding, StampTax, TaxDebt, InspectionPenalty,
        SocialSecurityDebt, MinimumWageSupport, AdditionalGuarantee, IncomeTax, AdministrationRent,
        DelayPenalty, AdvanceRecovery, EnforcementDebt, OtherDeductions };
}

public static class PaymentCentAllocationService
{
    public static PaymentCentTotals Totals(IReadOnlyList<ProgressPaymentInput> inputs, ProgressPaymentCalculationConstants constants)
    {
        var results = inputs.Select(i => ProgressPaymentCalculator.Calculate(i with { CentAdjustments = i.CentAdjustments ?? new() }, constants)).ToArray();
        return new(results.Sum(c => c.GrossAmount), results.Sum(c => c.Deductions.Withholding),
            results.Sum(c => c.Deductions.StampTax), results.Sum(c => c.Deductions.TaxDebt),
            results.Sum(c => c.Deductions.InspectionPenalty), results.Sum(c => c.Deductions.SocialSecurityDebt),
            results.Sum(c => c.Deductions.MinimumWageSupport), results.Sum(c => c.Deductions.AdditionalGuarantee),
            results.Sum(c => c.NetPayable), results.Sum(c => c.Deductions.IncomeTax),
            results.Sum(c => c.Deductions.AdministrationRent), results.Sum(c => c.Deductions.DelayPenalty),
            results.Sum(c => c.Deductions.AdvanceRecovery), results.Sum(c => c.Deductions.EnforcementDebt),
            results.Sum(c => c.Deductions.OtherDeductions));
    }

    // Allocate one cent at a time in the displayed route order. Each route retains
    // the existing sub-lira adjustment limit and no amount may become negative.
    public static IReadOnlyList<PaymentCentAdjustments?> Allocate(IReadOnlyList<ProgressPaymentInput> inputs,
        PaymentCentTotals target, ProgressPaymentCalculationConstants constants)
    {
        if (inputs.Count == 0) throw new ArgumentException("Hesaplanmış hat bulunamadı.");
        var calculations = inputs.Select(i => ProgressPaymentCalculator.Calculate(i with { CentAdjustments = i.CentAdjustments ?? new() }, constants)).ToArray();
        var amounts = calculations.Select(c => new[] { c.GrossAmount, c.Deductions.Withholding, c.Deductions.StampTax,
            c.Deductions.TaxDebt, c.Deductions.InspectionPenalty, c.Deductions.SocialSecurityDebt,
            c.Deductions.MinimumWageSupport, c.Deductions.AdditionalGuarantee, c.Deductions.IncomeTax,
            c.Deductions.AdministrationRent, c.Deductions.DelayPenalty, c.Deductions.AdvanceRecovery,
            c.Deductions.EnforcementDebt, c.Deductions.OtherDeductions }).ToArray();
        var adjustments = inputs.Select(i =>
        {
            var a = i.CentAdjustments ?? new();
            return new[] { a.Gross, a.Withholding, a.StampTax, a.TaxDebt, a.InspectionPenalty,
                a.SocialSecurityDebt, a.MinimumWageSupport, a.AdditionalGuarantee, a.IncomeTax,
                a.AdministrationRent, a.DelayPenalty, a.AdvanceRecovery, a.EnforcementDebt, a.OtherDeductions, a.NetRounding };
        }).ToArray();
        var wanted = target.Components();
        if (wanted.Append(target.Net).Any(v => v < 0 || decimal.Round(v,2) != v))
            throw new ArgumentException("Tutarlar negatif olamaz ve en fazla iki ondalık içermelidir.");
        void Distribute(int component, decimal delta, bool rounding)
        {
            if (delta == 0) return;
            var step = Math.Sign(delta) * 0.01m;
            var remaining = Math.Abs(delta);
            var index = 0;
            while (remaining > 0)
            {
                var found = false;
                for (var attempt = 0; attempt < inputs.Count; attempt++)
                {
                    var i = index++ % inputs.Count;
                    if (Math.Abs(adjustments[i][component] + step) >= 1 ||
                        (!rounding && amounts[i][component] + step < 0)) continue;
                    adjustments[i][component] += step;
                    if (!rounding) amounts[i][component] += step;
                    remaining -= 0.01m; found = true; break;
                }
                if (!found) throw new ArgumentException("İstenen fark hat başına bir liradan küçük düzeltme sınırını aşıyor.");
            }
        }
        for (var c = 0; c < wanted.Length; c++)
            Distribute(c, wanted[c] - amounts.Sum(a => a[c]), false);
        var calculatedNet = wanted[0] - wanted.Skip(1).Sum();
        Distribute(14, target.Net - calculatedNet - adjustments.Sum(a => a[14]), true);
        return adjustments.Select(a => (PaymentCentAdjustments?)new PaymentCentAdjustments(a[0],a[1],a[2],a[3],a[4],a[5],a[6],a[7],a[14],
            a[8],a[9],a[10],a[11],a[12],a[13])).ToArray();
    }
}
