using System.Windows;
using System.Windows.Controls;

namespace OzelEgitimHakedis.Wpf;

/// <summary>Shared presentation for single-value and grouped information cards; owns no business state.</summary>
public sealed class InformationCard : HeaderedContentControl
{
    public static readonly DependencyProperty IconProperty = DependencyProperty.Register(
        nameof(Icon), typeof(object), typeof(InformationCard), new PropertyMetadata(null));

    public object? Icon { get => GetValue(IconProperty); set => SetValue(IconProperty, value); }
}
