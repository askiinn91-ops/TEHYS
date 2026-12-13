using System.Windows;
namespace OzelEgitimHakedis.Wpf;

internal interface IWorkspaceWindowHandle
{
    bool LoadFailed {get;}
    Window Window {get;}
    void Show();
    void Close();
}
internal sealed class WorkspaceWindowHandle(MainWindow window):IWorkspaceWindowHandle
{
    public bool LoadFailed=>window.Workspace._dataLoadFailed;
    public Window Window=>window;
    public void Show()=>window.Show();
    public void Close()=>window.Close();
}
