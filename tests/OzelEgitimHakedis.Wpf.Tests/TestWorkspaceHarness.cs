using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows;
using OzelEgitimHakedis.Wpf.Modules;
namespace OzelEgitimHakedis.Wpf.Tests;

internal static class TestWorkspaceHarness
{
    private const BindingFlags Flags=BindingFlags.Instance|BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic;
    internal static readonly Type[] Helpers={typeof(WorkspaceMoney),typeof(PhoneInputFormatting),typeof(WorkspaceIdentity),typeof(OutputDocumentOperations),typeof(ControlInputRules),typeof(CorrectionComparison),typeof(RecordFormatting)};
    public static void Attach(MainWindow window)
    {
        // No window/app startup or live data loading. Shared session getters initialize only in-memory state.
        var state=(WorkspaceState)RuntimeHelpers.GetUninitializedObject(typeof(WorkspaceState));
        var presenter=new WorkspacePresenter(window,state);
        typeof(MainWindow).GetField("_workspace",Flags)!.SetValue(window,presenter);
    }
    public static object? Get(MainWindow window,string name)
    {
        foreach(var owner in Owners(window))
        {
            var field=owner.GetType().GetField(name,Flags);
            if(field is not null)return field.GetValue(owner);
            var property=owner.GetType().GetProperty(name,Flags);
            if(property is not null)return property.GetValue(owner);
        }
        throw new MissingMemberException(name);
    }
    public static void Set(MainWindow window,string name,object? value)
    {
        foreach(var owner in Owners(window))
        {
            var field=owner.GetType().GetField(name,Flags);
            if(field is not null) {field.SetValue(owner,value);return;}
            var property=owner.GetType().GetProperty(name,Flags);
            if(property?.SetMethod is not null) {property.SetValue(owner,value);return;}
        }
        throw new MissingMemberException(name);
    }
    public static object? Invoke(MainWindow window,string name,params object?[] arguments)
    {
        foreach(var owner in window.Workspace.Modules)
        {
            var method=owner.GetType().GetMethods(Flags).FirstOrDefault(m=>m.Name==name&&m.IsAssembly);
            if(method is not null)return method.Invoke(owner,arguments);
        }
        foreach(var helper in Helpers)
        {
            var method=helper.GetMethod(name,Flags);
            if(method is not null)return method.Invoke(null,arguments);
        }
        return typeof(MainWindow).GetMethod(name,Flags)!.Invoke(window,arguments);
    }
    private static IEnumerable<object> Owners(MainWindow window)=>new object[]{window,window.Workspace.State}
        .Concat(window.Workspace.Modules).Append(window.Workspace);
}
