using System.Windows;
using System.Windows.Controls;
using OzelEgitimHakedis.Core.Models;
using static OzelEgitimHakedis.Wpf.WorkspaceModels;

namespace OzelEgitimHakedis.Wpf;

internal sealed class ContractChangePage : UserControl
{
    private readonly bool _increase;
    private readonly List<ContractDraftData> _contracts;
    private readonly Func<ContractDraftData, RouteDraft[]> _getRoutes;
    private readonly IReadOnlyList<WorkIncreaseRecord> _existing;
    private readonly Func<ContractDraftData, WorkIncreaseRecord?, ContractTimeExtension?, bool> _save;
    private readonly StackPanel _fields = new();
    private readonly StackPanel _body = new() { MaxWidth = 760, HorizontalAlignment = HorizontalAlignment.Left };
    private readonly ComboBox _contract = new(), _route = new();
    private readonly DatePicker _approval = new(), _effective = new();
    private readonly TextBox _number = new(), _days = new(), _price = new(), _amount = new();
    private readonly CheckBox _enabled = new() { Content = "Süre uzatımı var", Margin = new Thickness(0, 8, 0, 8) };
    private readonly TextBlock _status = new() { TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 12, 0, 0) };
    private readonly Button _saveButton = new() { Content = "Kaydet", Padding = new Thickness(20, 8, 20, 8), HorizontalAlignment = HorizontalAlignment.Left };

    internal ContractChangePage(bool increase, IEnumerable<ContractDraftData> contracts,
        Func<ContractDraftData, RouteDraft[]> getRoutes, IReadOnlyList<WorkIncreaseRecord> existing,
        Func<ContractDraftData, WorkIncreaseRecord?, ContractTimeExtension?, bool> save)
    {
        _increase = increase;
        _contracts = contracts.OrderBy(x => x.TenderNumber).ThenBy(x => x.ProgramType).ToList();
        _getRoutes = getRoutes;
        _existing = existing;
        _save = save;

        Content = new ScrollViewer
        {
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            Padding = new Thickness(0, 0, 8, 0),
            Content = _body
        };
        var title = new TextBlock { Text = increase ? "İŞ ARTIŞI" : "SÜRE UZATIMI" };
        title.SetResourceReference(StyleProperty, "PageTitle");
        _body.Children.Add(title);
        var subtitle = new TextBlock { Text = increase ? "İhale ve hat için iş artışı bilgilerini girin." : "İhale için süre uzatımı bilgilerini girin." };
        subtitle.SetResourceReference(StyleProperty, "PageSubtitle");
        _body.Children.Add(subtitle);
        var card = new Border { Padding = new Thickness(18), Child = _fields };
        card.SetResourceReference(StyleProperty, "PaymentWorkspaceCard");
        _body.Children.Add(card);

        _contract.DisplayMemberPath = nameof(ContractDraftData.DisplayText);
        _contract.SetResourceReference(StyleProperty, "FieldComboBox");
        _contract.ItemsSource = _contracts;
        Field(_fields, "İhale ve taşıma programı", _contract);

        var details = new StackPanel();
        _fields.Children.Add(details);
        if (increase)
        {
            _route.DisplayMemberPath = nameof(RouteDraft.Name);
            _route.SetResourceReference(StyleProperty, "FieldComboBox");
            Field(details, "Hat", _route);
        }
        else
        {
            details.Children.Add(_enabled);
        }

        StyleField(_approval, "FieldDatePicker");
        StyleField(_effective, "FieldDatePicker");
        StyleField(_number, "FieldTextBox");
        Field(details, "Makam onayı tarihi", _approval);
        Field(details, "Makam onayı sayısı", _number);
        if (increase)
        {
            StyleField(_price, "FieldTextBox");
            StyleField(_amount, "FieldTextBox");
            Field(details, "Yeni günlük bedel (TL)", _price);
            Field(details, "Yıllık artış tutarı (TL)", _amount);
            Field(details, "Uygulama başlangıç tarihi", _effective);
        }
        else
        {
            StyleField(_days, "FieldTextBox");
            Field(details, "Uzatım süresi (iş günü)", _days);
            Field(details, "Uzatım dahil iş bitim tarihi", _effective);
            _enabled.Checked += (_, _) => SetExtensionEnabled(true);
            _enabled.Unchecked += (_, _) => SetExtensionEnabled(false);
        }

        _contract.Name = "ContractChoice";
        _route.Name = "RouteChoice";
        _approval.Name = "ApprovalDate";
        _effective.Name = "EffectiveDate";
        _number.Name = "ApprovalNumber";
        _days.Name = "DurationDays";
        _price.Name = "DailyPrice";
        _amount.Name = "AnnualAmount";
        _enabled.Name = "ExtensionEnabled";
        _saveButton.Name = "SaveChange";
        _enabled.SetResourceReference(StyleProperty, "PremiumCheckBox");
        _saveButton.SetResourceReference(StyleProperty, "ModernButton");
        _saveButton.Click += (_, _) => Save();
        _fields.Children.Add(_saveButton);
        _fields.Children.Add(_status);
        _route.SelectionChanged += (_, _) => LoadRoute();
        _contract.SelectionChanged += (_, _) => LoadContract();
        if (_contracts.Count > 0) _contract.SelectedIndex = 0;
        else
        {
            _saveButton.IsEnabled = false;
            _status.Text = "Önce bir ihale kaydı oluşturun.";
        }
    }

    private static void StyleField(Control control, string style) => control.SetResourceReference(StyleProperty, style);
    private static void Field(Panel panel, string label, Control control)
    {
        var caption = new TextBlock { Text = label, Margin = new Thickness(0, 8, 0, 4) };
        caption.SetResourceReference(StyleProperty, "FieldLabel");
        panel.Children.Add(caption);
        control.Margin = new Thickness(0, 0, 0, 8);
        panel.Children.Add(control);
    }

    private void SetExtensionEnabled(bool enabled)
    {
        _approval.IsEnabled = _number.IsEnabled = _days.IsEnabled = _effective.IsEnabled = enabled;
    }

    private void LoadContract()
    {
        _status.Text = "";
        _approval.SelectedDate = _effective.SelectedDate = null;
        _number.Clear();
        _days.Clear();
        if (_contract.SelectedItem is not ContractDraftData contract) return;
        if (_increase)
        {
            var routes = _getRoutes(contract);
            _route.ItemsSource = routes;
            _route.SelectedIndex = routes.Length > 0 ? 0 : -1;
            _saveButton.IsEnabled = routes.Length > 0;
            if (routes.Length == 0) _status.Text = "Bu ihaleye bağlı hat bulunamadı.";
        }
        else
        {
            _enabled.IsChecked = contract.TimeExtension is not null;
            SetExtensionEnabled(_enabled.IsChecked == true);
            if (contract.TimeExtension is { } ext)
            {
                _approval.SelectedDate = ext.ApprovalDate.ToDateTime(TimeOnly.MinValue);
                _number.Text = ext.ApprovalNumber;
                _days.Text = ext.DurationDays.ToString();
                _effective.SelectedDate = ext.ExtendedEndDate?.ToDateTime(TimeOnly.MinValue);
            }
            _saveButton.IsEnabled = true;
        }
    }

    private void LoadRoute()
    {
        if (_route.SelectedItem is not RouteDraft route) return;
        if (_contract.SelectedItem is not ContractDraftData contract) return;
        var last = _existing.Where(x => x.ProgramType == contract.ProgramType &&
            x.TenderNumber == contract.TenderNumber && x.ContractNumber == contract.ContractNumber &&
            x.RouteNumber == route.RouteNumber &&
            x.ContractorTaxOrIdentityNumber == route.ContractorTaxOrIdentityNumber)
            .OrderByDescending(x => x.EffectiveDate).FirstOrDefault();
        _approval.SelectedDate = _effective.SelectedDate = null;
        _number.Clear();
        _price.Text = TurkishMoneyInput.Format(last?.NewDailyPrice ?? route.DailyPrice);
        _amount.Clear();
        _status.Text = "";
    }

    private void Save()
    {
        if (_contract.SelectedItem is not ContractDraftData contract) return;
        WorkIncreaseRecord? increase = null;
        ContractTimeExtension? extension = null;
        if (_increase || _enabled.IsChecked == true)
        {
            if (_approval.SelectedDate is not DateTime approval || string.IsNullOrWhiteSpace(_number.Text) ||
                _effective.SelectedDate is not DateTime effective)
            {
                _status.Text = "Onay tarihi, sayısı ve bitiş veya uygulama tarihi gereklidir.";
                return;
            }
            var approvalDate = DateOnly.FromDateTime(approval);
            var effectiveDate = DateOnly.FromDateTime(effective);
            if (_increase)
            {
                if (_route.SelectedItem is not RouteDraft route ||
                    !TurkishMoneyInput.TryParseCalculationAmount(_price.Text, out var price) || price < 0 ||
                    !TurkishMoneyInput.TryParseCents(_amount.Text, out var amount) || amount < 0)
                {
                    _status.Text = "Hat, günlük bedel ve yıllık artış tutarını kontrol edin.";
                    return;
                }
                if (_existing.Any(x => x.ProgramType == contract.ProgramType &&
                    x.TenderNumber == contract.TenderNumber && x.ContractNumber == contract.ContractNumber &&
                    x.RouteNumber == route.RouteNumber &&
                    x.ContractorTaxOrIdentityNumber == route.ContractorTaxOrIdentityNumber &&
                    x.ApprovalDate == approvalDate && x.ApprovalNumber == _number.Text.Trim()))
                {
                    _status.Text = "Bu hat için aynı onay zaten kayıtlı.";
                    return;
                }
                increase = new(Guid.NewGuid(), contract.ProgramType, contract.TenderNumber, contract.ContractNumber,
                    route.ContractorTaxOrIdentityNumber, route.RouteNumber, route.Name, approvalDate, _number.Text.Trim(),
                    price, amount, effectiveDate, DateTime.Now);
            }
            else
            {
                if (!int.TryParse(_days.Text, out var days) || days <= 0 || effectiveDate <= contract.EndDate)
                {
                    _status.Text = "Pozitif iş günü ve sözleşme bitişinden sonraki tarihi girin.";
                    return;
                }
                extension = new(approvalDate, _number.Text.Trim(), days, effectiveDate);
            }
        }
        if (!_save(contract, increase, extension))
        {
            _status.Text = "Kayıt yapılamadı. Veriler değiştirilmedi.";
            return;
        }
        if (_increase)
        {
            LoadRoute();
        }
        else
        {
            var updated = contract with { TimeExtension = extension };
            var index = _contracts.IndexOf(contract);
            _contracts[index] = updated;
            _contract.ItemsSource = null;
            _contract.ItemsSource = _contracts;
            _contract.SelectedIndex = index;
        }
        _status.Text = "Değişiklikler kaydedildi.";
    }
}
