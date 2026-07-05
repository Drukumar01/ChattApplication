using ChattApplication.Domain.Interfaces;
using ChattApplication.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Storage;



namespace ChattApplication.Infrastructure.Repositories;


public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    private IDbContextTransaction? _transaction;


public IUserRepository Users { get; }
public IChatRepository Chats { get; }
public IMessageRepository Messages { get; }

public UnitOfWork(AppDbContext context)
{
    _context = context;
    Users = new UserRepository(_context);
    Chats = new ChatRepository(_context);
    Messages = new MessageRepository(_context);
}

public async Task<int> SaveChangesAsync()
    => await _context.SaveChangesAsync();

public async Task BeginTransactionAsync()
    => _transaction = await _context.Database.BeginTransactionAsync();

public async Task CommitTransactionAsync()
{
    if (_transaction is not null)
    {
        await _transaction.CommitAsync();
        await _transaction.DisposeAsync();
        _transaction = null;
    }
}

public async Task RollbackTransactionAsync()
{
    if (_transaction is not null)
    {
        await _transaction.RollbackAsync();
        await _transaction.DisposeAsync();
        _transaction = null;
    }
}

public void Dispose()
{
    _transaction?.Dispose();
    _context.Dispose();
}

}