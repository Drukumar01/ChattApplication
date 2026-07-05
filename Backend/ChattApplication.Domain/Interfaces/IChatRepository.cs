using ChattApplication.Domain.Entities;



namespace ChattApplication.Domain.Interfaces;


public interface IChatRepository : IRepository<Chat>
{
    Task<Chat?> GetChatWithMembersAsync(Guid chatId);
    Task<Chat?> GetChatWithMessagesAsync(Guid chatId, int pageNumber = 1, int pageSize = 50);
    Task<IEnumerable<Chat>> GetUserChatsAsync(Guid userId);
    Task<Chat?> GetPrivateChatBetweenUsersAsync(Guid userId1, Guid userId2);
    Task<bool> IsUserInChatAsync(Guid userId, Guid chatId);
    Task<ChatMember?> GetChatMemberAsync(Guid chatId, Guid userId);
}