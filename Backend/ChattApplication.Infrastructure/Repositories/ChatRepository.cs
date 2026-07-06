using ChattApplication.Domain.Entities;
using ChattApplication.Domain.Interfaces;
using ChattApplication.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;



namespace ChattApplication.Infrastructure.Repositories;


public class ChatRepository : GenericRepository<Chat>, IChatRepository
{
    public ChatRepository(AppDbContext context) : base(context) { }


public async Task<Chat?> GetChatWithMembersAsync(Guid chatId)
    => await _dbSet
        .Include(c => c.Members)
            .ThenInclude(m => m.User)
        .Include(c => c.GroupAdmin)
        .FirstOrDefaultAsync(c => c.Id == chatId);

public async Task<Chat?> GetChatWithMessagesAsync(
    Guid chatId,
    int pageNumber = 1,
    int pageSize = 50)
{
    return await _dbSet
        .Include(c => c.Messages
            .OrderBy(m => m.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize))
            .ThenInclude(m => m.Sender)

        .Include(c => c.Messages
            .OrderBy(m => m.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize))
            .ThenInclude(m => m.Statuses)
                .ThenInclude(s => s.User)

        .FirstOrDefaultAsync(c => c.Id == chatId);
}
public async Task<IEnumerable<Chat>> GetUserChatsAsync(Guid userId)
{
    var members = await _context.ChatMembers
        .Where(cm => cm.UserId == userId && !cm.IsDeleted)
        .Include(cm => cm.Chat)
            .ThenInclude(c => c.Members)
                .ThenInclude(m => m.User)
        .Include(cm => cm.Chat)
            .ThenInclude(c => c.Messages.OrderByDescending(x => x.CreatedAt).Take(1))
                .ThenInclude(m => m.Sender)
        .OrderByDescending(cm => cm.IsPinned)
        .ThenByDescending(cm => cm.PinnedAt)
        .ThenByDescending(cm => cm.Chat.UpdatedAt)
        .ToListAsync();

    foreach (var member in members)
    {
        var chat = member.Chat;

        // Current user's ChatMember ko update karo
        var current = chat.Members.FirstOrDefault(x => x.UserId == userId);

        if (current != null)
        {
            current.IsPinned = member.IsPinned;
            current.IsArchived = member.IsArchived;
            current.PinnedAt = member.PinnedAt;
            current.ArchivedAt = member.ArchivedAt;
        }
    }

    return members.Select(x => x.Chat).ToList();
}

public async Task<Chat?> GetPrivateChatBetweenUsersAsync(Guid userId1, Guid userId2)
    => await _context.ChatMembers
        .Where(cm => cm.UserId == userId1)
        .Select(cm => cm.ChatId)
        .Intersect(
            _context.ChatMembers
                .Where(cm => cm.UserId == userId2)
                .Select(cm => cm.ChatId)
        )
        .Select(chatId => _dbSet.FirstOrDefault(c => c.Id == chatId && !c.IsGroupChat))
        .FirstOrDefaultAsync(c => c != null);

public async Task<bool> IsUserInChatAsync(Guid userId, Guid chatId)
    => await _context.ChatMembers
        .AnyAsync(cm => cm.UserId == userId && cm.ChatId == chatId);

public async Task<ChatMember?> GetChatMemberAsync(Guid chatId, Guid userId)
{
    return await _context.ChatMembers
        .FirstOrDefaultAsync(x =>
            x.ChatId == chatId &&
            x.UserId == userId);
}
}