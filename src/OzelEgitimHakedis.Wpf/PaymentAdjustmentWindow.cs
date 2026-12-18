using System.Windows;
using System.Windows.Controls;
using OzelEgitimHakedis.Core.Models;

namespace OzelEgitimHakedis.Wpf;

internal sealed class PaymentAdjustmentWindow : Window
{
    private readonly Dictionary<string, TextBox> _fields = new();
    private readonly Dictionary<string, string> _initial = new();
    private readonly DeductionOverrides? _previous;
    public DeductionOverrides? Result { get; private set; }

    public PaymentAdjustmentWindow(string route, ProgressPaymentCalculation calculation, DeductionOverrides? previous)
    {
        _previous = previous;
        Title = "Hakediş kesintileri ve kuruş düzeltmesi";
        Width = 480;
        SizeToContent = SizeToContent.Height;
        MaxHeight = SystemParameters.WorkArea.Height;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        var panel = new StackPanel { Margin = new Thickness(20) };
        Content = new ScrollViewer { Content = panel, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        panel.Children.Add(new TextBlock { Text = route, FontWeight = FontWeights.Bold, TextWrapping = TextWrapping.Wrap });
        panel.Children.Add(new TextBlock
        {
            Text = "Değiştirdiğiniz kesintiler bu hakedişe uygulanır. Kuruş düzeltmesinde pozitif tutar neti artırır, negatif tutar azaltır.",
            TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 6, 0, 10)
        });
        var d = calculation.Deductions;
        Add("KDV tevkifatı", d.Withholding);
        Add("Damga vergisi", d.StampTax);
        Add("Vergi borcu", d.TaxDebt);
        Add("Denetim cezası", d.InspectionPenalty);
        Add("SGK borcu", d.SocialSecurityDebt);
        Add("Asgari ücret desteği", d.MinimumWageSupport);
        Add("Ek kesin teminat", d.AdditionalGuarantee);
        Add("Gelir / kurumlar vergisi", d.IncomeTax);
        Add("İdare makinesi kiraları", d.EquipmentRent);
        Add("Gecikme cezası", d.DelayPenalty);
        Add("Avans mahsubu", d.AdvanceOffset);
        Add("İcra borcu", d.EnforcementDebt);
        Add("Net ödeme düzeltmesi (+ / -)", -(previous?.Adjustment ?? 0m));
        var error = new TextBlock { Foreground = System.Windows.Media.Brushes.DarkRed, TextWrapping = TextWrapping.Wrap };
        panel.Children.Add(error);
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        var reset = new Button { Content = "Otomatiğe dön", Padding = new Thickness(8, 5, 8, 5), Margin = new Thickness(0, 0, 8, 0) };
        reset.Click += (_, _) => { Result = null; DialogResult = true; };
        var save = new Button { Content = "Uygula", IsDefault = true, Padding = new Thickness(14, 5, 14, 5) };
        save.Click += (_, _) =>
        {
            var values = new decimal?[13];
            var names = _fields.Keys.ToArray();
            for (var i = 0; i < names.Length; i++)
            {
                var text = _fields[names[i]].Text.Trim();
                if (!TurkishMoneyInput.TryParseCents(text, out var value) || (i < 12 && value < 0))
                { error.Text = "Kesintiler için sıfır veya pozitif, düzeltme için işaretli bir kuruş tutarı girin."; return; }
                if (text != _initial[names[i]]) values[i] = value;
            }
            Result = new DeductionOverrides(
                values[0] ?? _previous?.Withholding, values[1] ?? _previous?.StampTax,
                values[2] ?? _previous?.TaxDebt, values[3] ?? _previous?.InspectionPenalty,
                values[4] ?? _previous?.SocialSecurityDebt, values[5] ?? _previous?.MinimumWageSupport,
                values[6] ?? _previous?.AdditionalGuarantee, values[12].HasValue ? -values[12]!.Value : _previous?.Adjustment ?? 0m,
                values[7] ?? _previous?.IncomeTax, values[8] ?? _previous?.EquipmentRent,
                values[9] ?? _previous?.DelayPenalty, values[10] ?? _previous?.AdvanceOffset, values[11] ?? _previous?.EnforcementDebt);
            DialogResult = true;
        };
        var cancel = new Button { Content = "İptal", IsCancel = true, Padding = new Thickness(14, 5, 14, 5), Margin = new Thickness(8, 0, 0, 0) };
        buttons.Children.Add(reset); buttons.Children.Add(save); buttons.Children.Add(cancel);
        panel.Children.Add(buttons);
        void Add(string label, decimal value)
        {
            panel.Children.Add(new TextBlock { Text = label, Margin = new Thickness(0, 5, 0, 2) });
            var text = decimal.Round(value, 2, MidpointRounding.AwayFromZero).ToString("N2", System.Globalization.CultureInfo.GetCultureInfo("tr-TR"));
            var field = new TextBox { Text = text, Padding = new Thickness(5) };
            _fields[label] = field; _initial[label] = text; panel.Children.Add(field);
        }
    }
}
