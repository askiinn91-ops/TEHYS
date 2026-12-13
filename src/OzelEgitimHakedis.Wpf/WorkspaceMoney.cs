using Microsoft.Win32;
using OzelEgitimHakedis.Core.Models;
using OzelEgitimHakedis.Core.Services;
using OzelEgitimHakedis.Wpf.Modules;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows;
using static OzelEgitimHakedis.Wpf.ControlInputRules;
using static OzelEgitimHakedis.Wpf.CorrectionComparison;
using static OzelEgitimHakedis.Wpf.OutputDocumentOperations;
using static OzelEgitimHakedis.Wpf.RecordFormatting;
using static OzelEgitimHakedis.Wpf.WorkspaceIdentity;
using static OzelEgitimHakedis.Wpf.WorkspaceModels;
using static OzelEgitimHakedis.Wpf.WorkspaceMoney;
namespace OzelEgitimHakedis.Wpf;
internal static class WorkspaceMoney
{

    internal static bool TryParseWorkDays(string? text, out decimal value)
    {
        value = 0m;
        if (string.IsNullOrWhiteSpace(text))
            return false;

        var trimmed = text.Trim();
        var separator = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;
        var separatorIndex = trimmed.LastIndexOf(separator, StringComparison.Ordinal);
        if (separatorIndex >= 0)
        {
            var fractionalDigits = trimmed.Length - separatorIndex - separator.Length;
            if (fractionalDigits > 20)
                return false;
        }

        return decimal.TryParse(
            trimmed,
            NumberStyles.Number,
            CultureInfo.CurrentCulture,
            out value);
    }


    internal static bool TryParseDecimalOrZero(string? text, out decimal value)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            value = 0m;
            return true;
        }

        return TryParseRequiredMoney(text, out value);
    }


    internal static bool TryParseRequiredMoney(string? text, out decimal value)
    {
        value = 0m;
        var input = text?.Trim();
        if (string.IsNullOrEmpty(input)) return false;
        return TurkishMoneyInput.TryParseCalculationAmount(input, out value);
    }


    internal static bool TryParseDecimal(string? text, out decimal value)
    {
        return decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out value) ||
               decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out value);
    }


    // Monetary editors use the same Turkish separators regardless of machine culture;
    // historical precision beyond kuruş is preserved when a record is reopened.
    internal static string FormatCalculationInput(decimal value) =>
        TurkishMoneyInput.Format(value);


    internal static decimal RoundMoney(decimal value) =>
        decimal.Round(value, 2, MidpointRounding.AwayFromZero);


    internal static string FormatMoney(decimal value) => RoundMoney(value).ToString("N2", CultureInfo.GetCultureInfo("tr-TR")) + " ₺";


    internal static string FormatPercentageInput(decimal fraction) =>
        (fraction * 100m).ToString("0.###", CultureInfo.CurrentCulture);


    internal static bool TryParsePercentageInput(string? text, out decimal fraction)
    {
        fraction = 0m;
        if (!TryParseDecimal(text, out var percent) || percent < 0m || percent > 100m)
            return false;
        fraction = percent / 100m;
        return true;
    }

}
