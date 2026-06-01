using ChatApp.Application.Dtos;

namespace ChatApp.Application.Interfaces;

public interface IChatNotificationService
{
    Task SendDirectMessageAsync(int senderId, int recipientId, MessageDto message);
    Task SendGroupMessageAsync(int groupId, MessageDto message);
}
