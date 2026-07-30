using MediatR;
using ERPSample.Application.Common.Exceptions;
using ERPSample.Application.Common.Interfaces;
using ERPSample.Application.Features.Auth.Common;

namespace ERPSample.Application.Features.Auth.Queries.GetCurrentUser;

public sealed class GetCurrentUserQueryHandler(
    IUserRepository userRepository,
    ICurrentUserContext currentUserContext)
    : IRequestHandler<GetCurrentUserQuery, UserResponse>
{
    public async Task<UserResponse> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(currentUserContext.UserId, cancellationToken)
            ?? throw new NotFoundException("User was not found.");

        return new UserResponse(
            user.Id,
            user.Email,
            user.Role.ToString(),
            user.CreatedAt);
    }
}
