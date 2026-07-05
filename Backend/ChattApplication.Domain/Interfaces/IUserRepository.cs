using ChattApplication.Domain.Entities;



namespace ChattApplication.Domain.Interfaces;


public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetByUserNameAsync(string userName);
    Task<IEnumerable<User>> SearchUsersAsync(string searchTerm);
    Task<IEnumerable<User>> GetOnlineUsersAsync();
}