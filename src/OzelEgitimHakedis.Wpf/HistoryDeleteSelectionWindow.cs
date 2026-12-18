using System.Windows;
using System.Windows.Controls;
using System.Globalization;
using OzelEgitimHakedis.Core.Models;

namespace OzelEgitimHakedis.Wpf;

internal partial class HistoryDeleteSelectionWindow : Window
{
    public IReadOnlyList<ProgressPaymentHistoryData> SelectedPayments { get; private set; } = Array.Empty<ProgressPaymentHistoryData>();
    private sealed record Entry(ProgressPaymentHistoryData Payment, string Label);

    public HistoryDeleteSelectionWindow(IEnumerable<ProgressPaymentHistoryData> payments)
    {
        InitializeComponent();
        var entries = payments.Select(p => new Entry(p,
            $"{p.PeriodDate?.ToString("MM.yyyy", CultureInfo.InvariantCulture) ?? "-"} · İKN {p.TenderNumber} · {p.RouteName ?? p.RouteNumber} · Hakediş {p.ProgressPaymentNumber?.ToString(CultureInfo.InvariantCulture) ?? "-"}")).ToArray();
        ItemsList.ItemsSource = entries;
        if (entries.Length == 1) ItemsList.SelectedIndex = 0;
    }

    private void ItemsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (AcceptButton is not null) AcceptButton.IsEnabled = ItemsList.SelectedItems.Count > 0;
    }
    private void SelectAll_Click(object sender, RoutedEventArgs e) => ItemsList.SelectAll();
    private void ClearSelection_Click(object sender, RoutedEventArgs e) => ItemsList.UnselectAll();
    private void Accept_Click(object sender, RoutedEventArgs e)
    {
        SelectedPayments = ItemsList.SelectedItems.Cast<Entry>().Select(x => x.Payment).ToArray();
        if (SelectedPayments.Count > 0) DialogResult = true;
    }
}
