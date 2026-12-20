using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using OzelEgitimHakedis.Core.Models;
using static OzelEgitimHakedis.Wpf.WorkspaceModels;

namespace OzelEgitimHakedis.Wpf;

internal sealed class RouteServiceChangesWindow : Window
{
    private readonly RouteDraft _route;
    private readonly DateOnly _contractEnd;
    private readonly RouteServiceChangeKind _kind;
    private readonly List<RouteServiceChange> _changes;
    private readonly ComboBox _existing = new();
    private readonly DatePicker _effective = new(), _approval = new(), _end = new();
    private readonly TextBox _old = new(), _price = new(), _number = new(), _amount = new(), _days = new();
    private readonly TextBlock _error = new() { TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0,8,0,0) };
    private readonly Button _remove;
    private RouteServiceChange? _editing;
    private RouteServiceChangeKind _selectedKind;
    private bool _loading;
    public IReadOnlyList<RouteServiceChange>? Result { get; private set; }

    public RouteServiceChangesWindow(RouteDraft route, DateOnly contractEnd, RouteServiceChangeKind kind)
    {
        _route = route; _contractEnd = contractEnd; _kind = kind; _selectedKind = kind;
        _changes = (route.ServiceChanges ?? Array.Empty<RouteServiceChange>()).ToList();
        var increase = kind == RouteServiceChangeKind.WorkIncrease;
        Title = (increase ? "İş Artışı" : "Süre Uzatımı") + $" — Hat {route.RouteNumber}";
        Width = 510; SizeToContent = SizeToContent.Height; MaxHeight = Math.Max(360, SystemParameters.WorkArea.Height - 48);
        WindowStartupLocation = WindowStartupLocation.CenterOwner; ResizeMode = ResizeMode.NoResize;
        Background = NightTheme.Surface; Foreground = NightTheme.Text;
        var panel = new StackPanel { Margin = new Thickness(20) };
        panel.Children.Add(new TextBlock { Text = $"Hat {route.RouteNumber} — {route.Name}", FontSize = 16,
            Foreground = NightTheme.Text, TextWrapping = TextWrapping.Wrap });
        void Field(string label, Control control)
        {
            panel.Children.Add(new TextBlock { Text = label, Foreground = NightTheme.Text, Margin = new Thickness(0,10,0,4) });
            if (control is TextBox box)
            {
                box.Style = (Style)Application.Current.FindResource("FieldTextBox");
                box.Foreground = NightTheme.Text; box.CaretBrush = System.Windows.Media.Brushes.White;
            }
            if (control is DatePicker date)
            {
                date.Style = (Style)Application.Current.FindResource("FieldDatePicker");
                date.Foreground = NightTheme.Text;
            }
            panel.Children.Add(control);
        }
        Field(increase ? "Yeni Kayıt / Kayıt türü" : "Kayıt", _existing);
        _existing.Style = (Style)Application.Current.FindResource("FieldComboBox");
        if (increase)
        {
            _old.IsReadOnly = true; Field("Artışa esas eski günlük bedel", _old);
            Field("Yeni günlük bedel", _price);
            Field("İş artışı geçerlilik tarihi", _effective);
        }
        Field("Makam onay tarihi", _approval); Field("Makam onay sayısı", _number);
        if (increase) Field("İş artışı toplam bedeli", _amount);
        else { Field("Uzatıma esas iş günü", _days); Field("Süre uzatımı bitiş tarihi", _end); }
        _error.Foreground = System.Windows.Media.Brushes.OrangeRed; panel.Children.Add(_error);
        var buttons = new WrapPanel { HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0,12,0,0) };
        Button Action(string label, Action action)
        {
            var button = new Button { Content = label, Padding = new Thickness(12,5,12,5), Margin = new Thickness(6,0,0,0) };
            button.Click += (_,_) => action(); buttons.Children.Add(button); return button;
        }
        _remove = Action("Kaydı kaldır", Remove);
        Action("Vazgeç", Close); Action("Kaydet", Save);
        panel.Children.Add(buttons);
        Content = new ScrollViewer { Content = panel, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        _existing.SelectionChanged += (_,_) => LoadSelection();
        _effective.SelectedDateChanged += (_,_) => RefreshOldPrice();
        RefreshChoices(null);
    }

    private static string Money(decimal value) => value.ToString("0.####", CultureInfo.GetCultureInfo("tr-TR"));
    private void RefreshChoices(RouteServiceChange? selected)
    {
        _loading = true;
        var entries = Choices();
        _existing.Items.Clear();
        _existing.Items.Add(_kind == RouteServiceChangeKind.WorkIncrease ? "Yeni Kayıt — Taşımaya Esas Artış" : "Yeni Kayıt — Süre Uzatımı");
        if (_kind == RouteServiceChangeKind.WorkIncrease && _route.ProgramType == TransportationProgramType.SpecialEducation)
            _existing.Items.Add("Yeni Kayıt — Rehber Personel Artış");
        var newCount = _existing.Items.Count;
        foreach (var c in entries) _existing.Items.Add($"{KindLabel(c.Kind)} · {c.StartDate:dd.MM.yyyy} · {c.ApprovalNumber}");
        _existing.SelectedIndex = selected is null ? 0 : Array.IndexOf(entries, selected) + newCount;
        _loading = false; LoadSelection();
    }
    private RouteServiceChange[] Choices() => _changes.Where(c => _kind == RouteServiceChangeKind.WorkIncrease
        ? c.Kind is RouteServiceChangeKind.WorkIncrease or RouteServiceChangeKind.GuideWorkIncrease
        : c.Kind == _kind).OrderBy(c => c.StartDate).ThenBy(c => c.Kind).ToArray();
    private static string KindLabel(RouteServiceChangeKind kind) => kind switch
    {
        RouteServiceChangeKind.GuideWorkIncrease => "Rehber Personel Artış",
        RouteServiceChangeKind.WorkIncrease => "Taşımaya Esas Artış",
        _ => "Süre Uzatımı"
    };
    private decimal PreviousPrice(DateOnly date, bool guide)
    {
        var prior = _changes.Where(c => c != _editing && c.StartDate < date && (!c.EndDate.HasValue || c.EndDate >= date) &&
                (c.Kind == RouteServiceChangeKind.TimeExtension || (guide
                    ? c.Kind == RouteServiceChangeKind.GuideWorkIncrease || (c.Kind == RouteServiceChangeKind.WorkIncrease && !c.SeparatePriceType)
                    : c.Kind == RouteServiceChangeKind.WorkIncrease)))
            .OrderBy(c => c.StartDate).LastOrDefault();
        return guide ? prior?.GuideDailyPrice ?? _route.GuideDailyPrice : prior?.TransportDailyPrice ?? _route.DailyPrice;
    }
    private void RefreshOldPrice()
    {
        var date = _effective.SelectedDate.HasValue ? DateOnly.FromDateTime(_effective.SelectedDate.Value) : DateOnly.MaxValue;
        _old.Text = Money(PreviousPrice(date, _selectedKind == RouteServiceChangeKind.GuideWorkIncrease));
    }
    private void LoadSelection()
    {
        if (_loading) return;
        var entries = Choices();
        var newCount = _kind == RouteServiceChangeKind.WorkIncrease && _route.ProgramType == TransportationProgramType.SpecialEducation ? 2 : 1;
        _editing = _existing.SelectedIndex >= newCount ? entries[_existing.SelectedIndex - newCount] : null;
        _selectedKind = _editing?.Kind ?? (_kind == RouteServiceChangeKind.WorkIncrease && newCount == 2 && _existing.SelectedIndex == 1
            ? RouteServiceChangeKind.GuideWorkIncrease : _kind);
        _remove.IsEnabled = _editing is not null; _error.Text = "";
        _effective.SelectedDate = _editing?.StartDate.ToDateTime(TimeOnly.MinValue);
        _approval.SelectedDate = _editing?.ApprovalDate?.ToDateTime(TimeOnly.MinValue);
        _end.SelectedDate = _editing?.EndDate?.ToDateTime(TimeOnly.MinValue);
        _number.Text = _editing?.ApprovalNumber ?? "";
        _amount.Text = Money(_editing?.AdditionalAmount ?? 0);
        _days.Text = _editing?.ApprovedWorkDays is decimal d ? Money(d) : "";
        RefreshOldPrice();
        _price.Text = Money(_editing is not null
            ? _selectedKind == RouteServiceChangeKind.GuideWorkIncrease ? _editing.GuideDailyPrice : _editing.TransportDailyPrice
            : PreviousPrice(DateOnly.MaxValue, _selectedKind == RouteServiceChangeKind.GuideWorkIncrease));
    }
    private void Remove()
    {
        if (_editing is null) return;
        if (NightMessageBox.Show(this, "Bu artış veya uzatım kaydı kaldırılsın mı?", "Kaydı kaldır",
            MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
        _changes.Remove(_editing); Result = _changes.OrderBy(c => c.StartDate).ToArray(); DialogResult = true;
    }
    private void Save()
    {
        if (!_approval.SelectedDate.HasValue || string.IsNullOrWhiteSpace(_number.Text))
        { _error.Text = "Makam onay tarihini ve sayısını girin."; return; }
        var approval = DateOnly.FromDateTime(_approval.SelectedDate.Value);
        DateOnly start; DateOnly? end = null; decimal price, guide, amount = 0; decimal? days = null;
        if (_kind == RouteServiceChangeKind.WorkIncrease)
        {
            if (!_effective.SelectedDate.HasValue || !TurkishMoneyInput.TryParseCalculationAmount(_price.Text, out price) || price < 0 ||
                !TurkishMoneyInput.TryParseCalculationAmount(_amount.Text, out amount) || amount <= 0)
            { _error.Text = "Geçerlilik tarihini, yeni bedeli ve artış toplamını kontrol edin."; return; }
            start = DateOnly.FromDateTime(_effective.SelectedDate.Value);
            end = _editing?.EndDate; guide = _editing?.GuideDailyPrice ?? PreviousPrice(start, true);
            if (_selectedKind == RouteServiceChangeKind.GuideWorkIncrease)
            {
                guide = price;
                price = _editing?.TransportDailyPrice ?? PreviousPrice(start, false);
            }
            else if (_editing is null || _editing.SeparatePriceType) guide = PreviousPrice(start, true);
        }
        else
        {
            var lastEnd = _changes.Where(c => c != _editing && c.Kind == RouteServiceChangeKind.TimeExtension && c.EndDate.HasValue)
                .Select(c => c.EndDate!.Value).Append(_contractEnd).Max();
            start = _editing?.StartDate ?? lastEnd.AddDays(1);
            if (!_end.SelectedDate.HasValue || !TurkishMoneyInput.TryParseWorkDays(_days.Text, out var d) || d <= 0)
            { _error.Text = "Uzatım iş gününü ve bitiş tarihini girin."; return; }
            end = DateOnly.FromDateTime(_end.SelectedDate.Value);
            if (end < start || d > end.Value.DayNumber - start.DayNumber + 1)
            { _error.Text = "Uzatım süresi tarih aralığını aşamaz."; return; }
            days = d; price = _editing?.TransportDailyPrice ?? PreviousPrice(start, false);
            guide = _editing?.GuideDailyPrice ?? PreviousPrice(start, true);
        }
        if (_changes.Any(c => c != _editing && c.StartDate == start &&
            (c.Kind == _selectedKind || c.Kind == RouteServiceChangeKind.TimeExtension || _selectedKind == RouteServiceChangeKind.TimeExtension)))
        { _error.Text = "Bu başlangıç tarihinde başka bir kayıt var."; return; }
        var change = new RouteServiceChange(_selectedKind, start, end, price, guide, _editing?.PriceDifference ?? 0,
            _editing?.GuidePriceDifference ?? 0, approval, _number.Text.Trim(), amount, days,
            _editing?.SeparatePriceType ?? true);
        if (_editing is not null) _changes.Remove(_editing);
        _changes.Add(change);
        Result = _changes.OrderBy(c => c.StartDate).ToArray(); DialogResult = true;
    }
}
