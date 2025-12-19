using MediatR;

namespace CookBook.Application.Features.Common;

public abstract class BaseQuery<TResponse> : IRequest<TResponse> where TResponse : notnull
{
}