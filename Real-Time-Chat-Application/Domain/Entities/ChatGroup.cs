namespace Real_Time_Chat_Application.Domain.Entities;

public class ChatGroup
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int CreatedByUserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public AppUser? CreatedByUser { get; set; }
    public ICollection<ChatGroupMember> Members { get; set; } = new List<ChatGroupMember>();
    public ICollection<ChatMessage> Messages { get; set; } = new List<ChatMessage>();
}
