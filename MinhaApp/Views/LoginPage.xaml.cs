namespace MinhaApp.Views;

public partial class LoginPage : ContentPage
{
	public LoginPage()
	{
		InitializeComponent();
	}

    private async void Entrar_Clicked(object sender, EventArgs e)
    {
        // Aqui você poderia validar login
        await DisplayAlert("Login", "Login realizado com sucesso!", "OK");
    }

    private async void Cadastrar_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(CadastroPage));
    }

}