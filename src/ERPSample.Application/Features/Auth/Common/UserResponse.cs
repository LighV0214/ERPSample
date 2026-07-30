namespace ERPSample.Application.Features.Auth.Common;

public sealed record UserResponse(
    Guid Id,
    string Email,
    string Role,
    DateTime CreatedAt);
