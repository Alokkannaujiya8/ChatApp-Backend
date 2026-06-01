using Microsoft.AspNetCore.SignalR;
using Real_Time_Chat_Application.Application.Dtos;
using Real_Time_Chat_Application.Application.Interfaces;
using Real_Time_Chat_Application.Hubs;

namespace Real_Time_Chat_Application.Infrastructure.Realtime;

public class SignalRChatNotificationService(IHubContext<ChatHub> hub) : IChatNotificationService
{
    public Task SendDirectMessageAsync(int senderId, int recipientId, MessageDto message) =>
        hub.Clients.Users(senderId.ToString(), recipientId.ToString()).SendAsync("ReceiveDirectMessage", message);

    public Task SendGroupMessageAsync(int groupId, MessageDto message) =>
        hub.Clients.Group($"group-{groupId}").SendAsync("ReceiveGroupMessage", message);
}
