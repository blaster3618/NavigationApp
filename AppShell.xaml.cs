namespace NavigationApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(nameof(NavigationModePage), typeof(NavigationModePage));
    }
}
