namespace OzelEgitimHakedis.Wpf;
internal static class PhoneInputFormatting
{

    internal static string NormalizePhoneNumber(string? value)
    {
        var digits = new string((value ?? string.Empty).Where(char.IsDigit).ToArray());
        if (digits.Length == 0 || digits.All(digit => digit == '0'))
            return string.Empty;

        // Accept Turkish international prefixes as well as the domestic format.
        if (digits.StartsWith("0090", StringComparison.Ordinal) && digits.Length >= 14)
            digits = digits[4..];
        else if (digits.StartsWith("90", StringComparison.Ordinal) && digits.Length >= 12)
            digits = digits[2..];

        // Stored/document values use one domestic prefix; the editor omits it.
        digits = digits.TrimStart('0');
        return digits.Length == 0 ? string.Empty : "0" + digits;
    }

}
