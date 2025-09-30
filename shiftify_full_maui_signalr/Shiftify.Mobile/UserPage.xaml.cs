using Microsoft.Maui.Controls;

namespace Shiftify.Mobile;

public partial class UserPage : ContentPage
{
    private readonly ApiService _api;
    public UserPage(ApiService api)
    {
        InitializeComponent();
        _api = api;
    }

    private async void OnBackClicked(object sender, EventArgs e) => await Navigation.PopAsync();
}
