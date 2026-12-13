using static OzelEgitimHakedis.Wpf.PhoneInputFormatting;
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
internal static class CorrectionComparison
{
    internal static string DescribeRates(ProgressPaymentCalculationConstants c) => PaymentOperationsService.DescribeRates(c);

    internal static IReadOnlyList<PaymentDifference> CompareContractorFields(Contractor original, Contractor updated) =>
        PaymentOperationsService.CompareFields(original with {Phone=NormalizePhoneNumber(original.Phone)},
            updated with {Phone=NormalizePhoneNumber(updated.Phone)},"Firma");

}
