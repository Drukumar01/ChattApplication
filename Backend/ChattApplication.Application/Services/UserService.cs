using AutoMapper;
using ChattApplication.Application.DTOs;
using ChattApplication.Application.Interfaces;
using ChattApplication.Domain.Entities;
using ChattApplication.Domain.Exceptions;
using ChattApplication.Domain.Interfaces;



namespace ChattApplication.Application.Services;


public class UserService : IUserService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;


public UserService(IUnitOfWork unitOfWork, IMapper mapper)
{
    _unitOfWork = unitOfWork;
    _mapper = mapper;
}

public async Task<UserDto> GetUserByIdAsync(Guid id)
{
    var user = await _unitOfWork.Users.GetByIdAsync(id)
        ?? throw new NotFoundException(nameof(User), id);
    return _mapper.Map<UserDto>(user);
}

public async Task<UserDto> UpdateUserAsync(Guid id, UpdateUserRequest request)
{
    var user = await _unitOfWork.Users.GetByIdAsync(id)
        ?? throw new NotFoundException(nameof(User), id);

    user.FirstName = request.FirstName;
    user.LastName = request.LastName;
    user.Bio = request.Bio;
    user.AvatarUrl = request.AvatarUrl;

    _unitOfWork.Users.Update(user);
    await _unitOfWork.SaveChangesAsync();

    return _mapper.Map<UserDto>(user);
}

public async Task<IEnumerable<UserDto>> SearchUsersAsync(string searchTerm)
{
    var users = await _unitOfWork.Users.SearchUsersAsync(searchTerm);
    return _mapper.Map<IEnumerable<UserDto>>(users);
}

public async Task<IEnumerable<UserDto>> GetOnlineUsersAsync()
{
    var users = await _unitOfWork.Users.GetOnlineUsersAsync();
    return _mapper.Map<IEnumerable<UserDto>>(users);
}

public async Task UpdateOnlineStatusAsync(Guid userId, bool isOnline)
{
    var user = await _unitOfWork.Users.GetByIdAsync(userId)
        ?? throw new NotFoundException(nameof(User), userId);

    user.IsOnline = isOnline;
    user.LastSeen = DateTime.UtcNow;

    _unitOfWork.Users.Update(user);
    await _unitOfWork.SaveChangesAsync();
}

}