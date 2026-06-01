namespace Real_Time_Chat_Application.Domain.Entities;

public class ChatGroupMember
{
    public int Id { get; set; }
    public int GroupId { get; set; }
    public int UserId { get; set; }
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;

    public ChatGroup? Group { get; set; }
    public AppUser? User { get; set; }
}
