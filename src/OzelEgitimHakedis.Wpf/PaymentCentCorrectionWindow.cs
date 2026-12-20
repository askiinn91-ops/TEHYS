using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using OzelEgitimHakedis.Core.Models;
using OzelEgitimHakedis.Core.Services;

namespace OzelEgitimHakedis.Wpf;

internal sealed class PaymentCentCorrectionWindow : Window
{
    private static readonly int[] Order = { 0,8,2,1,5,9,10,11,7,3,12,4,13,6 };
    private static readonly string[] Labels = { "Brüt tutar", "Gelir / Kurumlar Vergisi", "Damga Vergisi",
        "KDV Tevkifatı", "Sosyal Sigortalar Kurumu Kesintisi", "İdare Makinesi Kiraları", "Gecikme Cezası",
        "Avans Mahsubu", "Fiyat Farkı Teminat Kesintisi", "Vergi Borcu", "İcra Borcu", "Denetim Cezası",
        "Ceza ve Diğer Kesintiler", "Asgari Ücret Destek Tutarı Kesintisi", "Kesinti toplamı", "Net ele geçen" };
    private readonly List<TextBox> _deltas = new(), _values = new();
    private readonly IReadOnlyList<ProgressPaymentInput> _inputs;
    private readonly ProgressPaymentCalculationConstants _constants;
    private readonly PaymentCentTotals _initial;
    private readonly TextBlock _error = new() { Foreground = Brushes.OrangeRed, TextWrapping = TextWrapping.Wrap };
    private readonly bool[] _previouslyAdjusted = new bool[14];
    private static readonly CultureInfo Turkish = CultureInfo.GetCultureInfo("tr-TR");
    public IReadOnlyList<PaymentCentAdjustments?>? Results { get; private set; }
    public PaymentCentAdjustments? Result => Results?.FirstOrDefault();

    public PaymentCentCorrectionWindow(string title, ProgressPaymentInput input, ProgressPaymentCalculationConstants? constants)
        : this(title, new[] { input }, constants) { }

