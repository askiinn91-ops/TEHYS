using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using OzelEgitimHakedis.Core.Models;
using OzelEgitimHakedis.Core.Services;

namespace OzelEgitimHakedis.Wpf;

internal sealed class WorkIncreaseDaysWindow : Window
{
    private readonly ProgressPaymentInput _input;
    private readonly WorkIncreasePeriodPlan _plan;
    private readonly ProgressPaymentMonthOption _period;
    private readonly ProgressPaymentCalculationConstants _constants;
    private readonly List<TextBox> _days = new();
    private readonly TextBlock _error = new() { Foreground = Brushes.Orange, TextWrapping = TextWrapping.Wrap };
    private readonly TextBlock _summary = new() { Foreground = Brushes.LightSteelBlue, TextWrapping = TextWrapping.Wrap };
    private TextBox? _previousPrice;
    public decimal? EnteredPreviousPrice { get; private set; }
    public ProgressPaymentInput? ResultInput { get; private set; }

    public WorkIncreaseDaysWindow(ProgressPaymentInput input, WorkIncreasePeriodPlan plan,
        ProgressPaymentMonthOption period, string route, ProgressPaymentCalculationConstants? constants)
    {
        _input = input; _plan = plan; _period = period;
        _constants = constants ?? ProgressPaymentCalculationConstants.Defaults;
        Title = "İş artışı çalışma günleri";
        Width = 510; SizeToContent = SizeToContent.Height;
        MaxHeight = SystemParameters.WorkArea.Height;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        Background = new SolidColorBrush(Color.FromRgb(8, 35, 59)); Foreground = Brushes.White;
        var panel = new StackPanel { Margin = new Thickness(20) };
        Content = new ScrollViewer { Content = panel, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        panel.Children.Add(new TextBlock { Text = route, FontWeight = FontWeights.Bold, FontSize = 18, TextWrapping = TextWrapping.Wrap });
        panel.Children.Add(new TextBlock { Text = period.DisplayText, Margin = new Thickness(0, 4, 0, 8) });
        panel.Children.Add(new TextBlock
        {
            Text = "Her günlük bedel üzerinden fiilen çalışılan günleri girin. Bedeller iş artışı kaydından alınır.",
            TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 10)
        });
        var existing = input.ConfirmedWorkIncreaseKey == plan.Key ? input.TransportPeriods : null;
        var parts = existing is not null && existing.Select(p => p.DailyPrice).SequenceEqual(plan.Periods.Select(p => p.DailyPrice))
            ? existing : plan.Periods;
        if (input.ConfirmedWorkIncreaseKey == plan.Key && plan.Periods.Count == 1)
            parts = new[] { plan.Periods[0] with { WorkDays = input.WorkDays } };
        var tr = CultureInfo.GetCultureInfo("tr-TR");
        foreach (var part in parts)
        {
            if (plan.RequiresPreviousPrice && _days.Count == 0)
            {
                panel.Children.Add(new TextBlock
                {
                    Text = "Önceki günlük bedel kayıtlardan belirlenemedi. Lütfen önceki bedeli girin.",
                    Foreground = Brushes.Orange, TextWrapping = TextWrapping.Wrap
                });
                _previousPrice = new TextBox { Padding = new Thickness(5), Margin = new Thickness(0, 4, 0, 4) };
                _previousPrice.TextChanged += (_, _) => Refresh();
                panel.Children.Add(_previousPrice);
            }
            panel.Children.Add(new TextBlock
            {
                Text = $"{part.Description}  ·  {part.DailyPrice.ToString("0.####", tr)} TL/gün",
                Margin = new Thickness(0, 7, 0, 3)
            });
            var field = new TextBox { Text = part.WorkDays.ToString("0.####################", tr), Padding = new Thickness(5) };
            _days.Add(field); panel.Children.Add(field);
            field.TextChanged += (_, _) => Refresh();
        }
        panel.Children.Add(_summary); panel.Children.Add(_error);
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 10, 0, 0) };
        var apply = new Button { Content = "Uygula", IsDefault = true, Padding = new Thickness(14, 5, 14, 5) };
        apply.Click += (_, _) =>
        {
            try
            {
                var result = ReadInput();
                var error = ProgressPaymentMonthService.GetCalendarCapacityError(_period, result.WorkDays, result.GuideWorkDays);
                if (error is not null) { _error.Text = error; return; }
                _ = ProgressPaymentCalculator.Calculate(result, _constants);
                if (_previousPrice is not null &&
                    TurkishMoneyInput.TryParseCalculationAmount(_previousPrice.Text, out var previous))
                    EnteredPreviousPrice = previous;
                ResultInput = result; DialogResult = true;
            }
            catch (Exception ex) when (ex is ArgumentException or OverflowException) { _error.Text = ex.Message; }
        };
        buttons.Children.Add(apply);
        buttons.Children.Add(new Button { Content = "İptal", IsCancel = true, Padding = new Thickness(14, 5, 14, 5), Margin = new Thickness(8, 0, 0, 0) });
        panel.Children.Add(buttons); Refresh();
    }

    private ProgressPaymentInput ReadInput()
    {
        var parts = new List<PaymentRatePeriod>();
        decimal? previousPrice = null;
        if (_previousPrice is not null)
        {
            if (!TurkishMoneyInput.TryParseCalculationAmount(_previousPrice.Text, out var previous) || previous < 0)
                throw new ArgumentException("Önceki günlük bedeli sıfır veya pozitif olarak girin.");
            previousPrice = previous;
        }
        for (var i = 0; i < _days.Count; i++)
        {
            if (!TurkishMoneyInput.TryParseWorkDays(_days[i].Text.Trim(), out var days) || days < 0)
                throw new ArgumentException("Çalışma günlerini sıfır veya pozitif olarak girin.");
            var part = _plan.Periods[i];
            if (i == 0 && previousPrice.HasValue) part = part with { DailyPrice = previousPrice.Value };
            parts.Add(part with { WorkDays = days });
        }
        return PaymentRatePeriodService.Apply(_input, parts, null);
    }

    private void Refresh()
    {
        try
        {
            var input = ReadInput();
            var amount = PaymentRatePeriodService.ServiceAmount(input.TransportPeriods, input.WorkDays, input.DailyPrice);
            _summary.Text = $"Toplam {input.WorkDays} gün · Taşıma hizmeti {amount:N2} TL";
            _error.Text = "";
        }
        catch (Exception ex) when (ex is ArgumentException or OverflowException) { _summary.Text = ""; _error.Text = ex.Message; }
    }
}
