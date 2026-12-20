using System.Windows;
using System.Windows.Controls;

namespace OzelEgitimHakedis.Wpf;

internal sealed record RecordDeletionItem(string Key, string Label);

internal sealed class RecordDeletionWindow : Window
{
    public string[] SelectedKeys { get; private set; } = Array.Empty<string>();

    public RecordDeletionWindow(IReadOnlyList<RecordDeletionItem> items)
    {
        Title = "Silinecek kayıtları seç";
        Width = 640; Height = 480; MinHeight = 340;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        Background = NightTheme.Surface; Foreground = NightTheme.Text;
        var root = new DockPanel { Margin = new Thickness(18) };
        var top = new StackPanel();
        DockPanel.SetDock(top, Dock.Top); root.Children.Add(top);
        top.Children.Add(new TextBlock { Text = "Silinecek kayıtları seçin.", Margin = new Thickness(0,0,0,8) });
        var list = new ListBox { ItemsSource = items, DisplayMemberPath = nameof(RecordDeletionItem.Label),
            SelectionMode = SelectionMode.Multiple, Background = NightTheme.Surface, Foreground = NightTheme.Text };
        var tools = new WrapPanel { Margin = new Thickness(0,0,0,8) };
        var all = new Button { Content = "Tümünü seç", Padding = new Thickness(10,4,10,4), Margin = new Thickness(0,0,8,0) };
        var clear = new Button { Content = "Seçimi temizle", Padding = new Thickness(10,4,10,4) };
        all.Click += (_,_) => list.SelectAll(); clear.Click += (_,_) => list.UnselectAll();
        tools.Children.Add(all); tools.Children.Add(clear); top.Children.Add(tools);
        var footer = new WrapPanel { HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0,10,0,0) };
        var cancel = new Button { Content = "Vazgeç", IsCancel = true, Padding = new Thickness(12,6,12,6), Margin = new Thickness(0,0,8,0) };
        var next = new Button { Content = "Seçilenlerle devam et", IsEnabled = false, Padding = new Thickness(12,6,12,6) };
        list.SelectionChanged += (_,_) => next.IsEnabled = list.SelectedItems.Count > 0;
        next.Click += (_,_) => { SelectedKeys = list.SelectedItems.Cast<RecordDeletionItem>().Select(i => i.Key).ToArray(); DialogResult = true; };
        footer.Children.Add(cancel); footer.Children.Add(next);
        DockPanel.SetDock(footer, Dock.Bottom); root.Children.Add(footer); root.Children.Add(list); Content = root;
    }
}
