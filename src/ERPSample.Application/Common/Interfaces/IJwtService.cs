using System.Security.Claims;
using ERPSample.Domain.Entities;

namespace ERPSample.Application.Common.Interfaces;

public interface IJwtService
{
    JwtToken GenerateToken(User user);
    ClaimsPrincipal? ValidateToken(string token);
}

public sealed record JwtToken(string AccessToken, DateTimeOffset ExpiresAt);

