using ChattApplication.Domain.Entities;
using ChattApplication.Domain.Interfaces;
using ChattApplication.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;



namespace ChattApplication.Infrastructure.Repositories;


public class UserRepository : GenericRepository<User>, IUserRepository
{
    public UserRepository(AppDbContext context) : base(context) { }


public async Task<User?> GetByEmailAsync(string email)
    => await _dbSet.FirstOrDefaultAsync(u => u.Email == email.ToLowerInvariant());

public async Task<User?> GetByUserNameAsync(string userName)
    => await _dbSet.FirstOrDefaultAsync(u => u.UserName.ToLower() == userName.ToLowerInvariant());

public async Task<IEnumerable<User>> SearchUsersAsync(string searchTerm)
{
    var term = searchTerm.ToLowerInvariant();
    return await _dbSet
        .Where(u => u.UserName.ToLower().Contains(term) ||
                    u.FirstName.ToLower().Contains(term) ||
                    u.LastName.ToLower().Contains(term) ||
                    u.Email.ToLower().Contains(term))
        .Take(20)
        .ToListAsync();
}

public async Task<IEnumerable<User>> GetOnlineUsersAsync()
    => await _dbSet.Where(u => u.IsOnline).ToListAsync();

}