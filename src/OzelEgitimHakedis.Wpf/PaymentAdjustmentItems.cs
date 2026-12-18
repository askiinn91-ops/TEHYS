using OzelEgitimHakedis.Core.Models;

namespace OzelEgitimHakedis.Wpf;

internal enum PaymentAdjustmentItem
{
    Withholding, StampTax, TaxDebt, InspectionPenalty, SocialSecurityDebt, MinimumWageSupport,
    AdditionalGuarantee, IncomeTax, EquipmentRent, DelayPenalty, AdvanceOffset, EnforcementDebt, NetAdjustment
}

internal sealed record PaymentAdjustmentOption(PaymentAdjustmentItem Item, string Label);
internal sealed record PaymentAdjustmentGroup(string Name, IReadOnlyList<WorkspaceModels.MultiRoutePaymentDraftRow> Rows);

internal static class PaymentAdjustmentItems
{
    internal static readonly PaymentAdjustmentOption[] Options =
    {
        new(PaymentAdjustmentItem.Withholding, "KDV tevkifatı"),
        new(PaymentAdjustmentItem.StampTax, "Damga vergisi"),
        new(PaymentAdjustmentItem.TaxDebt, "Vergi borcu"),
        new(PaymentAdjustmentItem.InspectionPenalty, "Denetim cezası"),
        new(PaymentAdjustmentItem.SocialSecurityDebt, "SGK borcu"),
        new(PaymentAdjustmentItem.MinimumWageSupport, "Asgari ücret desteği"),
        new(PaymentAdjustmentItem.AdditionalGuarantee, "Ek kesin teminat"),
        new(PaymentAdjustmentItem.IncomeTax, "Gelir / kurumlar vergisi"),
        new(PaymentAdjustmentItem.EquipmentRent, "İdare makinesi kiraları"),
        new(PaymentAdjustmentItem.DelayPenalty, "Gecikme cezası"),
        new(PaymentAdjustmentItem.AdvanceOffset, "Avans mahsubu"),
        new(PaymentAdjustmentItem.EnforcementDebt, "İcra borcu"),
        new(PaymentAdjustmentItem.NetAdjustment, "Net ödeme düzeltmesi")
    };

    internal static decimal Get(DeductionBreakdown d, PaymentAdjustmentItem item) => item switch
    {
        PaymentAdjustmentItem.Withholding => d.Withholding,
        PaymentAdjustmentItem.StampTax => d.StampTax,
        PaymentAdjustmentItem.TaxDebt => d.TaxDebt,
        PaymentAdjustmentItem.InspectionPenalty => d.InspectionPenalty,
        PaymentAdjustmentItem.SocialSecurityDebt => d.SocialSecurityDebt,
        PaymentAdjustmentItem.MinimumWageSupport => d.MinimumWageSupport,
        PaymentAdjustmentItem.AdditionalGuarantee => d.AdditionalGuarantee,
        PaymentAdjustmentItem.IncomeTax => d.IncomeTax,
        PaymentAdjustmentItem.EquipmentRent => d.EquipmentRent,
        PaymentAdjustmentItem.DelayPenalty => d.DelayPenalty,
        PaymentAdjustmentItem.AdvanceOffset => d.AdvanceOffset,
        PaymentAdjustmentItem.EnforcementDebt => d.EnforcementDebt,
        PaymentAdjustmentItem.NetAdjustment => d.Adjustment,
        _ => throw new ArgumentOutOfRangeException(nameof(item))
    };

    internal static DeductionOverrides Set(DeductionOverrides d, PaymentAdjustmentItem item, decimal value) => item switch
    {
        PaymentAdjustmentItem.Withholding => d with { Withholding = value },
        PaymentAdjustmentItem.StampTax => d with { StampTax = value },
        PaymentAdjustmentItem.TaxDebt => d with { TaxDebt = value },
        PaymentAdjustmentItem.InspectionPenalty => d with { InspectionPenalty = value },
        PaymentAdjustmentItem.SocialSecurityDebt => d with { SocialSecurityDebt = value },
        PaymentAdjustmentItem.MinimumWageSupport => d with { MinimumWageSupport = value },
        PaymentAdjustmentItem.AdditionalGuarantee => d with { AdditionalGuarantee = value },
        PaymentAdjustmentItem.IncomeTax => d with { IncomeTax = value },
        PaymentAdjustmentItem.EquipmentRent => d with { EquipmentRent = value },
        PaymentAdjustmentItem.DelayPenalty => d with { DelayPenalty = value },
        PaymentAdjustmentItem.AdvanceOffset => d with { AdvanceOffset = value },
        PaymentAdjustmentItem.EnforcementDebt => d with { EnforcementDebt = value },
        _ => throw new ArgumentOutOfRangeException(nameof(item))
    };

    internal static void Apply(PaymentAdjustmentGroup group, PaymentAdjustmentItem item, decimal delta)
    {
        var rows = group.Rows;
        if (rows.Count == 0) return;
        var changes = new List<(WorkspaceModels.MultiRoutePaymentDraftRow Row, DeductionOverrides Value)>();
        var remaining = delta;
        foreach (var row in rows)
        {
            var preview = row.Preview ?? throw new InvalidOperationException("Hesap girdilerini kontrol edin.");
            var manual = row.ManualDeductions ?? new DeductionOverrides();
            if (item == PaymentAdjustmentItem.NetAdjustment)
            {
                changes.Add((row, manual with { BatchAdjustment = manual.BatchAdjustment - delta }));
                remaining = 0;
                break;
            }
            var current = Get(preview.Deductions, item);
            var part = remaining >= 0 ? remaining : -Math.Min(current, -remaining);
            if (part != 0) changes.Add((row, Set(manual, item, current + part)));
            remaining -= part;
            if (remaining == 0) break;
        }
        if (remaining != 0) throw new ArgumentException("Kesinti toplamı sıfırın altına inemez.");
        foreach (var change in changes) change.Row.SetManualDeductions(change.Value);
    }
}
