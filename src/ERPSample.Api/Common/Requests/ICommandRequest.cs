using MediatR;

namespace ERPSample.Api.Common.Requests;

public interface ICommandRequest<TCommand, TResponse>
    where TCommand : IRequest<TResponse>
{
}

