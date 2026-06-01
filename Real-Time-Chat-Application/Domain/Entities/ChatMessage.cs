namespace Real_Time_Chat_Application.Domain.Entities;

public class ChatMessage
{
    public int Id { get; set; }
    public int SenderId { get; set; }
    public int? RecipientId { get; set; }
    public int? GroupId { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime SentAt { get; set; } = DateTime.UtcNow;
    public bool IsRead { get; set; }

    public AppUser? Sender { get; set; }
    public AppUser? Recipient { get; set; }
    public ChatGroup? Group { get; set; }
}
