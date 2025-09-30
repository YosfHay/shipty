using Microsoft.Maui.Controls;

namespace Shiftify.Mobile;

public partial class LoginPage : ContentPage
{
    private readonly ApiService _api;
    public LoginPage(ApiService api)
    {
        InitializeComponent();
        _api = api;
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        try
        {
            await _api.LoginAsync(EmailEntry.Text, PasswordEntry.Text);
            await Navigation.PushAsync(new MainPage(_api));
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new RegisterPage(_api));
    }
}
