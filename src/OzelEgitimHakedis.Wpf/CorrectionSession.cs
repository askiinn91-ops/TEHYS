using OzelEgitimHakedis.Core.Models;
namespace OzelEgitimHakedis.Wpf;

/// <summary>Archive identity is a source lock independent of which editor section is visible.</summary>
internal sealed class CorrectionSession<TArchiveSection, THistorySection>
    where TArchiveSection : struct, Enum where THistorySection : struct, Enum
{
    public string? ArchivePath { get; set; }
    public ProgressPaymentArchive? ArchiveSnapshot { get; set; }
    public TArchiveSection ArchiveSection { get; set; }
    public Guid? HistoryTargetId { get; set; }
    public THistorySection HistorySection { get; set; }
    public bool IsArchiveLocked => !string.IsNullOrWhiteSpace(ArchivePath) && ArchiveSnapshot is not null;
    public bool CanWriteLive => !IsArchiveLocked;
    public void ClearArchive() { ArchivePath=null; ArchiveSnapshot=null; ArchiveSection=default; }
    public void ClearHistory() { HistoryTargetId=null; HistorySection=default; }
}
