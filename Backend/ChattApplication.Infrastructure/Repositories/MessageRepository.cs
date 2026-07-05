using ChattApplication.Domain.Entities;
using ChattApplication.Domain.Interfaces;
using ChattApplication.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;



namespace ChattApplication.Infrastructure.Repositories;


public class MessageRepository : GenericRepository<Message>, IMessageRepository
{
    public MessageRepository(AppDbContext context) : base(context) { }


public async Task<IEnumerable<Message>> GetChatMessagesAsync(Guid chatId, int pageNumber = 1, int pageSize = 50)
    => await _dbSet
        .Include(m => m.Sender)
        .Include(m => m.Statuses)
            .ThenInclude(s => s.User)
        .Include(m => m.ReplyTo)
        .Where(m => m.ChatId == chatId)
        .OrderByDescending(m => m.CreatedAt)
        .Skip((pageNumber - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();

public async Task<Message?> GetMessageWithStatusesAsync(Guid messageId)
    => await _dbSet
        .Include(m => m.Sender)
        .Include(m => m.Statuses)
            .ThenInclude(s => s.User)
        .Include(m => m.ReplyTo)
            .ThenInclude(r => r!.Sender)
        .FirstOrDefaultAsync(m => m.Id == messageId);

public async Task MarkAsReadAsync(Guid messageId, Guid userId)
{
    var existing = await _context.MessageStatuses
        .FirstOrDefaultAsync(ms => ms.MessageId == messageId && ms.UserId == userId);

    if (existing is null)
    {
        await _context.MessageStatuses.AddAsync(new MessageStatus
        {
            MessageId = messageId,
            UserId = userId,
            Status = MessageStatusType.Read,
            ReadAt = DateTime.UtcNow,
            DeliveredAt = DateTime.UtcNow
        });
    }
    else if (existing.Status != MessageStatusType.Read)
    {
        existing.Status = MessageStatusType.Read;
        existing.ReadAt = DateTime.UtcNow;
        if (existing.DeliveredAt is null)
            existing.DeliveredAt = DateTime.UtcNow;
        _context.MessageStatuses.Update(existing);
    }
}

public async Task<int> GetUnreadCountAsync(Guid chatId, Guid userId)
    => await _dbSet
        .Where(m => m.ChatId == chatId && m.SenderId != userId && !m.IsDeleted)
        .CountAsync(m => !m.Statuses.Any(s => s.UserId == userId && s.Status == MessageStatusType.Read));

}