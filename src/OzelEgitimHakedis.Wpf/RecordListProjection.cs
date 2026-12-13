using System.Globalization;
using OzelEgitimHakedis.Core.Models;
using OzelEgitimHakedis.Core.Services;
namespace OzelEgitimHakedis.Wpf;

/// <summary>Read-only projections for record lists; never participates in correction or persistence.</summary>
internal sealed class RecordListProjection
{
    public Dictionary<string,ArchiveDisplayRow[]> ArchiveGroups { get; }=new(StringComparer.OrdinalIgnoreCase);
    public List<ArchiveDisplayRow> BuildArchives(IReadOnlyList<ArchiveDisplayRow> rows,bool showRevisions,
        Func<ProgressPaymentHistoryData,string> periodText)
    {
        ArchiveGroups.Clear();
        var valid=new List<(ArchiveDisplayRow Row,ProgressPaymentArchive Archive)>();
        var invalid=new List<ArchiveDisplayRow>();
        foreach(var row in rows)
        {
            try {valid.Add((row,ProgressPaymentArchiveStore.Load(row.FullPath)));}
            catch(ProgressPaymentArchiveException) {invalid.Add(row);}
        }
        if(!showRevisions)valid=valid.GroupBy(x=>(x.Archive.ProgressPayment.Id,x.Archive.ProgressPayment.Input.ProgramType))
            .Select(g=>g.OrderByDescending(x=>x.Archive.Revision).First()).ToList();
        var result=new List<ArchiveDisplayRow>();
        foreach(var group in valid.GroupBy(x=>(ProgressPaymentBatchService.GroupKey(x.Archive.ProgressPayment),Revision:showRevisions?x.Archive.Revision:0)))
        {
            var members=group.OrderBy(x=>x.Archive.ProgressPayment.RouteNumber,StringComparer.OrdinalIgnoreCase).ToArray();
            var first=members[0];
            var payments=members.Select(x=>x.Archive.ProgressPayment).ToArray();
            ArchiveGroups[first.Row.FullPath]=members.Select(x=>x.Row).ToArray();
            result.Add(members.Length==1?first.Row:first.Row with
            {
                DisplayTitle=GroupRecordTitle(payments),
                DetailText=$"{periodText(payments[0])} • İKN: {payments[0].TenderNumber} • {payments.Length} hat",
                NetPayableText=FormatMoney(payments.Sum(p=>p.Calculation.NetPayable)),
                RevisionText=showRevisions?first.Row.RevisionText:"Güncel revizyonlar"
            });
        }
        result.AddRange(invalid);
        return result;
    }
    internal static string GroupRecordTitle(IReadOnlyList<ProgressPaymentHistoryData> members) =>
        $"{members[0].ContractorName} • Hakediş No {members[0].ProgressPaymentNumber?.ToString(CultureInfo.CurrentCulture) ?? "—"} • {members.Count} hat";
    private static string FormatMoney(decimal value)=>decimal.Round(value,2,MidpointRounding.AwayFromZero)
        .ToString("N2",CultureInfo.GetCultureInfo("tr-TR"))+" ₺";

    public static IReadOnlyList<T> BuildHistory<T>(IEnumerable<ProgressPaymentHistoryData> orderedHistory,
        Func<Guid,string,string,string,string,TransportationProgramType,T> create)
    {
        var result=new List<T>();
        foreach (var group in orderedHistory.GroupBy(ProgressPaymentBatchService.GroupKey))
        {
            var members=group.OrderBy(x=>x.RouteNumber,StringComparer.OrdinalIgnoreCase).ToArray();
            var item = members[0];
            var recordedAt = item.CreatedAt.Kind == DateTimeKind.Utc ? item.CreatedAt.ToLocalTime() : item.CreatedAt;
            var batchTitle = item.BatchDisplayName;
            var displayNumber = !string.IsNullOrWhiteSpace(batchTitle)
                ? $"{batchTitle} • Hat {item.RouteNumber ?? "-"} • Hakediş No {item.ProgressPaymentNumber?.ToString(CultureInfo.CurrentCulture) ?? "-"}"
                : item.ProgressPaymentNumber.HasValue
                    ? $"Hakediş No {item.ProgressPaymentNumber.Value} • İhale/Dosya: {item.TenderNumber ?? "-"} • Hat: {item.RouteNumber ?? "-"}"
                    : $"Hesaplama • İhale/Dosya: {item.TenderNumber ?? "-"} • Hat: {item.RouteNumber ?? "-"}";
            if(members.Length>1)displayNumber=GroupRecordTitle(members);
            var periodText = item.PeriodDate.HasValue
                ? $"Dönem: {CultureInfo.GetCultureInfo("tr-TR").TextInfo.ToTitleCase(item.PeriodDate.Value.ToString("MMMM yyyy", CultureInfo.GetCultureInfo("tr-TR")))} • Yüklenici: {item.ContractorName ?? "-"} • Kayıt: {recordedAt:dd.MM.yyyy HH:mm}"
                : $"Yüklenici: {item.ContractorName ?? "-"} • Kayıt: {recordedAt:dd.MM.yyyy HH:mm}";

            result.Add(create(
                item.Id,
                displayNumber,
                periodText,
                FormatMoney(members.Sum(p=>p.Calculation.TotalAmount)),
                FormatMoney(members.Sum(p=>p.Calculation.NetPayable)), item.Input.ProgramType));
        }

        return result;
    }
}
