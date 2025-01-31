using MediatR;

namespace Bank.Application.Abstraction.Messaging;
public interface IQuery<TResponse> : IRequest<TResponse>
{
}
