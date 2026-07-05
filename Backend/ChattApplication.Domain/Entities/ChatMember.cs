namespace ChattApplication.Domain.Entities;



public class ChatMember : BaseEntity
{
    public Guid ChatId { get; set; }
    public Guid UserId { get; set; }
    public string Role { get; set; } = "Member";
    public bool IsPinned { get; set; }

    public bool IsArchived { get; set; }

    public bool IsMuted { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsFavorite { get; set; }

    public DateTime? ArchivedAt { get; set; }

    public DateTime? PinnedAt { get; set; }


// Navigation properties
public Chat Chat { get; set; } = null!;
public User User { get; set; } = null!;

}