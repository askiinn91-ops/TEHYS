using System.Reflection;
using System.Windows.Controls;
using OzelEgitimHakedis.Core.Models;
using Xunit;

namespace OzelEgitimHakedis.Wpf.Tests;

public sealed partial class HakedisCreateHybridUiContractTests
{
    [Fact]
    public void CentDialog_OnlySignedCentFieldsAreEditable()
    {
        RunOnSta(() =>
        {
            _ = CreateHybridUpdateHarness("unused-cent-dialog");
            var dialog = new PaymentCentCorrectionWindow("Hat", new ProgressPaymentInput(10, 1000, 0, 0, 100000, false, 0, 0, 0), null);
            List<TextBox> Fields(string name) => (List<TextBox>)typeof(PaymentCentCorrectionWindow)
                .GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(dialog)!;
            var values = Fields("_values");
            var deltas = Fields("_deltas");
            Assert.Equal(16, values.Count);
            Assert.All(values, box => Assert.True(box.IsReadOnly));
            Assert.Equal(14, deltas.Count);
            Assert.All(deltas, box => Assert.False(box.IsReadOnly));
            deltas[1].Text = "+0,01";
            Assert.NotEqual(values[1].Background, values[2].Background);
            dialog.Close();
        });
    }
}
