using MediatR;

namespace CookBook.Application.Features.Common;

public abstract class BaseCommand<TResponse> : IRequest<TResponse> where TResponse : notnull
{
}