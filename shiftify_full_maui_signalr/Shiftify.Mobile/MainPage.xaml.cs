using Microsoft.Maui.Controls;
using System.Linq;

namespace Shiftify.Mobile;

public partial class MainPage : ContentPage
{
    private readonly ApiService _api;
    public MainPage(ApiService api)
    {
        InitializeComponent();
        _api = api;
        LoadShifts();
    }

    private async void OnLoadShiftsClicked(object sender, EventArgs e) => await LoadShifts();

    private async Task LoadShifts()
    {
        try
        {
            var shifts = await _api.GetShiftsAsync();
            ShiftsCollection.ItemsSource = shifts.Select(i => new {
                i.Id,
                i.Position,
                Start = i.Start.ToLocalTime().ToString(),
                End = i.End.ToLocalTime().ToString(),
                AssignedUserName = i.AssignedUser?.Name ?? "-"
            }).ToList();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    private async void OnUserPageClicked(object sender, EventArgs e) => await Navigation.PushAsync(new UserPage(_api));

    private async void OnProductsPageClicked(object sender, EventArgs e) => await Navigation.PushAsync(new ProductsPage(_api));

    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        await _api.LogoutAsync();
        await Navigation.PopToRootAsync();
    }
}

// SignalR integration demo
private SignalRService _signalR;
protected override async void OnAppearing()
{
    base.OnAppearing();
    _signalR = new SignalRService();
    _signalR.SwapRequestReceived += (shiftId, requestedBy) => Device.BeginInvokeOnMainThread(async () =>
    {
        await DisplayAlert("Swap Request", $"Shift {shiftId} swap requested by {requestedBy}", "OK");
    });
    _signalR.SwapApprovedReceived += (shiftId, approvedBy) => Device.BeginInvokeOnMainThread(async () =>
    {
        await DisplayAlert("Swap Approved", $"Shift {shiftId} approved by {approvedBy}", "OK");
    });
    _signalR.SwapRejectedReceived += (shiftId, rejectedBy) => Device.BeginInvokeOnMainThread(async () =>
    {
        await DisplayAlert("Swap Rejected", $"Shift {shiftId} rejected by {rejectedBy}", "OK");
    });

    await _signalR.StartAsync();
}

private async void OnRequestSwapClicked(object sender, EventArgs e)
{
    // Demo request for selected shift (pick first if any)
    if (ShiftsCollection.ItemsSource is System.Collections.IList list && list.Count>0)
    {
        dynamic first = list[0];
        await _signalR.SendSwapRequest(first.Id);
        await DisplayAlert("Swap Sent", $"Request for shift {first.Id} sent", "OK");
    }
}
