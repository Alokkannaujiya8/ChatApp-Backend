namespace ChatApp.Application.Dtos;

public record SendDirectMessageRequest(int RecipientId, string Content, string? AttachmentUrl = null, string? AttachmentType = null);
public record SendGroupMessageRequest(int GroupId, string Content, string? AttachmentUrl = null, string? AttachmentType = null);
public record MessageDto(
    int Id,
    int SenderId,
    string SenderName,
    int? RecipientId,
    int? GroupId,
    string Content,
    string? AttachmentUrl,
    string? AttachmentType,
    DateTime SentAt,
    bool IsRead,
    DateTime? ReadAt);

public record CreateGroupRequest(string Name, string? Description, int[] MemberIds);
public record AddGroupMemberRequest(int UserId);
public record GroupDto(int Id, string Name, string? Description, int MemberCount, DateTime CreatedAt);
