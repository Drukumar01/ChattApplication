using ChattApplication.Application.DTOs;



namespace ChattApplication.Application.Interfaces;


public interface IMessageService
{
    Task<MessageDto> SendMessageAsync(SendMessageRequest request, Guid senderId);
    Task<PaginatedResponse<MessageDto>> GetChatMessagesAsync(Guid chatId, Guid userId, int pageNumber = 1, int pageSize = 50);
    Task MarkAsReadAsync(Guid messageId, Guid userId);
    Task<int> GetUnreadCountAsync(Guid chatId, Guid userId);
    Task DeleteMessageAsync(Guid messageId, Guid userId);
}