    public PaymentCentCorrectionWindow(string title, IReadOnlyList<ProgressPaymentInput> inputs,
        ProgressPaymentCalculationConstants? constants)
    {
        _inputs = inputs; _constants = constants ?? ProgressPaymentCalculationConstants.Defaults;
        _initial = PaymentCentAllocationService.Totals(inputs, _constants);
        foreach (var input in inputs)
        {
            var a = input.CentAdjustments ?? new();
            var values = new[] { a.Gross, a.Withholding, a.StampTax, a.TaxDebt, a.InspectionPenalty,
                a.SocialSecurityDebt, a.MinimumWageSupport, a.AdditionalGuarantee, a.IncomeTax,
                a.AdministrationRent, a.DelayPenalty, a.AdvanceRecovery, a.EnforcementDebt, a.OtherDeductions };
            for (var i = 0; i < values.Length; i++) _previouslyAdjusted[i] |= values[i] != 0;
        }
        Title = "Kuruş Düzeltmesi"; Width = 620; SizeToContent = SizeToContent.Height;
        MaxHeight = Math.Max(360, SystemParameters.WorkArea.Height - 36); ResizeMode = ResizeMode.NoResize;
        WindowStartupLocation = WindowStartupLocation.CenterOwner; Background = NightTheme.Surface; Foreground = NightTheme.Text;
        var panel = new StackPanel { Margin = new Thickness(16) };
        panel.Children.Add(new TextBlock { Text = title, FontSize = 16, TextWrapping = TextWrapping.Wrap });
        panel.Children.Add(new TextBlock { Text = "Düzeltme sütununa +0,01 veya -0,01 girin. Renkli tutarlar düzeltilmiştir.",
            TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0,4,0,6) });
        var header = new Grid();
        AddColumns(header);
        header.Children.Add(new TextBlock { Text = "Kalem", FontWeight = FontWeights.SemiBold });
        var deltaHead = new TextBlock { Text = "Düzeltme", FontWeight = FontWeights.SemiBold };
        Grid.SetColumn(deltaHead, 1); header.Children.Add(deltaHead);
        var valueHead = new TextBlock { Text = "Tutar", FontWeight = FontWeights.SemiBold };
        Grid.SetColumn(valueHead, 2); header.Children.Add(valueHead);
        panel.Children.Add(header);
        var components = _initial.Components();
        var valuesToShow = Order.Select(i => components[i]).Append(components.Skip(1).Sum()).Append(_initial.Net).ToArray();
        for (var i = 0; i < Labels.Length; i++)
        {
            var grid = new Grid { Margin = new Thickness(0,1,0,1) }; AddColumns(grid);
            grid.Children.Add(new TextBlock { Text = Labels[i], VerticalAlignment = VerticalAlignment.Center, TextWrapping = TextWrapping.Wrap });
            if (i < Order.Length)
            {
                var delta = Field(false); delta.ToolTip = "Örnek +0,01 veya -0,01";
                Grid.SetColumn(delta, 1); grid.Children.Add(delta); _deltas.Add(delta);
            }
            var value = Field(true); value.Text = valuesToShow[i].ToString("0.00", Turkish);
            Grid.SetColumn(value, 2); grid.Children.Add(value); panel.Children.Add(grid); _values.Add(value);
        }
        foreach (var delta in _deltas) delta.TextChanged += (_,_) => Refresh();
        Refresh(); panel.Children.Add(_error);
        var actions = new WrapPanel { HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0,8,0,0) };
        var reset = new Button { Content = "Sıfırla", Padding = new Thickness(10,5,10,5) };
        reset.Click += (_,_) => { Results = inputs.Select(_ => (PaymentCentAdjustments?)null).ToArray(); DialogResult = true; };
        var cancel = new Button { Content = "Vazgeç", IsCancel = true, Margin = new Thickness(8,0,0,0), Padding = new Thickness(10,5,10,5) };
        var apply = new Button { Content = "Uygula", Margin = new Thickness(8,0,0,0), Padding = new Thickness(10,5,10,5) };
        apply.Click += (_,_) => Apply();
        actions.Children.Add(reset); actions.Children.Add(cancel); actions.Children.Add(apply); panel.Children.Add(actions);
        Content = new ScrollViewer { Content = panel, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
    }

    private static void AddColumns(Grid grid)
    {
        grid.ColumnDefinitions.Add(new() { Width = new GridLength(1, GridUnitType.Star) });
        grid.ColumnDefinitions.Add(new() { Width = new GridLength(85) });
        grid.ColumnDefinitions.Add(new() { Width = new GridLength(125) });
    }
    private static TextBox Field(bool readOnly) => new()
    {
        Style = Application.Current?.TryFindResource("FieldTextBox") as Style ?? new Style(typeof(TextBox)), Foreground = NightTheme.Text,
        CaretBrush = Brushes.White, Height = 27, MinHeight = 0, IsReadOnly = readOnly, Margin = new Thickness(3,0,0,0)
    };
    private bool ReadDeltas(out decimal[] deltas)
    {
        deltas = new decimal[Order.Length];
        for (var i = 0; i < _deltas.Count; i++)
        {
            var text = _deltas[i].Text.Trim();
            if (text.Length == 0) continue;
            if ((text[0] != '+' && text[0] != '-') || !TurkishMoneyInput.TryParseCents(text, out var value) || Math.Abs(value) != 0.01m)
                return false;
            deltas[Order[i]] = value;
        }
        return true;
    }
    private void Refresh()
    {
        if (_values.Count != Labels.Length || !ReadDeltas(out var deltas)) return;
        var values = _initial.Components();
        for (var i = 0; i < values.Length; i++) values[i] += deltas[i];
        var totals = Order.Select(i => values[i]).Append(values.Skip(1).Sum())
            .Append(_initial.Net + deltas[0] - deltas.Skip(1).Sum()).ToArray();
        for (var i = 0; i < totals.Length; i++)
        {
            _values[i].Text = totals[i].ToString("0.00", Turkish);
            var marked = i < Order.Length && (_previouslyAdjusted[Order[i]] || deltas[Order[i]] != 0);
            _values[i].Background = marked ? new SolidColorBrush(Color.FromRgb(43, 86, 66)) : NightTheme.Surface;
            _values[i].BorderBrush = marked ? Brushes.LightGreen : Brushes.SlateGray;
        }
    }
    private void Apply()
    {
        if (!ReadDeltas(out var deltas)) { _error.Text = "Boş bırakın veya +0,01 / -0,01 girin."; return; }
        var c = _initial.Components();
        for (var i = 0; i < c.Length; i++) c[i] += deltas[i];
        var target = new PaymentCentTotals(c[0],c[1],c[2],c[3],c[4],c[5],c[6],c[7],
            _initial.Net + deltas[0] - deltas.Skip(1).Sum(),c[8],c[9],c[10],c[11],c[12],c[13]);
        try { Results = PaymentCentAllocationService.Allocate(_inputs,target,_constants); DialogResult = true; }
        catch (Exception ex) when (ex is ArgumentException or OverflowException) { _error.Text = ex.Message; }
    }
}
