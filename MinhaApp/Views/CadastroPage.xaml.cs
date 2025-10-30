using Microsoft.Maui.Controls;
namespace MinhaApp.Views;

public partial class CadastroPage : ContentPage
{
	public CadastroPage()
	{
		InitializeComponent();
	}

    private async void Cadastrar_Clicked(object sender, EventArgs e)
    {
   
        await Shell.Current.GoToAsync(nameof(SucessoPage));
    }

    private async void Cancelar_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}