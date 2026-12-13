using Microsoft.Win32;
using OzelEgitimHakedis.Core.Models;
using OzelEgitimHakedis.Core.Services;
using OzelEgitimHakedis.Wpf.Modules;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows;
using static OzelEgitimHakedis.Wpf.ControlInputRules;
using static OzelEgitimHakedis.Wpf.CorrectionComparison;
using static OzelEgitimHakedis.Wpf.OutputDocumentOperations;
using static OzelEgitimHakedis.Wpf.RecordFormatting;
using static OzelEgitimHakedis.Wpf.WorkspaceIdentity;
using static OzelEgitimHakedis.Wpf.WorkspaceModels;
using static OzelEgitimHakedis.Wpf.WorkspaceMoney;
namespace OzelEgitimHakedis.Wpf;
internal static class ControlInputRules
{
    internal static void ShowAlreadyRegistered(string message)
    {
        NightMessageBox.Show(message, "TEHYS", MessageBoxButton.OK, MessageBoxImage.Information);
    }


    internal static bool TextDiffers(TextBox textBox, string? expected) =>
        !string.Equals(textBox.Text.Trim(), expected?.Trim() ?? string.Empty, StringComparison.Ordinal);


    internal static bool DecimalDiffers(TextBox textBox, decimal expected) =>
        !TryParseDecimalOrZero(textBox.Text, out var actual) || actual != expected;


    internal static bool IntDiffers(TextBox textBox, int expected)
    {
        if (string.IsNullOrWhiteSpace(textBox.Text))
            return expected != 0;

        return !int.TryParse(textBox.Text, NumberStyles.Integer, CultureInfo.CurrentCulture, out var actual) ||
               actual != expected;
    }


    internal static bool DecimalWorkDaysDiffer(TextBox textBox, decimal expected)
    {
        if (string.IsNullOrWhiteSpace(textBox.Text))
            return expected != 0m;

        return !decimal.TryParse(textBox.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out var actual) ||
               actual != expected;
    }


    internal static bool NullableIntDiffers(TextBox textBox, int? expected)
    {
        if (string.IsNullOrWhiteSpace(textBox.Text))
            return expected.HasValue;

        return !int.TryParse(textBox.Text, NumberStyles.Integer, CultureInfo.CurrentCulture, out var actual) ||
               !expected.HasValue || actual != expected.Value;
    }


    internal static bool DatePickerDiffers(DatePicker picker, DateOnly? expected)
    {
        DateOnly? actual = picker.SelectedDate.HasValue
            ? DateOnly.FromDateTime(picker.SelectedDate.Value)
            : null;
        return actual != expected;
    }

    internal static bool HasGridValidationError(DependencyObject parent)
    {
        if(Validation.GetHasError(parent)) return true;
        for(var i=0;i<VisualTreeHelper.GetChildrenCount(parent);i++)
            if(HasGridValidationError(VisualTreeHelper.GetChild(parent,i))) return true;
        return false;
    }


    internal static void ZeroValueTextBox_GotFocus(object sender, RoutedEventArgs e)
    {
        if (sender is TextBox textBox && (textBox.Text.Trim() == "0" || textBox.Text.Trim() == "0,00" || textBox.Text.Trim() == "0.00"))
        {
            textBox.Clear();
            textBox.Select(0, 0);
        }
    }


    internal static void MarkProgressInvalid(Control control)
    {
        MarkInvalid(control);
    }


    


    internal static void MarkInvalid(Control control)
    {
        control.Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(78, 32, 47));
        control.BorderBrush = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(220, 53, 69));
        control.BorderThickness = new Thickness(2);
        control.ToolTip = "Bu alanı doldurun veya düzeltin.";
    }


    internal static void ClearInvalid(Control control)
    {
        control.ClearValue(Control.BackgroundProperty);
        control.ClearValue(Control.BorderBrushProperty);
        control.ClearValue(Control.BorderThicknessProperty);
        control.ClearValue(Control.ToolTipProperty);
    }

    internal static string Choice(ComboBox box) => (box.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "";


    internal static void FitRecordColumns(DataGrid grid)
    {
        if (grid.Columns.Count < 4 || grid.ActualWidth <= 0) return;
        var first = grid.Columns[0]; var second = grid.Columns[1];
        var fixedWidth = grid.Columns.Skip(2).Sum(column => column.MinWidth);
        var extra = Math.Max(0d, grid.ActualWidth - fixedWidth - SystemParameters.VerticalScrollBarWidth - 2d - first.MinWidth - second.MinWidth);
        first.Width = new DataGridLength(first.MinWidth + extra / 2d);
        second.Width = new DataGridLength(second.MinWidth + extra / 2d);
    }

    internal static readonly DependencyProperty InvalidTenderDateInputProperty = DependencyProperty.RegisterAttached(
        "InvalidTenderDateInput", typeof(bool), typeof(MainWindow), new PropertyMetadata(false));

    internal static bool TryReadLegacyContractAmount(string? text, out decimal amount)
    {
        amount = 0m;
        return string.IsNullOrWhiteSpace(text) || TurkishMoneyInput.TryParse(text, out amount) && amount >= 0m;
    }


    internal static bool HasValidTenderDateText(DatePicker picker)
    {
        if ((bool)picker.GetValue(InvalidTenderDateInputProperty)) return false;
        if (string.IsNullOrWhiteSpace(picker.Text)) return true;
        if (picker.SelectedDate is not DateTime selected) return false;
        bool Matches(CultureInfo culture) => DateTime.TryParse(picker.Text, culture,
            DateTimeStyles.AllowWhiteSpaces, out var parsed) && parsed.Date == selected.Date;
        return Matches(picker.Language.GetSpecificCulture()) || Matches(CultureInfo.CurrentCulture);
    }

}
