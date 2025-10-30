using Microsoft.Maui.Controls;
namespace MinhaApp.Views;

public partial class SucessoPage : ContentPage
{
	public SucessoPage()
	{
		InitializeComponent();
	}

    private async void Voltar_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}