using MediatR;
using ERPSample.Application.Common.Exceptions;
using ERPSample.Application.Common.Interfaces;
using ERPSample.Application.Features.Auth.Common;

namespace ERPSample.Application.Features.Auth.Commands.AssignUserRole;

public sealed class AssignUserRoleCommandHandler(
    IUserRepository userRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AssignUserRoleCommand, UserResponse>
{
    public async Task<UserResponse> Handle(AssignUserRoleCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(request.UserId, cancellationToken)
            ?? throw new NotFoundException("User was not found.");

        user.ChangeRole(request.Role);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new UserResponse(
            user.Id,
            user.Email,
            user.Role.ToString(),
            user.CreatedAt);
    }
}
