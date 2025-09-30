using Microsoft.AspNetCore.SignalR.Client;

namespace Shiftify.Mobile;

public class SignalRService
{
    private HubConnection _connection;

    public event Action<int,string>? SwapRequestReceived;
    public event Action<int,string>? SwapApprovedReceived;
    public event Action<int,string>? SwapRejectedReceived;

    public SignalRService()
    {
        _connection = new HubConnectionBuilder()
            .WithUrl("https://10.0.2.2:5001/shifthub")
            .WithAutomaticReconnect()
            .Build();

        _connection.On<int,string>("ReceiveSwapRequest", (shiftId, requestedBy) =>
        {
            SwapRequestReceived?.Invoke(shiftId, requestedBy);
        });

        _connection.On<int,string>("SwapApproved", (shiftId, approvedBy) =>
        {
            SwapApprovedReceived?.Invoke(shiftId, approvedBy);
        });

        _connection.On<int,string>("SwapRejected", (shiftId, rejectedBy) =>
        {
            SwapRejectedReceived?.Invoke(shiftId, rejectedBy);
        });
    }

    public async Task StartAsync() => await _connection.StartAsync();
    public async Task StopAsync() => await _connection.StopAsync();
    public async Task SendSwapRequest(int shiftId) => await _connection.SendAsync("SendSwapRequest", shiftId, "DemoUser");
    public async Task ApproveSwap(int shiftId) => await _connection.SendAsync("ApproveSwap", shiftId, "DemoManager");
    public async Task RejectSwap(int shiftId) => await _connection.SendAsync("RejectSwap", shiftId, "DemoManager");
}
