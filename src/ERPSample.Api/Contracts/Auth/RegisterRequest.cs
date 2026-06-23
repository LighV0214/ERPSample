using ERPSample.Api.Common.Requests;
using ERPSample.Application.Features.Auth.Commands.Login;
using ERPSample.Application.Features.Auth.Commands.Register;

namespace ERPSample.Api.Contracts.Auth;

public sealed record RegisterRequest(string Email, string Password)
    : ICommandRequest<RegisterCommand, LoginResponse>;

