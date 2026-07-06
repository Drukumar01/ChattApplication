using ChattApplication.Application.DTOs;
using ChattApplication.Application.Interfaces;
using ChattApplication.Application.Helpers;
using Microsoft.AspNetCore.Authorization;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;



namespace ChattApplication.API.Controllers;


[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IValidator<RegisterRequest> _registerValidator;
    private readonly IValidator<LoginRequest> _loginValidator;


public AuthController(
    IAuthService authService,
    IValidator<RegisterRequest> registerValidator,
    IValidator<LoginRequest> loginValidator)
{
    _authService = authService;
    _registerValidator = registerValidator;
    _loginValidator = loginValidator;
}

[AllowAnonymous] 
[HttpPost("register")]
public async Task<ActionResult<ApiResponse<AuthResponse>>> Register([FromBody] RegisterRequest request)
{
    var validationResult = await _registerValidator.ValidateAsync(request);
    if (!validationResult.IsValid)
        return BadRequest(ApiResponse<AuthResponse>.FailureResponse("Validation failed.", validationResult.Errors.Select(e => e.ErrorMessage).ToList()));

    var result = await _authService.RegisterAsync(request);
    return Ok(ApiResponse<AuthResponse>.SuccessResponse(result, "Registration successful."));
}

[AllowAnonymous] 
[HttpPost("login")]
public async Task<ActionResult<ApiResponse<AuthResponse>>> Login([FromBody] LoginRequest request)
{
    var validationResult = await _loginValidator.ValidateAsync(request);
    if (!validationResult.IsValid)
        return BadRequest(ApiResponse<AuthResponse>.FailureResponse("Validation failed.", validationResult.Errors.Select(e => e.ErrorMessage).ToList()));

    var result = await _authService.LoginAsync(request);
    return Ok(ApiResponse<AuthResponse>.SuccessResponse(result, "Login successful."));
}

[HttpPost("refresh-token")]
public async Task<ActionResult<ApiResponse<AuthResponse>>> RefreshToken([FromBody] RefreshTokenRequest request)
{
    var result = await _authService.RefreshTokenAsync(request);
    return Ok(ApiResponse<AuthResponse>.SuccessResponse(result, "Token refreshed successfully."));
}

[HttpPost("logout")]
[Microsoft.AspNetCore.Authorization.Authorize]
public async Task<ActionResult<ApiResponse<object>>> Logout()
{
    var userId = Guid.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
    await _authService.RevokeRefreshTokenAsync(userId);
    return Ok(ApiResponse<object>.SuccessResponse(null!, "Logged out successfully."));
}

}