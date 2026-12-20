using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace OzelEgitimHakedis.Wpf;

internal sealed record PeriodDeletionItem(string Key, DateOnly Period, string Label);

internal sealed class PeriodDeletionWindow : Window
{
    private readonly IReadOnlyList<PeriodDeletionItem> _items;
    private readonly ComboBox _month = new();
    private readonly ListBox _list = new() { SelectionMode = SelectionMode.Multiple, Background = NightTheme.Surface, Foreground = NightTheme.Text };
    private readonly Button _continue = new() { Content = "Silme için devam et", IsEnabled = false, Padding = new Thickness(12,6,12,6) };
    public string[] SelectedKeys { get; private set; } = Array.Empty<string>();

    public PeriodDeletionWindow(string title, IReadOnlyList<PeriodDeletionItem> items, DateOnly? selectedPeriod)
    {
        _items = items;
        Title = title; Width = 620; Height = 470; MinHeight = 340;
        WindowStartupLocation = WindowStartupLocation.CenterOwner; Background = NightTheme.Surface; Foreground = NightTheme.Text;
        var panel = new DockPanel { Margin = new Thickness(18) };
        var top = new StackPanel(); DockPanel.SetDock(top,Dock.Top); panel.Children.Add(top);
        top.Children.Add(new TextBlock { Text = "Dönemi seçin. Dönemin tüm kayıtları seçilir. İsterseniz seçimi daraltın.",
            TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0,0,0,8) });
        var tr = CultureInfo.GetCultureInfo("tr-TR");
        var months = items.Select(i => new DateOnly(i.Period.Year,i.Period.Month,1)).Distinct().OrderByDescending(d => d).ToArray();
        _month.ItemsSource = months.Select(d => new MonthChoice(d, tr.TextInfo.ToTitleCase(d.ToString("MMMM yyyy",tr)))).ToArray();
        _month.DisplayMemberPath = nameof(MonthChoice.Label);
        _month.Style = (Style)Application.Current.FindResource("FieldComboBox");
        top.Children.Add(_month);
        var selection = new WrapPanel { Margin = new Thickness(0,8,0,8) };
        Button Action(string label, Action action)
        {
            var b = new Button { Content = label, Padding = new Thickness(10,4,10,4), Margin = new Thickness(0,0,8,0) };
            b.Click += (_,_) => action(); return b;
        }
        selection.Children.Add(Action("Tümünü seç", () => _list.SelectAll()));
        selection.Children.Add(Action("Seçimi temizle", () => _list.UnselectAll())); top.Children.Add(selection);
        var footer = new WrapPanel { HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0,10,0,0) };
        footer.Children.Add(new Button { Content = "Vazgeç", IsCancel = true, Padding = new Thickness(12,6,12,6), Margin = new Thickness(0,0,8,0) });
        footer.Children.Add(_continue); DockPanel.SetDock(footer,Dock.Bottom); panel.Children.Add(footer);
        _list.DisplayMemberPath = nameof(PeriodDeletionItem.Label);
        _list.SelectionChanged += (_,_) => _continue.IsEnabled = _list.SelectedItems.Count > 0;
        _month.SelectionChanged += (_,_) =>
        {
            var month = (_month.SelectedItem as MonthChoice)?.Date;
            _list.ItemsSource = month.HasValue ? _items.Where(i => i.Period.Year == month.Value.Year && i.Period.Month == month.Value.Month).ToArray()
                : Array.Empty<PeriodDeletionItem>();
            _list.SelectAll();
        };
        _continue.Click += (_,_) => { SelectedKeys = _list.SelectedItems.Cast<PeriodDeletionItem>().Select(i => i.Key).ToArray(); DialogResult = true; };
        panel.Children.Add(_list); Content = panel;
        if (months.Length > 0)
        {
            var index = selectedPeriod.HasValue ? Array.FindIndex(months, d => d.Year == selectedPeriod.Value.Year && d.Month == selectedPeriod.Value.Month) : -1;
            _month.SelectedIndex = index < 0 ? 0 : index;
        }
    }
    private sealed record MonthChoice(DateOnly Date, string Label);
}
