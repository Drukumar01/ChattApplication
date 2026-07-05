using System.Security.Claims;
using AutoMapper;
using ChattApplication.Application.DTOs;
using ChattApplication.Application.Interfaces;
using ChattApplication.Domain.Entities;
using ChattApplication.Domain.Exceptions;
using ChattApplication.Domain.Interfaces;
using Microsoft.AspNetCore.Identity;
using System.IdentityModel.Tokens.Jwt;



namespace ChattApplication.Application.Services;


public class AuthService : IAuthService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IMapper _mapper;
    private readonly PasswordHasher<User> _passwordHasher;


public AuthService(
    IUnitOfWork unitOfWork,
    IJwtTokenService jwtTokenService,
    IMapper mapper)
{
    _unitOfWork = unitOfWork;
    _jwtTokenService = jwtTokenService;
    _mapper = mapper;
    _passwordHasher = new PasswordHasher<User>();
}

public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
{
    // Check duplicate email
    var existingUser = await _unitOfWork.Users.GetByEmailAsync(request.Email);
    if (existingUser is not null)
        throw new ConflictException($"A user with email '{request.Email}' already exists.");

    // Check duplicate username
    var existingUserName = await _unitOfWork.Users.GetByUserNameAsync(request.UserName);
    if (existingUserName is not null)
        throw new ConflictException($"A user with username '{request.UserName}' already exists.");

    var user = new User
    {
        UserName = request.UserName,
        Email = request.Email.ToLowerInvariant(),
        FirstName = request.FirstName,
        LastName = request.LastName,
        IsOnline = true,
        LastSeen = DateTime.UtcNow
    };

    // Hash password using ASP.NET Identity PasswordHasher
    user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

    await _unitOfWork.Users.AddAsync(user);
    await _unitOfWork.SaveChangesAsync();

    // Generate tokens
    var claims = GetUserClaims(user);
    var accessToken = _jwtTokenService.GenerateAccessToken(claims);
    var refreshToken = _jwtTokenService.GenerateRefreshToken();
    var refreshTokenExpiry = _jwtTokenService.GetRefreshTokenExpiryTime();

    // Store refresh token on user
    user.RefreshToken = refreshToken;
    user.RefreshTokenExpiryTime = refreshTokenExpiry;
    _unitOfWork.Users.Update(user);
    await _unitOfWork.SaveChangesAsync();

    return new AuthResponse
    {
        AccessToken = accessToken,
        RefreshToken = refreshToken,
        ExpiresAt = DateTime.UtcNow.AddHours(1),
        User = _mapper.Map<UserDto>(user)
    };
}

public async Task<AuthResponse> LoginAsync(LoginRequest request)
{
    var user = await _unitOfWork.Users.GetByEmailAsync(request.Email);
    if (user is null)
        throw new UnauthorizedException("Invalid email or password.");

    if (user.IsDeleted)
        throw new UnauthorizedException("This account has been deactivated.");

    // Verify password
    var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
    if (result == PasswordVerificationResult.Failed)
        throw new UnauthorizedException("Invalid email or password.");

    // Update online status
    user.IsOnline = true;
    user.LastSeen = DateTime.UtcNow;

    // Generate tokens
    var claims = GetUserClaims(user);
    var accessToken = _jwtTokenService.GenerateAccessToken(claims);
    var refreshToken = _jwtTokenService.GenerateRefreshToken();
    var refreshTokenExpiry = _jwtTokenService.GetRefreshTokenExpiryTime();

    // Store refresh token
    user.RefreshToken = refreshToken;
    user.RefreshTokenExpiryTime = refreshTokenExpiry;
    _unitOfWork.Users.Update(user);
    await _unitOfWork.SaveChangesAsync();

    return new AuthResponse
    {
        AccessToken = accessToken,
        RefreshToken = refreshToken,
        ExpiresAt = DateTime.UtcNow.AddHours(1),
        User = _mapper.Map<UserDto>(user)
    };
}

public async Task<AuthResponse> RefreshTokenAsync(RefreshTokenRequest request)
{
    // Validate the expired access token (don't check lifetime)
    var principal = _jwtTokenService.ValidateAccessToken(request.AccessToken, validateLifetime: false);
    if (principal is null)
        throw new UnauthorizedException("Invalid access token.");

    var userIdClaim = principal.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
    if (userIdClaim is null)
        throw new UnauthorizedException("Invalid token claims.");

    var userId = Guid.Parse(userIdClaim);
    var user = await _unitOfWork.Users.GetByIdAsync(userId);
    if (user is null)
        throw new UnauthorizedException("User not found.");

    // Validate refresh token
    if (user.RefreshToken != request.RefreshToken)
        throw new UnauthorizedException("Invalid refresh token.");

    if (user.RefreshTokenExpiryTime <= DateTime.UtcNow)
        throw new UnauthorizedException("Refresh token has expired. Please login again.");

    // Token rotation: generate new tokens
    var claims = GetUserClaims(user);
    var newAccessToken = _jwtTokenService.GenerateAccessToken(claims);
    var newRefreshToken = _jwtTokenService.GenerateRefreshToken();
    var refreshTokenExpiry = _jwtTokenService.GetRefreshTokenExpiryTime();

    // Update with new refresh token
    user.RefreshToken = newRefreshToken;
    user.RefreshTokenExpiryTime = refreshTokenExpiry;
    _unitOfWork.Users.Update(user);
    await _unitOfWork.SaveChangesAsync();

    return new AuthResponse
    {
        AccessToken = newAccessToken,
        RefreshToken = newRefreshToken,
        ExpiresAt = DateTime.UtcNow.AddHours(1),
        User = _mapper.Map<UserDto>(user)
    };
}

public async Task RevokeRefreshTokenAsync(Guid userId)
{
    var user = await _unitOfWork.Users.GetByIdAsync(userId);
    if (user is null)
        throw new NotFoundException(nameof(User), userId);

    user.RefreshToken = null;
    user.RefreshTokenExpiryTime = null;
    user.IsOnline = false;
    user.LastSeen = DateTime.UtcNow;
    _unitOfWork.Users.Update(user);
    await _unitOfWork.SaveChangesAsync();
}

public async Task ChangePasswordAsync(Guid userId, ChangePasswordRequest request)
{
    var user = await _unitOfWork.Users.GetByIdAsync(userId);
    if (user is null)
        throw new NotFoundException(nameof(User), userId);

    var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.CurrentPassword);
    if (result == PasswordVerificationResult.Failed)
        throw new UnauthorizedException("Current password is incorrect.");

    user.PasswordHash = _passwordHasher.HashPassword(user, request.NewPassword);
    _unitOfWork.Users.Update(user);
    await _unitOfWork.SaveChangesAsync();
}

private static List<Claim> GetUserClaims(User user)
{
    return new List<Claim>
    {
        new(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new(ClaimTypes.Email, user.Email),
        new(ClaimTypes.Name, user.UserName),
        new(ClaimTypes.GivenName, user.FirstName),
        new(ClaimTypes.Surname, user.LastName),
        new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        new(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString())
    };
}

}