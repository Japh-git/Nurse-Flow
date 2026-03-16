using Microsoft.AspNetCore.SignalR;

namespace NurseQ.Infrastructure.Hubs;

public class QueueHub : Hub
{
    public async Task JoinWaitingRoom()
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, "WaitingRoom");
    }

    public async Task JoinNursePanel()
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, "NursePanel");
    }
}
