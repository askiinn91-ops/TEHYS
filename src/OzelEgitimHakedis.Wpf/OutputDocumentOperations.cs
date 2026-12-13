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
internal static class OutputDocumentOperations
{
    internal static string SafeFileName(string value)
    {
        foreach (var invalid in Path.GetInvalidFileNameChars())
            value = value.Replace(invalid, '_');

        return string.IsNullOrWhiteSpace(value) ? "OEHS" : value;
    }


    internal static readonly JsonSerializerOptions JsonWriteOptions = new() { WriteIndented = true };


    internal static string BuildArchiveKey(ProgressPaymentHistoryData item)
    {
        var tender = SafeFileName(string.IsNullOrWhiteSpace(item.TenderNumber) ? "Ihale" : item.TenderNumber);
        var contractor = OehsFileNameService.BuildContractorFilePart(
            item.ContractorName,
            item.ContractorTaxOrIdentityNumber);
        var route = SafeFileName(string.IsNullOrWhiteSpace(item.RouteNumber) ? "Hat" : item.RouteNumber);
        var progress = item.ProgressPaymentNumber?.ToString(CultureInfo.InvariantCulture) ?? "Yeni";
        var period = item.PeriodDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? "Donemsiz";
        return $"{tender}_Yuklenici-{contractor}_{route}_Hakedis-{progress}_{period}_{item.Id:N}";
    }


    internal static string SaveRouteDocumentsArchiveMetadata(
        ProgressPaymentHistoryData latest,
        IReadOnlyList<string> pdfPaths)
    {
        ArgumentNullException.ThrowIfNull(latest);
        ArgumentNullException.ThrowIfNull(pdfPaths);
        if (pdfPaths.Count is not (1 or 4))
            throw new ArgumentException("Arşiv meta verisi için bir birleşik PDF veya dört eski PDF gerekir.", nameof(pdfPaths));

        var documentFolder = Path.GetDirectoryName(Path.GetFullPath(pdfPaths[0]))!;
        Directory.CreateDirectory(documentFolder);

        var fileNames = pdfPaths.Select(Path.GetFileName).ToArray();
        var metadataSuffix = latest.ProgressPaymentNumber.HasValue && latest.PeriodDate.HasValue
            ? $"_{latest.ProgressPaymentNumber.Value:00}_{latest.PeriodDate.Value:yyyy-MM-dd}"
            : "_Yeni";

        var metadataPath = Path.Combine(documentFolder, $"OEHS_PDF_Bilgi{metadataSuffix}.json");
        var metadata = JsonSerializer.Serialize(new
        {
            latest.Id,
            latest.ProgressPaymentNumber,
            latest.PeriodDate,
            latest.RouteNumber,
            latest.RouteName,
            latest.WorkName,
            latest.ContractorName,
            latest.BankAccountNumber,
            TransportDailyPrice = latest.Input.DailyPrice,
            PdfFileName = fileNames[0],
            PdfFileNames = fileNames,
            PdfTargetPaths = pdfPaths.ToArray(),
            PdfGenerator = "OEHS FixedDocument / PdfVectorWriter (DoğruTemin port)",
            Documents = OfficialDocumentNames,
            SavedAt = DateTime.Now
        }, JsonWriteOptions);

        var tempPath = metadataPath + ".tmp";
        File.WriteAllText(tempPath, metadata);
        File.Move(tempPath, metadataPath, overwrite: true);
        return documentFolder;
    }


    internal static int ExtractArchiveRevision(string path)
    {
        var match = System.Text.RegularExpressions.Regex.Match(
            Path.GetFileNameWithoutExtension(path),
            @"_v(?<revision>\d+)$",
            System.Text.RegularExpressions.RegexOptions.CultureInvariant | System.Text.RegularExpressions.RegexOptions.IgnoreCase);

        return match.Success &&
               int.TryParse(
                   match.Groups["revision"].Value,
                   System.Globalization.NumberStyles.None,
                   System.Globalization.CultureInfo.InvariantCulture,
                   out var revision)
            ? revision
            : 1;
    }


    internal static string BuildArchivePdfFileName(ProgressPaymentHistoryData payment)
    {
        if (payment.ProgressPaymentNumber.HasValue && payment.PeriodDate.HasValue)
        {
            return OehsFileNameService.BuildProgressPdfFileName(
                payment.TenderNumber ?? string.Empty,
                payment.ContractNumber ?? string.Empty,
                payment.RouteNumber ?? string.Empty,
                payment.ProgressPaymentNumber.Value,
                payment.PeriodDate.Value,
                payment.Input.ProgramType,
                payment.BatchRouteNumbers);
        }

        return "OEHS_Hakediş.pdf";
    }

    internal static readonly string[] OfficialDocumentNames =
        ProgressPaymentReportService.RequiredDocumentNames.ToArray();

    internal static string BuildPdfPrintTitle(RouteDraft route, ProgressPaymentHistoryData latest)
    {
        if (!latest.ProgressPaymentNumber.HasValue || !latest.PeriodDate.HasValue)
            return "OEHS_Hakediş";

        return Path.GetFileNameWithoutExtension(
            OehsFileNameService.BuildProgressPdfFileName(
                latest.TenderNumber ?? string.Empty,
                latest.ContractNumber ?? string.Empty,
                route.RouteNumber,
                latest.ProgressPaymentNumber.Value,
                latest.PeriodDate.Value));
    }

    internal static string BuildOutputFingerprint(OehsOfficialDocumentContext context) =>
        OutputEvidenceStore.HashContext(JsonSerializer.Serialize(context with {GeneratedDate=new DateOnly(2000,1,1)})+
            "|template-operations-6-original-pdf-layout|"+typeof(PdfVectorWriter).Assembly.GetName().Version);


    internal static string OutputDirectoryForPayment(ProgressPaymentHistoryData payment)
    {
        var current = OehsOutputPathService.BuildOfficialPdfDirectory(OehsRuntimePaths.DesktopRoot, payment);
        if (Directory.Exists(current) && Directory.EnumerateFiles(current, "*.pdf").Any()) return current;
        var legacy = OehsOutputPathService.BuildPdfDirectoryForContractor(payment.TenderNumber ?? string.Empty,
            payment.ContractorName ?? string.Empty, payment.ContractorTaxOrIdentityNumber ?? string.Empty,
            payment.RouteNumber ?? string.Empty, payment.Input.ProgramType, payment.BatchRouteNumbers, payment.PeriodDate);
        return Directory.Exists(legacy) ? legacy : current;
    }


    internal static string OutputPeriodText(ProgressPaymentHistoryData payment) => payment.PeriodDate.HasValue
        ? PanelSearchCulture.TextInfo.ToTitleCase(payment.PeriodDate.Value.ToString("MMMM yyyy", PanelSearchCulture))
        : $"Dönemi belirtilmemiş • {payment.CreatedAt:dd.MM.yyyy}";


    internal static string GetHistoryArchiveFolder(ProgressPaymentHistoryData item) =>
        OutputDirectoryForPayment(item);

}
