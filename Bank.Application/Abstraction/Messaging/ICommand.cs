using MediatR;

namespace Bank.Application.Abstraction.Messaging;

public interface ICommand<out TResponse> : IRequest<TResponse>, IBaseCommand
{
}

public interface IBaseCommand
{
}