using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace OzelEgitimHakedis.Wpf;

internal sealed class TotalPaymentAdjustmentWindow : Window
{
    public PaymentAdjustmentGroup? SelectedGroup { get; private set; }
    public PaymentAdjustmentItem SelectedItem { get; private set; }
    public decimal Adjustment { get; private set; }

    public TotalPaymentAdjustmentWindow(IReadOnlyList<PaymentAdjustmentGroup> groups)
    {
        var tr = CultureInfo.GetCultureInfo("tr-TR");
        Title = "Yüklenici hakediş düzeltmesi";
        Width = 530; SizeToContent = SizeToContent.Height;
        MaxHeight = Math.Max(400, SystemParameters.WorkArea.Height - 35);
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        Background = NightTheme.Surface; Foreground = NightTheme.Text;
        var panel = new StackPanel { Margin = new Thickness(20) };
        Content = new ScrollViewer { Content = panel, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        panel.Children.Add(new TextBlock { Text = "Yüklenici", FontWeight = FontWeights.Bold });
        var groupBox = new ComboBox { ItemsSource = groups, DisplayMemberPath = nameof(PaymentAdjustmentGroup.Name),
            SelectedIndex = 0, Margin = new Thickness(0, 4, 0, 10) };
        panel.Children.Add(groupBox);
        var summary = new StackPanel();
        panel.Children.Add(summary);
        panel.Children.Add(new TextBlock { Text = "Düzeltilecek kalem", FontWeight = FontWeights.Bold, Margin = new Thickness(0, 10, 0, 0) });
        var itemBox = new ComboBox { ItemsSource = PaymentAdjustmentItems.Options,
            DisplayMemberPath = nameof(PaymentAdjustmentOption.Label), SelectedIndex = 0, Margin = new Thickness(0, 4, 0, 8) };
        panel.Children.Add(itemBox);
        var hint = new TextBlock { TextWrapping = TextWrapping.Wrap };
        panel.Children.Add(hint);
        panel.Children.Add(new TextBlock { Text = "Düzeltme tutarı (+ / -)", Margin = new Thickness(0, 6, 0, 0) });
        var field = new TextBox { Text = "0,00", Padding = new Thickness(6), Margin = new Thickness(0, 4, 0, 6) };
        panel.Children.Add(field);
        var total = new TextBlock { TextWrapping = TextWrapping.Wrap, FontWeight = FontWeights.SemiBold };
        var error = new TextBlock { Foreground = Brushes.Orange, TextWrapping = TextWrapping.Wrap };
        panel.Children.Add(total); panel.Children.Add(error);
        decimal Current(PaymentAdjustmentGroup group, PaymentAdjustmentItem item) =>
            group.Rows.Sum(r => PaymentAdjustmentItems.Get(r.Preview!.Deductions, item));
        void Refresh()
        {
            summary.Children.Clear();
            if (groupBox.SelectedItem is not PaymentAdjustmentGroup group || itemBox.SelectedItem is not PaymentAdjustmentOption option) return;
            var previews = group.Rows.Select(r => r.Preview!).ToArray();
            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition());
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            var valid = TurkishMoneyInput.TryParseCents(field.Text.Trim(), out var amount);
            var isNet = option.Item == PaymentAdjustmentItem.NetAdjustment;
            var index = 0;
            void Cell(string text, int row, int column, bool bold)
            {
                var cell = new TextBlock { Text = text, Margin = new Thickness(0, 2, 10, 2),
                    HorizontalAlignment = column == 0 ? HorizontalAlignment.Left : HorizontalAlignment.Right,
                    FontWeight = bold ? FontWeights.Bold : FontWeights.Normal };
                Grid.SetRow(cell, row); Grid.SetColumn(cell, column); grid.Children.Add(cell);
            }
            void Line(string label, decimal oldValue, decimal newValue, bool bold = false)
            {
                grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                Cell(label, index, 0, bold);
                Cell(oldValue.ToString("N2", tr) + " ₺", index, 1, bold);
                Cell(valid ? newValue.ToString("N2", tr) + " ₺" : "—", index, 2, bold);
                index++;
            }
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            Cell("Kalem", index, 0, true); Cell("Eski tutar", index, 1, true); Cell("Yeni tutar", index, 2, true); index++;
            Line("Brüt tutar", previews.Sum(p => p.GrossAmount), previews.Sum(p => p.GrossAmount), true);
            foreach (var choice in PaymentAdjustmentItems.Options)
            {
                if (choice.Item == PaymentAdjustmentItem.NetAdjustment) continue;
                var oldValue = Current(group, choice.Item);
                Line(choice.Label, oldValue, oldValue + (!isNet && option.Item == choice.Item ? amount : 0m), option.Item == choice.Item);
            }
            var oldAdjustment = Current(group, PaymentAdjustmentItem.NetAdjustment);
            Line("Net düzeltmeler (kesinti yönü)", oldAdjustment, oldAdjustment - (isNet ? amount : 0m), isNet);
            var oldDeductions = previews.Sum(p => p.TotalDeductions);
            var oldNet = previews.Sum(p => p.NetPayable);
            var difference = isNet ? -amount : amount;
            Line("Toplam kesinti", oldDeductions, oldDeductions + difference, true);
            Line("Ele geçen", oldNet, oldNet - difference, true);
            summary.Children.Add(grid);
            hint.Text = isNet ? "Pozitif tutar net ödemeyi artırır." : "Pozitif tutar seçilen kesintiyi artırır, net ödemeyi azaltır.";
            if (!valid) { total.Text = "Tutarı kontrol edin."; return; }
            var net = previews.Sum(p => p.NetPayable) + (isNet ? amount : -amount);
            var updatedItem = isNet ? net : Current(group, option.Item) + amount;
            total.Text = "Seçilen kalemin yeni tutarı  " + updatedItem.ToString("N2", tr) + " ₺\nYeni ele geçen  " + net.ToString("N2", tr) + " ₺";
        }
        groupBox.SelectionChanged += (_, _) => Refresh();
        itemBox.SelectionChanged += (_, _) => Refresh();
        field.TextChanged += (_, _) => Refresh();
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 12, 0, 0) };
        var apply = new Button { Content = "Uygula", IsDefault = true, Padding = new Thickness(14, 5, 14, 5) };
        apply.Click += (_, _) =>
        {
            if (groupBox.SelectedItem is not PaymentAdjustmentGroup group || itemBox.SelectedItem is not PaymentAdjustmentOption option ||
                !TurkishMoneyInput.TryParseCents(field.Text.Trim(), out var amount))
            { error.Text = "Kalem ve en fazla iki ondalık basamaklı tutarı kontrol edin."; return; }
            if (option.Item != PaymentAdjustmentItem.NetAdjustment && Current(group, option.Item) + amount < 0)
            { error.Text = "Kesinti toplamı sıfırın altına inemez."; return; }
            SelectedGroup = group; SelectedItem = option.Item; Adjustment = amount; DialogResult = true;
        };
        buttons.Children.Add(apply);
        buttons.Children.Add(new Button { Content = "İptal", IsCancel = true, Padding = new Thickness(14, 5, 14, 5), Margin = new Thickness(8, 0, 0, 0) });
        panel.Children.Add(buttons); Refresh();
    }
}
