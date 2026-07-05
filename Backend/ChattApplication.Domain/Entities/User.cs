namespace ChattApplication.Domain.Entities;



public class User : BaseEntity
{
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }
    public string? Bio { get; set; }
    public bool IsOnline { get; set; } = false;
    public DateTime? LastSeen { get; set; }
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiryTime { get; set; }


// Navigation properties
public ICollection<ChatMember> ChatMemberships { get; set; } = new List<ChatMember>();
public ICollection<Message> SentMessages { get; set; } = new List<Message>();
public ICollection<MessageStatus> MessageStatuses { get; set; } = new List<MessageStatus>();

// Computed
public string FullName => $"{FirstName} {LastName}".Trim();

}