using OzelEgitimHakedis.Core.Models;
using OzelEgitimHakedis.Core.Services;
using Xunit;

namespace OzelEgitimHakedis.Tests;

public sealed class PaymentAdjustmentTests
{
    [Fact]
    public void SignedAdjustmentAndAdditionalDeductionsAffectNet()
    {
        var input = new ProgressPaymentInput(1, 100m, 0m, 0m, 1000m, true, 0m, 0m, 0m,
            ProgramType: TransportationProgramType.BasicOrSecondary);
        var baseline = ProgressPaymentCalculator.Calculate(input);
        foreach (var (adjustment, expectedDifference) in new[] { (0.01m, 1.25m), (-0.01m, 1.23m) })
        {
            var result = ProgressPaymentCalculator.Calculate(input with
            {
                ManualDeductions = new DeductionOverrides(Adjustment: adjustment, IncomeTax: 1m, EnforcementDebt: 0.24m)
            });
            Assert.Equal(expectedDifference, baseline.NetPayable - result.NetPayable);
            Assert.Equal(result.TotalDeductions, result.Deductions.Total);
        }
    }

    [Fact]
    public void NegativeOrdinaryDeductionIsRejected()
    {
        var input = new ProgressPaymentInput(1, 100m, 0m, 0m, 1000m, true, 0m, 0m, 0m,
            ManualDeductions: new DeductionOverrides(EnforcementDebt: -0.01m));
        Assert.Throws<ArgumentOutOfRangeException>(() => ProgressPaymentCalculator.Calculate(input));
    }
}
