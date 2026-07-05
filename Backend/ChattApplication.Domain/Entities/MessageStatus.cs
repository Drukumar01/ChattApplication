namespace ChattApplication.Domain.Entities;



public class MessageStatus : BaseEntity
{
    public Guid MessageId { get; set; }
    public Guid UserId { get; set; }
    public MessageStatusType Status { get; set; } = MessageStatusType.Sent;
    public DateTime? DeliveredAt { get; set; }
    public DateTime? ReadAt { get; set; }


// Navigation properties
public Message Message { get; set; } = null!;
public User User { get; set; } = null!;

}


public enum MessageStatusType
{
    Sent,
    Delivered,
    Read
}