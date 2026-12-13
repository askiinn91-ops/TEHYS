using OzelEgitimHakedis.Core.Models;
using OzelEgitimHakedis.Core.Services;
namespace OzelEgitimHakedis.Wpf;

internal static class ContractSelectionPolicy
{
    public static ContractDraftData? FindContract(IEnumerable<ContractDraftData> source, string? tenderNumber,
        string? contractNumber, TransportationProgramType? program)
    {
        if(string.IsNullOrWhiteSpace(tenderNumber))return null;
        var matches=source.Where(x=>string.Equals(x.TenderNumber.Trim(),tenderNumber.Trim(),StringComparison.OrdinalIgnoreCase)
            &&(!program.HasValue||x.ProgramType==program.Value));
        if(!string.IsNullOrWhiteSpace(contractNumber)) matches=matches.Where(x=>string.Equals(x.ContractNumber.Trim(),contractNumber.Trim(),StringComparison.OrdinalIgnoreCase));
        var result=matches.ToArray();
        return result.Length==1?result[0]:null;
    }
    public static bool IsRouteForContract(IEnumerable<ContractDraftData> contracts, RouteData route, ContractDraftData contract) =>
        route.ProgramType==contract.ProgramType && string.Equals(route.TenderNumber.Trim(),contract.TenderNumber.Trim(),StringComparison.OrdinalIgnoreCase)
        && (!string.IsNullOrWhiteSpace(route.ContractNumber)
            ? string.Equals(route.ContractNumber.Trim(),contract.ContractNumber.Trim(),StringComparison.OrdinalIgnoreCase)
            : contracts.Count(x=>x.ProgramType==contract.ProgramType&&string.Equals(x.TenderNumber.Trim(),contract.TenderNumber.Trim(),StringComparison.OrdinalIgnoreCase))==1);
    public static T? FindContractor<T>(IEnumerable<T> contractors, string identity, TransportationProgramType? program,
        Func<T,string> identityOf,Func<T,TransportationProgramType> programOf) where T:class => string.IsNullOrWhiteSpace(identity)?null:
        contractors.FirstOrDefault(x=>(!program.HasValue||programOf(x)==program.Value)
            &&OehsIdentityService.NormalizeIdentity(identityOf(x))==OehsIdentityService.NormalizeIdentity(identity));
}

internal sealed class ScreenSelectionState : ObservableWorkspaceModel
{
    private string? _contractKey;
    public string? ContractKey {get=>_contractKey;set=>Set(ref _contractKey,value);}
    private string? _contractorKey;
    public string? ContractorKey {get=>_contractorKey;set=>Set(ref _contractorKey,value);}
    private TransportationProgramType? _program;
    public TransportationProgramType? Program {get=>_program;set=>Set(ref _program,value);}
}
