using MediatR;
using ERPSample.Application.Features.Auth.Common;

namespace ERPSample.Application.Features.Auth.Queries.GetCurrentUser;

public sealed record GetCurrentUserQuery : IRequest<UserResponse>;
