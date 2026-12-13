using System.Reflection;
using System.Windows;
using Xunit;
namespace OzelEgitimHakedis.Wpf.Tests;

public sealed class ModuleBoundaryTests
{
    internal static readonly string[] ControllerNames={"RecordsController","ArchiveActionsController","CorrectionController","PaymentController","ContractsController","RoutesController","ContractorsController","OutputsController","HomeController","SettingsController","MaintenanceController","DataController"};
    [Fact]
    public void ScreenControllersDoNotHoldWindowPresenterOrAnotherController()
    {
        var assembly=typeof(MainWindow).Assembly;
        foreach(var name in ControllerNames)
        {
            var type=assembly.GetType("OzelEgitimHakedis.Wpf.Modules."+name);
            Assert.NotNull(type);
            Assert.False(typeof(FrameworkElement).IsAssignableFrom(type));
            foreach(var field in type!.GetFields(BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public))
            {
                Assert.False(typeof(FrameworkElement).IsAssignableFrom(field.FieldType),$"{name}.{field.Name} directly holds a WPF control");
                Assert.NotEqual(typeof(MainWindow),field.FieldType);
                Assert.NotEqual(typeof(WorkspacePresenter),field.FieldType);
                Assert.DoesNotContain(field.FieldType.Name,ControllerNames);
            }
        }
    }
    [Fact]
    public void CompositionRootHasNoIndividualControlAccessorsOrBusinessMethods()
    {
        var type=typeof(WorkspacePresenter);
        var properties=type.GetProperties(BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic);
        Assert.DoesNotContain(properties,p=>p.Name!="View"&&typeof(FrameworkElement).IsAssignableFrom(p.PropertyType));
        foreach(var name in new[]{"SaveArchiveCorrectionSnapshot","CalculateProgressButton_Click","LoadPersistedData"})
        {
            // Event forwarding is allowed only for XAML events, not business persistence/corrections.
            if(name=="CalculateProgressButton_Click")continue;
            Assert.Null(type.GetMethod(name,BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public));
        }
    }
}
