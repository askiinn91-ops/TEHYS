using Xunit;
using System.Windows.Controls;
using System.Windows.Media;
using OzelEgitimHakedis.Core.Models;
using OzelEgitimHakedis.Wpf;

namespace OzelEgitimHakedis.Wpf.Tests;

public sealed partial class HakedisCreateHybridUiContractTests
{
    [Fact]
    public void HistoryDeleteDialog_UsesLightTextOnDarkBackground()
    {
        RunOnSta(() =>
        {
            var dialog = new HistoryDeleteSelectionWindow(Array.Empty<ProgressPaymentHistoryData>());
            var list = Assert.IsType<ListBox>(dialog.FindName("ItemsList"));
            var background = Assert.IsType<SolidColorBrush>(list.Background).Color;
            var foreground = Assert.IsType<SolidColorBrush>(list.Foreground).Color;
            Assert.True(background.R < 80 && background.G < 80 && background.B < 100);
            Assert.True(foreground.R > 200 && foreground.G > 200 && foreground.B > 200);
            Assert.NotNull(list.ItemContainerStyle);
            dialog.Close();
        });
    }

    [Fact]
    public void HistoryDeletionAndContractChanges_AreAvailableFromRequestedControls()
    {
        var xaml = LoadMainWindowXaml();
        var history = NamedElement(xaml, "HistoryItemsControl");
        Assert.Equal("Extended", (string?)history.Attribute("SelectionMode"));
        Assert.Equal("HistorySelection_Changed", (string?)history.Attribute("SelectionChanged"));
        Assert.Equal("NavigationButton_Click", (string?)NamedElement(xaml, "NavTimeExtension").Attribute("Click"));
        Assert.Equal("TimeExtension", (string?)NamedElement(xaml, "NavTimeExtension").Attribute("Tag"));
        Assert.Equal("NavigationButton_Click", (string?)NamedElement(xaml, "NavWorkIncrease").Attribute("Click"));
        Assert.Equal("WorkIncrease", (string?)NamedElement(xaml, "NavWorkIncrease").Attribute("Tag"));
        Assert.NotNull(NamedElement(xaml, "ContractChangeHost"));
    }
}
