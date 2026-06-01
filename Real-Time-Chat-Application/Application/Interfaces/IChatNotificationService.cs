using Real_Time_Chat_Application.Application.Dtos;

namespace Real_Time_Chat_Application.Application.Interfaces;

public interface IChatNotificationService
{
    Task SendDirectMessageAsync(int senderId, int recipientId, MessageDto message);
    Task SendGroupMessageAsync(int groupId, MessageDto message);
}
