using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Real_Time_Chat_Application.Infrastructure.Persistence;

namespace Real_Time_Chat_Application.Hubs;

[Authorize]
public class ChatHub(ChatDbContext db) : Hub
{
    public override async Task OnConnectedAsync()
    {
        var userId = GetUserId();
        var user = await db.Users.FindAsync(userId);
        if (user is not null)
        {
            user.IsOnline = true;
            user.LastSeenAt = DateTime.UtcNow;
            await db.SaveChangesAsync();
            await Clients.All.SendAsync("UserOnline", userId);
        }

        var groupIds = await db.GroupMembers
            .Where(member => member.UserId == userId)
            .Select(member => member.GroupId)
            .ToListAsync();

        foreach (var groupId in groupIds)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"group-{groupId}");
        }

        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var userId = GetUserId();
        var user = await db.Users.FindAsync(userId);
        if (user is not null)
        {
            user.IsOnline = false;
            user.LastSeenAt = DateTime.UtcNow;
            await db.SaveChangesAsync();
            await Clients.All.SendAsync("UserOffline", userId);
        }

        await base.OnDisconnectedAsync(exception);
    }

    public Task TypingDirect(int recipientId) =>
        Clients.User(recipientId.ToString()).SendAsync("UserTyping", GetUserId());

    private int GetUserId() => int.Parse(Context.User!.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
