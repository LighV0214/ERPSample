using MediatR;
using Microsoft.AspNetCore.Mvc;
using ERPSample.Api.Common.Mapping;
using ERPSample.Api.Common.Requests;

namespace ERPSample.Api.Controllers;

[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    protected ApiControllerBase(ISender sender)
    {
        Sender = sender;
    }

    protected ISender Sender { get; }

    protected async Task<ActionResult<TResponse>> DispatchCommandAsync<TCommand, TResponse>(
        ICommandRequest<TCommand, TResponse> request,
        CancellationToken cancellationToken)
        where TCommand : IRequest<TResponse>
    {
        var command = CommandRequestMapper.Map<TCommand>(request);
        var response = await Sender.Send(command, cancellationToken);

        return Ok(response);
    }
}

