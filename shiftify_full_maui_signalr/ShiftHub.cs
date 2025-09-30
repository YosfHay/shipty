using Microsoft.AspNetCore.SignalR;

namespace Shiftify.Api.Hubs;

public class ShiftHub : Hub
{
    public async Task SendSwapRequest(int shiftId, string requestedBy)
    {
        await Clients.All.SendAsync("ReceiveSwapRequest", shiftId, requestedBy);
    }

    public async Task ApproveSwap(int shiftId, string approvedBy)
    {
        await Clients.All.SendAsync("SwapApproved", shiftId, approvedBy);
    }

    public async Task RejectSwap(int shiftId, string rejectedBy)
    {
        await Clients.All.SendAsync("SwapRejected", shiftId, rejectedBy);
    }
}
