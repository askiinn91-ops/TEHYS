using OzelEgitimHakedis.Core.Models;
using OzelEgitimHakedis.Core.Services;
namespace OzelEgitimHakedis.Wpf;

internal static class OehsCombinedDocumentContext
{
    internal static OehsOfficialDocumentContext Combine(IReadOnlyList<OehsOfficialDocumentContext> contexts)
    {
        var first=contexts[0];
        if(contexts.Count==1)return first;
        decimal Sum(Func<ProgressPaymentCalculation,decimal> field)=>contexts.Sum(c=>field(c.Calculation));
        decimal Ded(Func<DeductionBreakdown,decimal> field)=>contexts.Sum(c=>field(c.Calculation.Deductions));
        var calculation=first.Calculation with
        {
            ServiceAmount=Sum(c=>c.ServiceAmount),PriceDifferenceExcludingVat=Sum(c=>c.PriceDifferenceExcludingVat),
            TotalAmount=Sum(c=>c.TotalAmount),Vat=Sum(c=>c.Vat),Withholding=Sum(c=>c.Withholding),
            InvoiceAmountAfterWithholding=Sum(c=>c.InvoiceAmountAfterWithholding),StampTax=Sum(c=>c.StampTax),
            GrossAmount=Sum(c=>c.GrossAmount),TotalDeductions=Sum(c=>c.TotalDeductions),NetPayable=Sum(c=>c.NetPayable),
            AdditionalGuarantee=Sum(c=>c.AdditionalGuarantee),GuideServiceAmount=Sum(c=>c.GuideServiceAmount),
            GuidePriceDifferenceExcludingVat=Sum(c=>c.GuidePriceDifferenceExcludingVat),TransportNetAmount=Sum(c=>c.TransportNetAmount),
            GuideNetAmount=Sum(c=>c.GuideNetAmount),TransportVat=Sum(c=>c.TransportVat),GuideVat=Sum(c=>c.GuideVat),
            TransportWithholding=Sum(c=>c.TransportWithholding),GuideWithholding=Sum(c=>c.GuideWithholding),
            Deductions=new(Ded(d=>d.Withholding),Ded(d=>d.StampTax),Ded(d=>d.TaxDebt),Ded(d=>d.InspectionPenalty),
                Ded(d=>d.SocialSecurityDebt),Ded(d=>d.MinimumWageSupport),Ded(d=>d.AdditionalGuarantee),Ded(d=>d.Adjustment),Ded(d=>d.IncomeTax),Ded(d=>d.EquipmentRent),
                Ded(d=>d.DelayPenalty),Ded(d=>d.AdvanceOffset),Ded(d=>d.EnforcementDebt))
        };
        var name=string.Join(" - ",contexts.Select(c=>StripSuffix(string.IsNullOrWhiteSpace(c.RouteName)?c.WorkName:c.RouteName)))+" Hattı Taşıma İşi";
        static decimal Round2(decimal value)=>decimal.Round(value,2,MidpointRounding.AwayFromZero);
        var combinedStampTax=contexts.Sum(c=>c.ReportStampTax ?? ProgressPaymentReportService.CalculateReportStampTax(c.Calculation,c.ProgramType,RawDifference(c)));
        var combinedTotals=new ProgressPaymentReportTotals(
            contexts.Sum(c=>c.ReportTotals.CumulativeServiceAmount),
            contexts.Sum(c=>c.ReportTotals.CumulativePriceDifference),
            contexts.Sum(c=>c.ReportTotals.CumulativeTotal),
            contexts.Sum(c=>c.ReportTotals.PreviousTotal),
            contexts.Sum(c=>c.ReportTotals.CurrentTotal))
        {
            CurrentPriceDifference=contexts.Sum(c=>c.ReportTotals.CurrentPriceDifference),
            CumulativePriceDifferenceForDisplay=contexts.Sum(c=>c.ReportTotals.CumulativePriceDifferenceForDisplay ?? c.ReportTotals.CumulativePriceDifference)
        };
        var combinedRoundedDeductions=
            Round2(calculation.Deductions.Withholding)+
            Round2(combinedStampTax)+
            Round2(calculation.Deductions.TaxDebt)+
            Round2(calculation.Deductions.InspectionPenalty)+
            Round2(calculation.Deductions.SocialSecurityDebt)+
            Round2(calculation.Deductions.MinimumWageSupport)+
            Round2(calculation.Deductions.AdditionalGuarantee)+
            Round2(calculation.Deductions.Adjustment)+Round2(calculation.Deductions.IncomeTax)+
            Round2(calculation.Deductions.EquipmentRent)+Round2(calculation.Deductions.DelayPenalty)+
            Round2(calculation.Deductions.AdvanceOffset)+Round2(calculation.Deductions.EnforcementDebt);
        var combinedGross=Round2(combinedTotals.CurrentTotal+calculation.Vat);
        var workIncreases=contexts.SelectMany(c=>c.WorkIncreases ?? Array.Empty<WorkIncreaseRecord>()).DistinctBy(x=>x.Id).ToArray();
        return first with
        {
            WorkName=name,RouteName=name,RouteNumber=string.Join("+",contexts.Select(c=>c.RouteNumber)),IsCombined=true,
            Calculation=calculation,ContractAmount=contexts.Sum(c=>c.ContractAmount),
            ReportStampTax=combinedStampTax,
            ReportDeductions=combinedRoundedDeductions,
            Payments=contexts.SelectMany(c=>c.Payments).DistinctBy(p=>p.Id).ToArray(),
            ReportNetPayable=combinedGross-combinedRoundedDeductions,
            PreviousDeduction=contexts.Sum(c=>c.PreviousDeduction),
            ReportTotals=combinedTotals,
            RawTransportPriceDifference=contexts.Sum(RawDifference),
            TimeExtension=first.TimeExtension ?? contexts.Select(c=>c.TimeExtension).FirstOrDefault(x=>x is not null),
            WorkIncreases=workIncreases
        };
    }

    private static decimal RawDifference(OehsOfficialDocumentContext c)=>c.Payments
        .Where(p=>p.PeriodDate==c.PeriodDate && p.ProgressPaymentNumber==c.ProgressPaymentNumber)
        .OrderByDescending(p=>p.CreatedAt).FirstOrDefault()?.Input.PriceDifference ?? c.Calculation.PriceDifferenceExcludingVat;

    private static string StripSuffix(string name)
    {
        name=name.Trim();
        foreach(var suffix in new[]{" Hattı Öğrenci Taşıma İşi"," Hattı Taşıma İşi"," Hattı"})
            if(name.EndsWith(suffix,StringComparison.OrdinalIgnoreCase))return name[..^suffix.Length].TrimEnd();
        return name;
    }
}
