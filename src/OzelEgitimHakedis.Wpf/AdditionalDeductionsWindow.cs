using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using OzelEgitimHakedis.Core.Models;
using OzelEgitimHakedis.Core.Services;

namespace OzelEgitimHakedis.Wpf;

internal sealed class AdditionalDeductionsWindow : Window
{
    private readonly TextBox[] _fields = new TextBox[7];
    private readonly TextBlock _error = new() { Foreground = System.Windows.Media.Brushes.OrangeRed, TextWrapping = TextWrapping.Wrap };
    public AdditionalDeductions? Result { get; private set; }

    public AdditionalDeductionsWindow(string title, ProgressPaymentInput input, ProgressPaymentCalculationConstants? constants)
    {
        Title = "Kesintiler — " + title; Width = 560; SizeToContent = SizeToContent.Height;
        MaxHeight = Math.Max(360, SystemParameters.WorkArea.Height - 48);
        WindowStartupLocation = WindowStartupLocation.CenterOwner; Background = NightTheme.Surface; Foreground = NightTheme.Text;
        var panel = new StackPanel { Margin = new Thickness(18) };
        var extra = input.AdditionalDeductions ?? new();
        var labels = new[] { "Gelir / Kurumlar Vergisi (%)", "İdare Makinesi Kiraları", "Gecikme Cezası",
            "Avans Mahsubu", "İcra Borcu", "Ceza ve Diğer Kesintiler", "KDV Tevkifat Payı (10 üzerinden)" };
        var values = new[] { extra.IncomeTaxRate * 100, extra.AdministrationRent, extra.DelayPenalty,
            extra.AdvanceRecovery, extra.EnforcementDebt, extra.OtherDeductions, (extra.VatWithholdingShare ?? 0.5m) * 10 };
        var tr = CultureInfo.GetCultureInfo("tr-TR");
        var calculation = ProgressPaymentCalculator.Calculate(input, constants ?? ProgressPaymentCalculationConstants.Defaults);
        panel.Children.Add(new TextBlock { Text = $"Vergi matrahı (E, KDV hariç): {calculation.TotalAmount:N2} TL. Vergi oranını yüzde olarak girin. KDV tevkifat payı taşıma ve rehbere uygulanır. Diğer tutarlar TL cinsindendir.",
            TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0,0,0,6) });
        for (var i = 0; i < labels.Length; i++)
        {
            panel.Children.Add(new TextBlock { Text = labels[i], Margin = new Thickness(0,7,0,3) });
            _fields[i] = new TextBox { Text = values[i].ToString("0.####", tr),
                Style = (Style)Application.Current.FindResource("FieldTextBox"), Foreground = NightTheme.Text,
                CaretBrush = System.Windows.Media.Brushes.White };
            panel.Children.Add(_fields[i]);
        }
        panel.Children.Add(new TextBlock { Text = "Mevcut kesintiler", FontWeight = FontWeights.SemiBold,
            Margin = new Thickness(0,12,0,4) });
        var existing = new (string Label, decimal Amount)[]
        {
            ("Damga Vergisi", calculation.Deductions.StampTax),
            ("KDV Tevkifatı", calculation.Deductions.Withholding),
            ("Sosyal Sigortalar Kurumu Kesintisi", calculation.Deductions.SocialSecurityDebt),
            ("Bu Hakedişle Ödenen Fiyat Farkı Teminat Kesintisi", calculation.Deductions.AdditionalGuarantee),
            ("Vergi Borcu", calculation.Deductions.TaxDebt),
            ("Asgari Ücret Destek Tutarı Kesintisi", calculation.Deductions.MinimumWageSupport)
        };
        foreach (var item in existing)
            panel.Children.Add(new TextBlock { Text = $"{item.Label} · {item.Amount:N2} TL", TextWrapping = TextWrapping.Wrap,
                Foreground = NightTheme.Text, Margin = new Thickness(0,2,0,2) });
        panel.Children.Add(_error);
        var actions = new WrapPanel { HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0,10,0,0) };
        actions.Children.Add(new Button { Content = "Vazgeç", IsCancel = true, Padding = new Thickness(12,5,12,5) });
        var apply = new Button { Content = "Uygula", Padding = new Thickness(12,5,12,5), Margin = new Thickness(8,0,0,0) };
        apply.Click += (_,_) =>
        {
            var parsed = new decimal[7];
            for (var i = 0; i < parsed.Length; i++)
                if (!TurkishMoneyInput.TryParseCalculationAmount(_fields[i].Text, out parsed[i]) || parsed[i] < 0 || (i == 0 && parsed[i] > 100) || (i == 6 && parsed[i] > 10))
                { _error.Text = "Tutarları ve %0–100 arasındaki vergi oranını kontrol edin."; return; }
            Result = new(parsed[0] / 100, parsed[1], parsed[2], parsed[3], parsed[4], parsed[5], parsed[6] / 10);
            DialogResult = true;
        };
        actions.Children.Add(apply); panel.Children.Add(actions);
        Content = new ScrollViewer { Content = panel, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
    }
}
