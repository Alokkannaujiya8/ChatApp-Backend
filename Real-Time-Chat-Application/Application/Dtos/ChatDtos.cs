namespace Real_Time_Chat_Application.Application.Dtos;

public record SendDirectMessageRequest(int RecipientId, string Content);
public record SendGroupMessageRequest(int GroupId, string Content);
public record MessageDto(
    int Id,
    int SenderId,
    string SenderName,
    int? RecipientId,
    int? GroupId,
    string Content,
    DateTime SentAt,
    bool IsRead);

public record CreateGroupRequest(string Name, string? Description, int[] MemberIds);
public record AddGroupMemberRequest(int UserId);
public record GroupDto(int Id, string Name, string? Description, int MemberCount, DateTime CreatedAt);
