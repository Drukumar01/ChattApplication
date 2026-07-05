using ChattApplication.Application.Interfaces;
using System.Security.Claims;



namespace ChattApplication.API.Extensions;


public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;


public CurrentUserService(IHttpContextAccessor httpContextAccessor)
{
    _httpContextAccessor = httpContextAccessor;
}

public Guid UserId
{
    get
    {
        var userId = _httpContextAccessor.HttpContext?.User?
            .FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(userId, out var id) ? id : Guid.Empty;
    }
}

public string Email
    => _httpContextAccessor.HttpContext?.User?
        .FindFirstValue(ClaimTypes.Email) ?? string.Empty;

public string UserName
    => _httpContextAccessor.HttpContext?.User?
        .FindFirstValue(ClaimTypes.Name) ?? string.Empty;

public bool IsAuthenticated
    => _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;

}