using System.Security.Claims;
using ERPSample.Application.Common.Interfaces;

namespace ERPSample.Api.Auth;

public sealed class HttpContextCurrentUserContext(IHttpContextAccessor httpContextAccessor) : ICurrentUserContext
{
    public Guid UserId
    {
        get
        {
            var userIdValue = httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!Guid.TryParse(userIdValue, out var userId))
            {
                throw new UnauthorizedAccessException("Authenticated user id claim is missing or invalid.");
            }

            return userId;
        }
    }
}
