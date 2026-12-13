using OzelEgitimHakedis.Core.Services;
namespace OzelEgitimHakedis.Wpf;

/// <summary>Explicit storage configuration lets maintenance commands run against isolated test data.</summary>
internal sealed record MaintenanceLocations(string DataRoot,string DocumentsRoot,string BackupRoot,string WorkingRoot)
{
    public static MaintenanceLocations Current=>new(OehsRuntimePaths.DataRoot,OehsRuntimePaths.DesktopRoot,
        OehsRuntimePaths.BackupFolderPath,OehsRuntimePaths.WorkingFolderPath);
}
