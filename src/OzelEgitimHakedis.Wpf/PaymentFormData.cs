namespace OzelEgitimHakedis.Wpf;
internal sealed record PaymentFormData(
    string DailyPriceText = "",
    string DiscountText = "",
    string GuideDailyPriceText = "",
    string GuideDiscountText = "",
    string GuidePriceDifferenceText = "",
    string GuideWorkDaysText = "",
    string InspectionPenaltyText = "",
    string MinimumWageSupportText = "",
    string PriceDifferenceText = "",
    string SocialSecurityDebtText = "",
    string TaxDebtText = "",
    string WorkDaysText = "");
