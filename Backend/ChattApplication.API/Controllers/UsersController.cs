using ChattApplication.Application.DTOs;
using ChattApplication.Application.Helpers;
using ChattApplication.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;



namespace ChattApplication.API.Controllers;


[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ICurrentUserService _currentUserService;


public UsersController(IUserService userService, ICurrentUserService currentUserService)
{
    _userService = userService;
    _currentUserService = currentUserService;
}

[HttpGet("me")]
public async Task<ActionResult<ApiResponse<UserDto>>> GetCurrentUser()
{
    var user = await _userService.GetUserByIdAsync(_currentUserService.UserId);
    return Ok(ApiResponse<UserDto>.SuccessResponse(user));
}

[HttpGet("{id:guid}")]
public async Task<ActionResult<ApiResponse<UserDto>>> GetUserById(Guid id)
{
    var user = await _userService.GetUserByIdAsync(id);
    return Ok(ApiResponse<UserDto>.SuccessResponse(user));
}

[HttpPut("me")]
public async Task<ActionResult<ApiResponse<UserDto>>> UpdateProfile([FromBody] UpdateUserRequest request)
{
    var user = await _userService.UpdateUserAsync(_currentUserService.UserId, request);
    return Ok(ApiResponse<UserDto>.SuccessResponse(user, "Profile updated successfully."));
}

[HttpGet("search")]
public async Task<ActionResult<ApiResponse<IEnumerable<UserDto>>>> SearchUsers([FromQuery] string term)
{
    var users = await _userService.SearchUsersAsync(term);
    return Ok(ApiResponse<IEnumerable<UserDto>>.SuccessResponse(users));
}

[HttpGet("online")]
public async Task<ActionResult<ApiResponse<IEnumerable<UserDto>>>> GetOnlineUsers()
{
    var users = await _userService.GetOnlineUsersAsync();
    return Ok(ApiResponse<IEnumerable<UserDto>>.SuccessResponse(users));
}

}