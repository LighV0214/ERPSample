using ERPSample.Api.Common.Requests;
using ERPSample.Application.Features.Auth.Commands.Login;

namespace ERPSample.Api.Contracts.Auth;

public sealed record LoginRequest(string Email, string Password)
    : ICommandRequest<LoginCommand, LoginResponse>;

