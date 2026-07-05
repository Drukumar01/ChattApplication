using ChattApplication.Application.DTOs;



namespace ChattApplication.Application.Interfaces;


public interface IUserService
{
    Task<UserDto> GetUserByIdAsync(Guid id);
    Task<UserDto> UpdateUserAsync(Guid id, UpdateUserRequest request);
    Task<IEnumerable<UserDto>> SearchUsersAsync(string searchTerm);
    Task<IEnumerable<UserDto>> GetOnlineUsersAsync();
    Task UpdateOnlineStatusAsync(Guid userId, bool isOnline);
}