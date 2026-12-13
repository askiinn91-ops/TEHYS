using System.Globalization;
using System.Reflection;
using OzelEgitimHakedis.Wpf;
using Xunit;

namespace OzelEgitimHakedis.Wpf.Tests;

public sealed class SinglePaymentMoneyInputTests
{
    [Theory]
    [InlineData("en-US", "12.536,48", 12536.48)]
    [InlineData("en-US", "12,34", 12.34)]
    [InlineData("tr-TR", "12.536,48", 12536.48)]
    public void FormMoneyInput_UsesTurkishSeparatorsRegardlessOfMachineCulture(string cultureName, string input, double expected)
    {
        var old = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(cultureName);
            var method = typeof(WorkspaceMoney).GetMethod("TryParseDecimalOrZero", BindingFlags.NonPublic | BindingFlags.Static)!;
            object?[] args = [input, 0m];
            Assert.True((bool)method.Invoke(null, args)!);
            Assert.Equal((decimal)expected, (decimal)args[1]!);
        }
        finally { CultureInfo.CurrentCulture = old; }
    }

    [Theory]
    [InlineData("en-US")]
    [InlineData("tr-TR")]
    public void RestoredFormMoney_PreservesHistoricalFourDigitPrecisionWhenSaving(string cultureName)
    {
        var old = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(cultureName);
            var format = typeof(WorkspaceMoney).GetMethod("FormatCalculationInput", BindingFlags.NonPublic | BindingFlags.Static)!;
            var parse = typeof(WorkspaceMoney).GetMethod("TryParseDecimalOrZero", BindingFlags.NonPublic | BindingFlags.Static)!;
            var text = (string)format.Invoke(null, [19539.1608m])!;
            object?[] args = [text, 0m];
            Assert.True((bool)parse.Invoke(null, args)!);
            Assert.Contains(",", text, StringComparison.Ordinal);
        }
        finally { CultureInfo.CurrentCulture = old; }
    }

    [Theory]
    [InlineData("12,34567")]
    [InlineData("12,00000")]
    [InlineData("12.536,48001")]
    public void FormMoneyInput_RejectsMoreThanFourFractionalDigits(string input)
    {
        var method = typeof(WorkspaceMoney).GetMethod("TryParseDecimalOrZero", BindingFlags.NonPublic | BindingFlags.Static)!;
        object?[] args = [input, 0m];
        Assert.False((bool)method.Invoke(null, args)!);
    }
}
