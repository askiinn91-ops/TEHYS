using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using OzelEgitimHakedis.Core.Models;
using OzelEgitimHakedis.Core.Services;

namespace OzelEgitimHakedis.Wpf;

internal sealed class WorkIncreasePaymentWindow : Window
{
    private readonly ProgressPaymentInput _input;
    private readonly ProgressPaymentMonthOption _period;
    private readonly ProgressPaymentCalculationConstants _constants;
    private readonly DatePicker _date = new();
    private readonly TextBox _oldPrice = new(), _newPrice = new(), _oldDays = new(), _newDays = new(), _difference = new();
    private readonly TextBlock _error = new() { Foreground = System.Windows.Media.Brushes.OrangeRed, TextWrapping = TextWrapping.Wrap };
    public ProgressPaymentInput? Result { get; private set; }

    public WorkIncreasePaymentWindow(string route, ProgressPaymentInput input, ProgressPaymentMonthOption period,
        RouteServiceChange change, decimal oldPrice, ProgressPaymentCalculationConstants? constants)
    {
        _input = input; _period = period; _constants = constants ?? ProgressPaymentCalculationConstants.Defaults;
        Title = "Hakedişe Esas İş Artışı Bilgisi"; Width = 510; SizeToContent = SizeToContent.Height;
        MaxHeight = Math.Max(360, SystemParameters.WorkArea.Height - 48);
        WindowStartupLocation = WindowStartupLocation.CenterOwner; ResizeMode = ResizeMode.NoResize;
        Background = NightTheme.Surface; Foreground = NightTheme.Text;
        var panel = new StackPanel { Margin = new Thickness(20) };
        panel.Children.Add(new TextBlock { Text = route + " · " + period.DisplayText, FontSize = 15, TextWrapping = TextWrapping.Wrap });
        void Field(string label, Control control)
        {
            panel.Children.Add(new TextBlock { Text = label, Foreground = NightTheme.Text, Margin = new Thickness(0,9,0,3) });
            if (control is TextBox box)
            {
                box.Style = (Style)Application.Current.FindResource("FieldTextBox");
                box.Foreground = NightTheme.Text; box.CaretBrush = System.Windows.Media.Brushes.White;
            }
            if (control is DatePicker date) date.Style = (Style)Application.Current.FindResource("FieldDatePicker");
            panel.Children.Add(control);
        }
        Field("İş artışı geçerlilik tarihi", _date);
        Field("Eski günlük bedel", _oldPrice); Field("Eski bedel üzerinden iş günü", _oldDays);
        Field("Yeni günlük bedel", _newPrice); Field("Yeni bedel üzerinden iş günü", _newDays);
        Field("Yeni fiyat farkı (KDV hariç)", _difference);
        string M(decimal value) => value.ToString("0.####", CultureInfo.GetCultureInfo("tr-TR"));
        var parts = input.TransportPeriods;
        var oldDays = parts is { Count: > 1 } ? parts.Take(parts.Count - 1).Sum(p => p.WorkDays) : 0m;
        var effective = change.StartDate;
        if (parts is { Count: > 1 } && parts[^1].Description.StartsWith("Artış ", StringComparison.Ordinal) &&
            DateOnly.TryParseExact(parts[^1].Description[6..], "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var savedDate))
            effective = savedDate;
        _date.SelectedDate = effective.ToDateTime(TimeOnly.MinValue);
        _oldPrice.Text = M(oldPrice); _newPrice.Text = M(input.DailyPrice);
        _oldDays.Text = M(oldDays); _newDays.Text = M(input.WorkDays - oldDays);
        _difference.Text = M(input.PriceDifference);
        panel.Children.Add(_error);
        var actions = new WrapPanel { HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0,12,0,0) };
        actions.Children.Add(new Button { Content = "Vazgeç", IsCancel = true, Padding = new Thickness(12,5,12,5) });
        var apply = new Button { Content = "Uygula", Padding = new Thickness(12,5,12,5), Margin = new Thickness(8,0,0,0) };
        apply.Click += (_,_) => Apply(); actions.Children.Add(apply); panel.Children.Add(actions);
        Content = new ScrollViewer { Content = panel, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
    }

    private void Apply()
    {
        bool Read(TextBox box, out decimal value) => TurkishMoneyInput.TryParseCalculationAmount(box.Text, out value);
        if (!_date.SelectedDate.HasValue || !Read(_oldPrice,out var oldPrice) || !Read(_newPrice,out var newPrice) ||
            !TurkishMoneyInput.TryParseWorkDays(_oldDays.Text,out var oldDays) ||
            !TurkishMoneyInput.TryParseWorkDays(_newDays.Text,out var newDays) || !Read(_difference,out var difference) ||
            oldPrice < 0 || newPrice < 0 || oldDays < 0 || newDays < 0)
        { _error.Text = "Tarih, günlük bedel ve iş günü değerlerini kontrol edin."; return; }
        var date = DateOnly.FromDateTime(_date.SelectedDate.Value);
        if (date > _period.EndDate) { _error.Text = "Geçerlilik tarihi seçilen dönemden sonra olamaz."; return; }
        try
        {
            var transport = new[] { new PaymentRatePeriod(oldDays,oldPrice,0,"Eski bedel"),
                new PaymentRatePeriod(newDays,newPrice,difference,$"Artış {date:dd.MM.yyyy}") };
            var guide = _input.ProgramType == TransportationProgramType.SpecialEducation
                ? _input.GuidePeriods ?? new[] { new PaymentRatePeriod(_input.GuideWorkDays,_input.GuideDailyPrice,_input.GuidePriceDifference) }
                : null;
            var result = PaymentRatePeriodService.Apply(_input,transport,guide);
            var error = ProgressPaymentMonthService.GetCalendarCapacityError(_period,result.WorkDays,result.GuideWorkDays);
            if (error is not null) { _error.Text = error; return; }
            _ = ProgressPaymentCalculator.Calculate(result,_constants);
            Result = result; DialogResult = true;
        }
        catch (Exception ex) when (ex is ArgumentException or OverflowException) { _error.Text = ex.Message; }
    }
}
