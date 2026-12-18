using System.Windows;
using System.Windows.Controls;
using OzelEgitimHakedis.Core.Models;

namespace OzelEgitimHakedis.Wpf;

internal sealed record TenderDeletionTarget(string TenderNumber, TransportationProgramType ProgramType)
{
    public string DisplayText => $"{TenderNumber} · {(ProgramType == TransportationProgramType.BasicOrSecondary ? "Temel Eğitim/Ortaöğretim" : "Özel Eğitim")}";
}

internal sealed class TenderDeletionWindow : Window
{
    public TenderDeletionTarget? SelectedTarget { get; private set; }

    public TenderDeletionWindow(IEnumerable<TenderDeletionTarget> targets)
    {
        Title = "Silinecek ihaleyi seçin";
        Width = 500; SizeToContent = SizeToContent.Height;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        Background = NightTheme.Surface; Foreground = NightTheme.Text;
        var panel = new StackPanel { Margin = new Thickness(20) };
        Content = panel;
        panel.Children.Add(new TextBlock { Text = "İhale ve eğitim türü", FontWeight = FontWeights.Bold });
        var choices = new ComboBox { ItemsSource = targets.OrderBy(t => t.TenderNumber).ThenBy(t => t.ProgramType).ToArray(),
            DisplayMemberPath = nameof(TenderDeletionTarget.DisplayText), Margin = new Thickness(0, 8, 0, 12), MinHeight = 32 };
        panel.Children.Add(choices);
        panel.Children.Add(new TextBlock { Text = "Yalnızca seçilen ihalenin hesaplanmış hakediş satırları silinir. Diğer kayıtlar ve arşivler korunur.",
            TextWrapping = TextWrapping.Wrap });
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 14, 0, 0) };
        var next = new Button { Content = "Devam", IsEnabled = false, Padding = new Thickness(14, 6, 14, 6) };
        choices.SelectionChanged += (_, _) => next.IsEnabled = choices.SelectedItem is TenderDeletionTarget;
        next.Click += (_, _) => { SelectedTarget = choices.SelectedItem as TenderDeletionTarget; if (SelectedTarget is not null) DialogResult = true; };
        buttons.Children.Add(next);
        buttons.Children.Add(new Button { Content = "İptal", IsCancel = true, Padding = new Thickness(14, 6, 14, 6), Margin = new Thickness(8, 0, 0, 0) });
        panel.Children.Add(buttons);
    }
}
