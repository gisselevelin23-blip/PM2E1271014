namespace PM2E1271014;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(nameof(Views.PageAddSitio), typeof(Views.PageAddSitio));
        Routing.RegisterRoute(nameof(Views.PageListado), typeof(Views.PageListado));
    }
}