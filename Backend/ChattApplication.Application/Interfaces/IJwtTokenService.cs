using System.Security.Claims;



namespace ChattApplication.Application.Interfaces;


public interface IJwtTokenService
{
    string GenerateAccessToken(IEnumerable<Claim> claims);
    string GenerateRefreshToken();
    DateTime GetRefreshTokenExpiryTime();
    ClaimsPrincipal? ValidateAccessToken(string token, bool validateLifetime = true);
}