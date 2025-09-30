using Microsoft.Maui.Controls;

namespace Shiftify.Mobile;

public partial class RegisterPage : ContentPage
{
    private readonly ApiService _api;
    public RegisterPage(ApiService api)
    {
        InitializeComponent();
        _api = api;
    }

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        // For demo, just navigate back to login
        await DisplayAlert("Info", "Demo register successful", "OK");
        await Navigation.PopAsync();
    }
}
