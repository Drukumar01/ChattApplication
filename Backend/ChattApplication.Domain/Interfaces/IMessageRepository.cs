using ChattApplication.Domain.Entities;



namespace ChattApplication.Domain.Interfaces;


public interface IMessageRepository : IRepository<Message>
{
    Task<IEnumerable<Message>> GetChatMessagesAsync(Guid chatId, int pageNumber = 1, int pageSize = 50);
    Task<Message?> GetMessageWithStatusesAsync(Guid messageId);
    Task MarkAsReadAsync(Guid messageId, Guid userId);
    Task<int> GetUnreadCountAsync(Guid chatId, Guid userId);
}