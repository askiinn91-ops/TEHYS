using System.Windows;
using System.Windows.Controls;
using OzelEgitimHakedis.Core.Models;

namespace OzelEgitimHakedis.Wpf;

internal sealed class ContractChangeSelectionWindow : Window
{
    public ContractDraftData? SelectedContract { get; private set; }

    public ContractChangeSelectionWindow(IEnumerable<ContractDraftData> contracts, bool increase)
    {
        Title = increase ? "İş artışı için ihale seçin" : "Süre uzatımı için ihale seçin";
        Width = 460; Height = 210; WindowStartupLocation = WindowStartupLocation.CenterOwner;
        var panel = new StackPanel { Margin = new Thickness(20) };
        Content = panel;
        panel.Children.Add(new TextBlock { Text = "İhale ve taşıma programı", FontWeight = FontWeights.SemiBold });
        var choices = new ComboBox
        {
            ItemsSource = contracts.OrderBy(x => x.TenderNumber).ThenBy(x => x.ProgramType).ToArray(),
            DisplayMemberPath = nameof(ContractDraftData.DisplayText),
            Margin = new Thickness(0, 8, 0, 14), MinHeight = 32
        };
        panel.Children.Add(choices);
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        var next = new Button { Content = "Devam", IsEnabled = false, IsDefault = true, Padding = new Thickness(14, 6, 14, 6) };
        choices.SelectionChanged += (_, _) => next.IsEnabled = choices.SelectedItem is ContractDraftData;
        next.Click += (_, _) => { SelectedContract = choices.SelectedItem as ContractDraftData; DialogResult = SelectedContract is not null; };
        buttons.Children.Add(next);
        buttons.Children.Add(new Button { Content = "İptal", IsCancel = true, Padding = new Thickness(14, 6, 14, 6), Margin = new Thickness(8, 0, 0, 0) });
        panel.Children.Add(buttons);
    }
}
