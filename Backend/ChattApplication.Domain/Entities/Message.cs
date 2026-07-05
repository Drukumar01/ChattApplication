namespace ChattApplication.Domain.Entities;



public class Message : BaseEntity
{
    public Guid ChatId { get; set; }
    public Guid SenderId { get; set; }
    public string Content { get; set; } = string.Empty;
    public MessageType Type { get; set; } = MessageType.Text;
    public string? MediaUrl { get; set; }
    public Guid? ReplyToId { get; set; }
    public bool IsRead { get; set; } = false;
    public DateTime? ReadAt { get; set; }


// Navigation properties
public Chat Chat { get; set; } = null!;
public User Sender { get; set; } = null!;
public Message? ReplyTo { get; set; }
public ICollection<MessageStatus> Statuses { get; set; } = new List<MessageStatus>();

}


public enum MessageType
{
    Text,
    Image,
    Video,
    Audio,
    File,
    System
}