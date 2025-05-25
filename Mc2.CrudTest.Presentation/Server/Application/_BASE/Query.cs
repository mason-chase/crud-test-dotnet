using MediatR;

namespace Mc2.CrudTest.Presentation.Server.Application._BASE;

public interface IQuery<out TResponse> : IRequest<TResponse>
    where TResponse : notnull
{
}

public interface IQueryHandler<in TQuery, TResponse>
    : IRequestHandler<TQuery, TResponse>
    where TQuery : IQuery<TResponse>
    where TResponse : notnull
{
}