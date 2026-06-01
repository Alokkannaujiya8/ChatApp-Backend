using ChatApp.API.Hubs;
using ChatApp.Application.Dtos;
using ChatApp.Application.Interfaces;
using Microsoft.AspNetCore.SignalR;

namespace ChatApp.API.Realtime;

public class SignalRChatNotificationService(IHubContext<ChatHub> hub) : IChatNotificationService
{
    public Task SendDirectMessageAsync(int senderId, int recipientId, MessageDto message) =>
        hub.Clients.Users(senderId.ToString(), recipientId.ToString()).SendAsync("ReceiveDirectMessage", message);

    public Task SendGroupMessageAsync(int groupId, MessageDto message) =>
        hub.Clients.Group($"group-{groupId}").SendAsync("ReceiveGroupMessage", message);
}
