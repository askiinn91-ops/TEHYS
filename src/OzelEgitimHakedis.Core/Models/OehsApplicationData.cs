namespace OzelEgitimHakedis.Core.Models;

public sealed record OehsApplicationData(
    ContractDraftData? Contract,
    IReadOnlyList<RouteData> Routes,
    IReadOnlyList<Contractor> Contractors,
    IReadOnlyList<ProgressPaymentHistoryData>? ProgressPayments = null,
    IReadOnlyList<ContractDraftData>? Contracts = null,
    ProgressPaymentCalculationConstants? CalculationConstants = null,
    IReadOnlyList<ProgressPaymentCalculationConstantsChange>? CalculationConstantsHistory = null,
    IReadOnlyList<HybridPaymentDraftData>? HybridPaymentDrafts = null,
    IReadOnlyList<WorkIncreaseRecord>? WorkIncreases = null)
{
    public static OehsApplicationData Empty =>
        new(
            null,
            Array.Empty<RouteData>(),
            Array.Empty<Contractor>(),
            Array.Empty<ProgressPaymentHistoryData>(),
            Array.Empty<ContractDraftData>(),
            CalculationConstants: null,
            CalculationConstantsHistory: Array.Empty<ProgressPaymentCalculationConstantsChange>(),
            WorkIncreases: Array.Empty<WorkIncreaseRecord>());
}

public sealed record ContractTimeExtension(
    DateOnly ApprovalDate,
    string ApprovalNumber,
    int DurationDays,
    DateOnly? ExtendedEndDate = null);

public sealed record WorkIncreaseRecord(
    Guid Id,
    TransportationProgramType ProgramType,
    string TenderNumber,
    string ContractNumber,
    string ContractorTaxOrIdentityNumber,
    string RouteNumber,
    string RouteName,
    DateOnly ApprovalDate,
    string ApprovalNumber,
    decimal NewDailyPrice,
    decimal AnnualIncreaseAmount,
    DateOnly EffectiveDate,
    DateTime CreatedAt = default,
    decimal? PreviousDailyPrice = null);

public sealed record ContractDraftData(
    string TenderNumber,
    string ContractNumber,
    string WorkName,
    string ContractorName,
    decimal ContractAmount,
    DateOnly StartDate,
    DateOnly EndDate,
    bool VatExempt,
    DateOnly? TenderDate = null,
    DateOnly? ContractDate = null,
    string ContractorTaxOrIdentityNumber = "",
    string BankAccountNumber = "",
    int ContractWorkDays = 0,
    decimal TransportDailyPrice = 0m,
    TransportationProgramType ProgramType = TransportationProgramType.SpecialEducation,
    ContractTimeExtension? TimeExtension = null)
{
    public string ProgramDisplayText => ProgramType == TransportationProgramType.BasicOrSecondary
        ? "Temel Eğitim/Ortaöğretim Taşıma" : "Özel Eğitim Taşıma";
    public string DisplayText => $"{TenderNumber} • {ProgramDisplayText}";
}

public sealed record RouteData(
    string RouteNumber,
    string Name,
    decimal DailyPrice,
    decimal GuideDailyPrice = 0m,
    decimal TransportWorkDays = 0m,
    string TenderNumber = "",
    string ContractorTaxOrIdentityNumber = "",
    string ContractNumber = "",
    TransportationProgramType ProgramType = TransportationProgramType.SpecialEducation,
    decimal? ContractAmount = null,
    DateOnly? ContractDate = null);

public sealed record ProgressPaymentHistoryData(
    Guid Id,
    DateTime CreatedAt,
    ProgressPaymentInput Input,
    ProgressPaymentCalculation Calculation,
    int? ProgressPaymentNumber = null,
    DateOnly? PeriodDate = null,
    string? RouteNumber = null,
    string? RouteName = null,
    string? WorkName = null,
    string? ContractorName = null,
    string? TenderNumber = null,
    string? ContractNumber = null,
    DateOnly? TenderDate = null,
    DateOnly? ContractDate = null,
    DateOnly? ContractStartDate = null,
    DateOnly? ContractEndDate = null,
    string? BankAccountNumber = null,
    string? ContractorTaxOrIdentityNumber = null,
    Guid? BatchId = null,
    string? BatchDisplayName = null,
    string? BatchRouteNumbers = null);
/// <summary>Confirmed, period-specific grid input; never an issued payment or archive.</summary>
public sealed record HybridPaymentDraftData(
    string RouteKey,
    DateOnly PeriodMonth,
    ProgressPaymentInput Input,
    bool MinimumWageSupportEnabled = true,
    RouteData? SourceRoute = null,
    DateTime SavedAt = default);
