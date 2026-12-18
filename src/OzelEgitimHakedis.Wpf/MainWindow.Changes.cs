using System.Windows;
using System.Windows.Controls;

namespace OzelEgitimHakedis.Wpf;

public partial class MainWindow
{
    private void OpenTimeExtension_Click(object sender, RoutedEventArgs e) => Workspace.OpenContractChange(false);
    private void OpenWorkIncrease_Click(object sender, RoutedEventArgs e) => Workspace.OpenContractChange(true);
    private void TotalPaymentAdjustment_Click(object sender, RoutedEventArgs e) => Workspace.TotalPaymentAdjustment_Click();
    private void PaymentAdjustment_Click(object sender, RoutedEventArgs e) => Workspace.PaymentAdjustment_Click(sender, e);
    private void HistorySelection_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (HistoryEditButton is null || HistoryCalculationButton is null || HistoryFolderButton is null) return;
        var multiple = HistoryItemsControl.SelectedItems.Count > 1;
        foreach (var button in new[] { HistoryEditButton, HistoryCalculationButton, HistoryFolderButton })
        {
            if (multiple) button.IsEnabled = false;
            else button.ClearValue(IsEnabledProperty);
        }
    }
}
