namespace StudentPerformanceXml;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute("about", typeof(Views.AboutPage));
    }
}