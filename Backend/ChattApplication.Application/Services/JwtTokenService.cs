using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using ChattApplication.Application.Interfaces;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Configuration;



namespace ChattApplication.Application.Services;


public class JwtTokenService : IJwtTokenService
{
    private readonly IConfiguration _configuration;


public JwtTokenService(IConfiguration configuration)
{
    _configuration = configuration;
}

public string GenerateAccessToken(IEnumerable<Claim> claims)
{
    var key = new SymmetricSecurityKey(
        Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));

    var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha512);

    var token = new JwtSecurityToken(
        issuer: _configuration["Jwt:Issuer"],
        audience: _configuration["Jwt:Audience"],
        claims: claims,
        expires: DateTime.UtcNow.AddMinutes(
            double.Parse(_configuration["Jwt:AccessTokenExpiryMinutes"] ?? "60")),
        signingCredentials: credentials);

    return new JwtSecurityTokenHandler().WriteToken(token);
}

public string GenerateRefreshToken()
{
    var randomNumber = new byte[64];
    using var rng = RandomNumberGenerator.Create();
    rng.GetBytes(randomNumber);
    return Convert.ToBase64String(randomNumber);
}

public DateTime GetRefreshTokenExpiryTime()
{
    var days = double.Parse(_configuration["Jwt:RefreshTokenExpiryDays"] ?? "7");
    return DateTime.UtcNow.AddDays(days);
}

public ClaimsPrincipal? ValidateAccessToken(string token, bool validateLifetime = true)
{
    var tokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = validateLifetime,
        ValidateIssuerSigningKey = true,
        ValidIssuer = _configuration["Jwt:Issuer"],
        ValidAudience = _configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!)),
        ClockSkew = TimeSpan.Zero
    };

    var tokenHandler = new JwtSecurityTokenHandler();

    try
    {
        var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out _);
        return principal;
    }
    catch
    {
        return null;
    }
}

}