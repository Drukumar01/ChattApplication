using ChattApplication.Application.DTOs;



namespace ChattApplication.Application.Interfaces;


public interface IChatService
{
    Task<ChatDto> CreateChatAsync(CreateChatRequest request, Guid currentUserId);
    Task<ChatDto> GetChatByIdAsync(Guid chatId, Guid currentUserId);
    Task<IEnumerable<ChatDto>> GetUserChatsAsync(Guid userId);
    Task<ChatDto> UpdateChatAsync(Guid chatId, UpdateChatRequest request, Guid currentUserId);
    Task DeleteChatAsync(Guid chatId, Guid currentUserId);
    Task<ChatDto> AddMemberAsync(Guid chatId, AddMemberRequest request, Guid currentUserId);
    Task RemoveMemberAsync(Guid chatId, RemoveMemberRequest request, Guid currentUserId);
    Task LeaveChatAsync(Guid chatId, Guid currentUserId);
    Task ArchiveChatAsync(Guid chatId, Guid currentUserId);
    Task PinChatAsync(Guid chatId, Guid currentUserId);
    Task DeleteForMeAsync(Guid chatId, Guid currentUserId);
}