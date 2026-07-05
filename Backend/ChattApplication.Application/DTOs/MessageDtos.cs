namespace ChattApplication.Application.DTOs;


public class MessageDto
{
    public Guid Id { get; set; }
    public Guid ChatId { get; set; }
    public Guid SenderId { get; set; }
    public string SenderName { get; set; } = string.Empty;
    public string? SenderAvatarUrl { get; set; }
    public string Content { get; set; } = string.Empty;
    public string Type { get; set; } = "Text";
    public string? MediaUrl { get; set; }
    public Guid? ReplyToId { get; set; }
    public string? ReplyToContent { get; set; }
    public string? ReplyToSenderName { get; set; }
    public bool IsRead { get; set; }
    public DateTime? ReadAt { get; set; }
    public List<MessageStatusDto> Statuses { get; set; } = new();
    public DateTime CreatedAt { get; set; }
}


public class SendMessageRequest
{
    public Guid ChatId { get; set; }
    public string Content { get; set; } = string.Empty;
    public string Type { get; set; } = "Text";
    public string? MediaUrl { get; set; }
    public Guid? ReplyToId { get; set; }
}


public class GetMessagesRequest
{
    public Guid ChatId { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 50;
}


public class MarkAsReadRequest
{
    public Guid ChatId { get; set; }
    public Guid MessageId { get; set; }
}


public class MessageStatusDto
{
    public Guid UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Status { get; set; } = "Sent";
    public DateTime? DeliveredAt { get; set; }
    public DateTime? ReadAt { get; set; }
}


public class PaginatedResponse<T>
{
    public List<T> Items { get; set; } = new();
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasPreviousPage => PageNumber > 1;
    public bool HasNextPage => PageNumber < TotalPages;
}