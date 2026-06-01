using ChatApp.Application.Common;
using ChatApp.Application.Dtos;
using ChatApp.Application.Interfaces;
using ChatApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ChatApp.Application.Services;

public class MessageService(IChatDbContext db, IChatNotificationService notifications)
{
    public async Task<IReadOnlyList<MessageDto>> GetDirectHistoryAsync(int currentUserId, int userId) =>
        await db.Messages
            .Include(message => message.Sender)
            .Where(message => message.GroupId == null &&
                ((message.SenderId == currentUserId && message.RecipientId == userId) ||
                 (message.SenderId == userId && message.RecipientId == currentUserId)))
            .OrderBy(message => message.SentAt)
            .Select(message => ToDto(message))
            .ToListAsync();

    public async Task<ServiceResult<IReadOnlyList<MessageDto>>> GetGroupHistoryAsync(int currentUserId, int groupId)
    {
        var isMember = await db.GroupMembers.AnyAsync(member => member.GroupId == groupId && member.UserId == currentUserId);
        if (!isMember)
        {
            return ServiceResult<IReadOnlyList<MessageDto>>.Forbidden();
        }

        var messages = await db.Messages
            .Include(message => message.Sender)
            .Where(message => message.GroupId == groupId)
            .OrderBy(message => message.SentAt)
            .Select(message => ToDto(message))
            .ToListAsync();

        return ServiceResult<IReadOnlyList<MessageDto>>.Success(messages);
    }

    public async Task<ServiceResult<MessageDto>> SendDirectMessageAsync(int currentUserId, SendDirectMessageRequest request)
    {
        var sender = await db.Users.FindAsync(currentUserId);
        if (sender is null)
        {
            return ServiceResult<MessageDto>.Unauthorized("User is not authenticated.");
        }

        if (!await db.Users.AnyAsync(user => user.Id == request.RecipientId))
        {
            return ServiceResult<MessageDto>.NotFound("Recipient not found.");
        }

        if (string.IsNullOrWhiteSpace(request.Content) && string.IsNullOrWhiteSpace(request.AttachmentUrl))
        {
            return ServiceResult<MessageDto>.BadRequest("Message content is required.");
        }

        var message = new ChatMessage
        {
            SenderId = currentUserId,
            RecipientId = request.RecipientId,
            Content = request.Content.Trim(),
            AttachmentUrl = request.AttachmentUrl,
            AttachmentType = request.AttachmentType
        };

        db.Messages.Add(message);
        await db.SaveChangesAsync();

        message.Sender = sender;
        var dto = ToDto(message);
        await notifications.SendDirectMessageAsync(currentUserId, request.RecipientId, dto);

        return ServiceResult<MessageDto>.Success(dto);
    }

    public async Task<ServiceResult<MessageDto>> SendGroupMessageAsync(int currentUserId, SendGroupMessageRequest request)
    {
        var isMember = await db.GroupMembers.AnyAsync(member => member.GroupId == request.GroupId && member.UserId == currentUserId);
        if (!isMember)
        {
            return ServiceResult<MessageDto>.Forbidden();
        }

        if (string.IsNullOrWhiteSpace(request.Content) && string.IsNullOrWhiteSpace(request.AttachmentUrl))
        {
            return ServiceResult<MessageDto>.BadRequest("Message content is required.");
        }

        var sender = await db.Users.FindAsync(currentUserId);
        var message = new ChatMessage
        {
            SenderId = currentUserId,
            GroupId = request.GroupId,
            Content = request.Content.Trim(),
            AttachmentUrl = request.AttachmentUrl,
            AttachmentType = request.AttachmentType
        };

        db.Messages.Add(message);
        await db.SaveChangesAsync();

        message.Sender = sender;
        var dto = ToDto(message);
        await notifications.SendGroupMessageAsync(request.GroupId, dto);

        return ServiceResult<MessageDto>.Success(dto);
    }

    private static MessageDto ToDto(ChatMessage message) =>
        new(
            message.Id,
            message.SenderId,
            message.Sender?.UserName ?? "Unknown",
            message.RecipientId,
            message.GroupId,
            message.Content,
            message.AttachmentUrl,
            message.AttachmentType,
            message.SentAt,
            message.IsRead,
            message.ReadAt);

    public async Task<ServiceResult<int>> MarkDirectMessagesAsReadAsync(int currentUserId, int senderId)
    {
        var unreadMessages = await db.Messages
            .Where(message => message.GroupId == null &&
                message.SenderId == senderId &&
                message.RecipientId == currentUserId &&
                !message.IsRead)
            .ToListAsync();

        foreach (var message in unreadMessages)
        {
            message.IsRead = true;
            message.ReadAt = DateTime.UtcNow;
        }

        await db.SaveChangesAsync();
        return ServiceResult<int>.Success(unreadMessages.Count);
    }
}
