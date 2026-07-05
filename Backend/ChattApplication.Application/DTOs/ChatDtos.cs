namespace ChattApplication.Application.DTOs;



public class ChatDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsGroupChat { get; set; }
    public Guid? GroupAdminId { get; set; }
    public string? GroupImage { get; set; }
    public string? Description { get; set; }
    public bool IsPinned { get; set; }
    public bool IsArchived { get; set; }
    public DateTime? PinnedAt { get; set; }
    public DateTime? ArchivedAt { get; set; }
    public List<UserDto> Members { get; set; } = new();
    public MessageDto? LastMessage { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}


public class CreateChatRequest
{
    public string? Name { get; set; }
    public bool IsGroupChat { get; set; }
    public List<Guid> MemberIds { get; set; } = new();
}


public class UpdateChatRequest
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public string? GroupImage { get; set; }
}


public class AddMemberRequest
{
    public Guid UserId { get; set; }
}


public class RemoveMemberRequest
{
    public Guid UserId { get; set; }
}