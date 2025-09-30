using Microsoft.Maui.Controls;

namespace Shiftify.Mobile;

public partial class ProductsPage : ContentPage
{
    private readonly ApiService _api;
    public ProductsPage(ApiService api)
    {
        InitializeComponent();
        _api = api;
        LoadProducts();
    }

    private async void LoadProducts()
    {
        // For demo, placeholder products
        ProductsCollection.ItemsSource = new [] {
            new { Name="Milk", Price="$5" },
            new { Name="Bread", Price="$3" },
            new { Name="Eggs", Price="$7" }
        };
    }

    private async void OnBackClicked(object sender, EventArgs e) => await Navigation.PopAsync();
}
