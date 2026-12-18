using System.Windows;
using System.Windows.Controls;
using OzelEgitimHakedis.Core.Models;
using static OzelEgitimHakedis.Wpf.WorkspaceModels;

namespace OzelEgitimHakedis.Wpf;

internal sealed class ContractChangeWindow : Window
{
    private readonly StackPanel _panel = new() { Margin = new Thickness(20) };
    private readonly TextBlock _error = new() { Foreground = System.Windows.Media.Brushes.DarkRed, TextWrapping = TextWrapping.Wrap };
    private readonly DatePicker _approval = new(), _effective = new();
    private readonly TextBox _number = new(), _days = new(), _price = new(), _amount = new();
    private readonly CheckBox _enabled = new() { Content = "Süre uzatımı var", Margin = new Thickness(0, 4, 0, 8) };
    private readonly ComboBox _routes = new() { DisplayMemberPath = "Name", Margin = new Thickness(0, 3, 0, 8) };
    private readonly ContractDraftData _contract;
    private readonly IReadOnlyList<WorkIncreaseRecord> _existing;
    private readonly bool _increase;
    public ContractTimeExtension? Extension { get; private set; }
    public WorkIncreaseRecord? Increase { get; private set; }

    public ContractChangeWindow(ContractDraftData contract, IReadOnlyList<RouteDraft>? routes,
        IReadOnlyList<WorkIncreaseRecord> existing)
    {
        _contract = contract; _existing = existing; _increase = routes is not null;
        Title = _increase ? "İş artışı" : "Süre uzatımı";
        Width = 460; SizeToContent = SizeToContent.Height; MaxHeight = SystemParameters.WorkArea.Height;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        Content = new ScrollViewer { Content = _panel, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        _panel.Children.Add(new TextBlock { Text = $"İKN {contract.TenderNumber}", FontWeight = FontWeights.Bold });
        if (_increase)
        {
            Label("Hat"); _routes.ItemsSource = routes; _panel.Children.Add(_routes);
            _routes.SelectionChanged += (_, _) => LoadIncrease();
        }
        else
        {
            _enabled.IsChecked = contract.TimeExtension is not null;
            _panel.Children.Add(_enabled);
        }
        Field("Makam onayı tarihi", _approval);
        Field("Makam onayı sayısı", _number);
        if (_increase)
        {
            Field("Yeni günlük bedel (TL)", _price);
            Field("Yıllık artış tutarı (TL)", _amount);
            Field("Uygulama başlangıç tarihi", _effective);
            _panel.Children.Add(new TextBlock { Text = "Ay ortasındaki artışlarda hakedişte Dönem içi değişiklik üzerinden günleri eski ve yeni bedel arasında bölün.", TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 4, 0, 8) });
            _routes.SelectedIndex = 0;
        }
        else
        {
            Field("Uzatım süresi (iş günü)", _days);
            Field("Uzatım dahil iş bitim tarihi", _effective);
            if (contract.TimeExtension is { } ext)
            {
                _approval.SelectedDate = ext.ApprovalDate.ToDateTime(TimeOnly.MinValue);
                _number.Text = ext.ApprovalNumber; _days.Text = ext.DurationDays.ToString();
                _effective.SelectedDate = ext.ExtendedEndDate?.ToDateTime(TimeOnly.MinValue);
            }
        }
        _panel.Children.Add(_error);
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        var save = new Button { Content = "Kaydet", IsDefault = true, Padding = new Thickness(14, 6, 14, 6) };
        save.Click += (_, _) => Save();
        buttons.Children.Add(save);
        buttons.Children.Add(new Button { Content = "İptal", IsCancel = true, Padding = new Thickness(14, 6, 14, 6), Margin = new Thickness(8, 0, 0, 0) });
        _panel.Children.Add(buttons);
    }

    private void LoadIncrease()
    {
        if (_routes.SelectedItem is not RouteDraft route) return;
        var last = _existing.Where(x => x.RouteNumber == route.RouteNumber &&
            x.ContractorTaxOrIdentityNumber == route.ContractorTaxOrIdentityNumber)
            .OrderByDescending(x => x.EffectiveDate).FirstOrDefault();
        _approval.SelectedDate = null; _number.Clear(); _effective.SelectedDate = null;
        _price.Text = TurkishMoneyInput.Format(last?.NewDailyPrice ?? route.DailyPrice);
        _amount.Clear();
    }

    private void Save()
    {
        if (!_increase && _enabled.IsChecked != true) { Extension = null; DialogResult = true; return; }
        if (_approval.SelectedDate is not DateTime approval || string.IsNullOrWhiteSpace(_number.Text) ||
            _effective.SelectedDate is not DateTime effective)
        { _error.Text = "Onay tarihi, sayısı ve bitiş veya uygulama tarihi gereklidir."; return; }
        var approvalDate = DateOnly.FromDateTime(approval);
        var effectiveDate = DateOnly.FromDateTime(effective);
        if (_increase)
        {
            if (_routes.SelectedItem is not RouteDraft route ||
                !TurkishMoneyInput.TryParseCalculationAmount(_price.Text, out var price) || price < 0 ||
                !TurkishMoneyInput.TryParseCents(_amount.Text, out var amount) || amount < 0)
            { _error.Text = "Hat, günlük bedel ve yıllık artış tutarını kontrol edin."; return; }
            if (_existing.Any(x => x.RouteNumber == route.RouteNumber && x.ContractorTaxOrIdentityNumber == route.ContractorTaxOrIdentityNumber &&
                x.ApprovalDate == approvalDate && x.ApprovalNumber == _number.Text.Trim()))
            { _error.Text = "Bu hat için aynı onay zaten kayıtlı."; return; }
            Increase = new(Guid.NewGuid(), _contract.ProgramType, _contract.TenderNumber, _contract.ContractNumber,
                route.ContractorTaxOrIdentityNumber, route.RouteNumber, route.Name, approvalDate, _number.Text.Trim(),
                price, amount, effectiveDate, DateTime.Now);
        }
        else
        {
            if (!int.TryParse(_days.Text, out var days) || days <= 0 || effectiveDate <= _contract.EndDate)
            { _error.Text = "Pozitif iş günü ve sözleşme bitişinden sonraki tarihi girin."; return; }
            Extension = new(approvalDate, _number.Text.Trim(), days, effectiveDate);
        }
        DialogResult = true;
    }

    private void Label(string label) => _panel.Children.Add(new TextBlock { Text = label, Margin = new Thickness(0, 6, 0, 2) });
    private void Field(string label, Control control)
    {
        Label(label); control.Margin = new Thickness(0, 0, 0, 5); _panel.Children.Add(control);
    }
}
