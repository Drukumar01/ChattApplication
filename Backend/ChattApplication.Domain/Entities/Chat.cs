namespace ChattApplication.Domain.Entities;



public class Chat : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public bool IsGroupChat { get; set; } = false;
    public Guid? GroupAdminId { get; set; }
    public string? GroupImage { get; set; }
    public string? Description { get; set; }


// Navigation properties
public User? GroupAdmin { get; set; }
public ICollection<ChatMember> Members { get; set; } = new List<ChatMember>();
public ICollection<Message> Messages { get; set; } = new List<Message>();

}