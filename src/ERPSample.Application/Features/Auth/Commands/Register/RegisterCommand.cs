using MediatR;
using ERPSample.Application.Features.Auth.Commands.Login;

namespace ERPSample.Application.Features.Auth.Commands.Register;

public sealed record RegisterCommand(string Email, string Password) : IRequest<LoginResponse>;

