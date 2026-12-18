using System.Windows;
using System.Windows.Controls;
using OzelEgitimHakedis.Core.Models;
using OzelEgitimHakedis.Wpf;
using Xunit;

namespace OzelEgitimHakedis.Wpf.Tests;

public sealed partial class HakedisCreateHybridUiContractTests
{
    [Fact]
    public void ContractChangePages_EditInlineAndKeepExistingExtension()
    {
        RunOnSta(() =>
        {
            var extension = new ContractTimeExtension(new DateOnly(2026, 5, 1), "42", 10, new DateOnly(2026, 7, 10));
            var contract = ArchiveProgressEditorContextTests.CreateArchive().Contract with
            {
                EndDate = new DateOnly(2026, 6, 30), TimeExtension = extension
            };
            ContractTimeExtension? saved = null;
            var page = new ContractChangePage(false, new[] { contract },
                _ => Array.Empty<WorkspaceModels.RouteDraft>(), Array.Empty<WorkIncreaseRecord>(),
                (_, _, value) => { saved = value; return true; });
            Assert.IsAssignableFrom<UserControl>(page);
            var enabled = (CheckBox)FindChangeControl(page, "ExtensionEnabled");
            Assert.True(enabled.IsChecked);
            Assert.Equal("42", ((TextBox)FindChangeControl(page, "ApprovalNumber")).Text);
            var button = (Button)FindChangeControl(page, "SaveChange");
            button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.Equal(extension, saved);
        });
    }

    [Fact]
    public void WorkIncreasePage_RequiresRouteBeforeSaving()
    {
        RunOnSta(() =>
        {
            var contract = ArchiveProgressEditorContextTests.CreateArchive().Contract;
            var page = new ContractChangePage(true, new[] { contract },
                _ => Array.Empty<WorkspaceModels.RouteDraft>(), Array.Empty<WorkIncreaseRecord>(),
                (_, _, _) => throw new InvalidOperationException("Kaydetme çağrılmamalı."));
            Assert.False(((Button)FindChangeControl(page, "SaveChange")).IsEnabled);
        });
    }

    [Fact]
    public void WorkIncreasePage_SavesSelectedRouteAndEnteredAmounts()
    {
        RunOnSta(() =>
        {
            var contract = ArchiveProgressEditorContextTests.CreateArchive().Contract;
            var route = new WorkspaceModels.RouteDraft("14", "Merkez", 1000m,
                ContractorTaxOrIdentityNumber: "123");
            WorkIncreaseRecord? saved = null;
            var page = new ContractChangePage(true, new[] { contract },
                _ => new[] { route }, Array.Empty<WorkIncreaseRecord>(),
                (_, value, _) => { saved = value; return true; });
            ((DatePicker)FindChangeControl(page, "ApprovalDate")).SelectedDate = new DateTime(2026, 5, 1);
            ((DatePicker)FindChangeControl(page, "EffectiveDate")).SelectedDate = new DateTime(2026, 5, 15);
            ((TextBox)FindChangeControl(page, "ApprovalNumber")).Text = "42";
            ((TextBox)FindChangeControl(page, "DailyPrice")).Text = "1.250,50";
            ((TextBox)FindChangeControl(page, "AnnualAmount")).Text = "100,00";
            ((Button)FindChangeControl(page, "SaveChange")).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.NotNull(saved);
            Assert.Equal("14", saved.RouteNumber);
            Assert.Equal(1250.50m, saved.NewDailyPrice);
            Assert.Equal(100m, saved.AnnualIncreaseAmount);
        });
    }

    [Fact]
    public void PendingIncrease_BlocksPreviewUntilDaySplitIsApplied()
    {
        var row = new WorkspaceModels.MultiRoutePaymentDraftRow { WorkDays = 13, DailyPrice = 1200 };
        row.Configure(TransportationProgramType.BasicOrSecondary, 100000m, true,
            ProgressPaymentCalculationConstants.Defaults);
        var plan = new OzelEgitimHakedis.Core.Services.WorkIncreasePeriodPlan("increase",
            new[] { new PaymentRatePeriod(13, 1000), new PaymentRatePeriod(0, 1200) });
        row.SetWorkIncreasePlan(plan);
        Assert.True(row.HasPendingWorkIncrease);
        Assert.Null(row.Preview);
        var split = new[] { new PaymentRatePeriod(5, 1000), new PaymentRatePeriod(8, 1200) };
        var input = OzelEgitimHakedis.Core.Services.PaymentRatePeriodService.Apply(row.CreateInput(), split, null);
        row.ConfirmWorkIncrease(input);
        Assert.False(row.HasPendingWorkIncrease);
        Assert.NotNull(row.Preview);
        Assert.Equal(14600m, row.Preview!.ServiceAmount);
    }

    private static FrameworkElement FindChangeControl(DependencyObject root, string name)
    {
        if (root is FrameworkElement element && element.Name == name) return element;
        foreach (var child in LogicalTreeHelper.GetChildren(root).OfType<DependencyObject>())
        {
            var found = FindChangeControl(child, name);
            if (found is not null) return found;
        }
        return null!;
    }
}

