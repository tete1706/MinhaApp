using MinhaApp.Views;

namespace MinhaApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(nameof(CadastroPage), typeof(CadastroPage));
        Routing.RegisterRoute(nameof(SucessoPage), typeof(SucessoPage));
    }
}
