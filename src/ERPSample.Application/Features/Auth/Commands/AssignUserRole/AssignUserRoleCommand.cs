using MediatR;
using ERPSample.Application.Features.Auth.Common;
using ERPSample.Domain.Enums;

namespace ERPSample.Application.Features.Auth.Commands.AssignUserRole;

public sealed record AssignUserRoleCommand(Guid UserId, UserRole Role) : IRequest<UserResponse>;
