using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace OzelEgitimHakedis.Wpf;

internal sealed class TotalPaymentAdjustmentWindow : Window
{
    public decimal NetAdjustment { get; private set; }

    public TotalPaymentAdjustmentWindow(decimal currentNet, decimal previousAdjustment)
    {
        var culture = CultureInfo.GetCultureInfo("tr-TR");
        Title = "Toplam hakediş kuruş düzeltmesi";
        Width = 460;
        SizeToContent = SizeToContent.Height;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        Background = new SolidColorBrush(Color.FromRgb(8, 35, 59));
        Foreground = Brushes.White;
        var panel = new StackPanel { Margin = new Thickness(20) };
        Content = panel;
        var baseNet = currentNet - previousAdjustment;
        panel.Children.Add(new TextBlock { Text = $"Düzeltmesiz toplam net  {baseNet:N2} ₺", FontWeight = FontWeights.Bold });
        panel.Children.Add(new TextBlock
        {
            Text = "Pozitif tutar toplam neti artırır, negatif tutar azaltır. Düzeltme seçili hatların toplamına bir kez uygulanır.",
            TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 8, 0, 12)
        });
        panel.Children.Add(new TextBlock { Text = "Net ödeme düzeltmesi (+ / -)" });
        var field = new TextBox { Text = previousAdjustment.ToString("N2", culture), Padding = new Thickness(6), Margin = new Thickness(0, 4, 0, 6) };
        panel.Children.Add(field);
        var total = new TextBlock { Margin = new Thickness(0, 4, 0, 8) };
        panel.Children.Add(total);
        var error = new TextBlock { Foreground = Brushes.Orange, TextWrapping = TextWrapping.Wrap };
        panel.Children.Add(error);
        void UpdateTotal()
        {
            total.Text = TurkishMoneyInput.TryParseCents(field.Text.Trim(), out var amount)
                ? $"Yeni toplam net  {(baseNet + amount).ToString("N2", culture)} ₺" : "Tutarı kontrol edin.";
        }
        field.TextChanged += (_, _) => UpdateTotal();
        UpdateTotal();
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        var apply = new Button { Content = "Uygula", IsDefault = true, Padding = new Thickness(14, 5, 14, 5) };
        apply.Click += (_, _) =>
        {
            if (!TurkishMoneyInput.TryParseCents(field.Text.Trim(), out var amount))
            { error.Text = "En fazla iki ondalık basamaklı bir tutar girin."; return; }
            NetAdjustment = amount;
            DialogResult = true;
        };
        buttons.Children.Add(apply);
        buttons.Children.Add(new Button { Content = "İptal", IsCancel = true, Padding = new Thickness(14, 5, 14, 5), Margin = new Thickness(8, 0, 0, 0) });
        panel.Children.Add(buttons);
    }
}
