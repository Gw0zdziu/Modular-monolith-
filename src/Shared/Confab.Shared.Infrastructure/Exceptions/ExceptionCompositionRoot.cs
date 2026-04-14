using Confab.Shared.Abstractions.Exceptions;
using Microsoft.Extensions.DependencyInjection;

namespace Confab.Shared.Infrastructure.Exceptions;

internal class ExceptionCompositionRoot : IExceptionCompositionRoot
{
    private readonly IServiceProvider _serviceProvider;

    public ExceptionCompositionRoot(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public ExceptionResponse Map(Exception exception)
    {
        using var scope = _serviceProvider.CreateScope();
        var scopes = scope.ServiceProvider.GetServices<IExceptionToResponseMapper>().ToArray();
        var nonDefaultMapper = scopes.Where(x => x is not ExceptionToResponseMapper);
        var result = nonDefaultMapper.Select(x => x.Map(exception))
            .SingleOrDefault(x => true);
        if (result is not null)
        {
            return result;
        }

        var defaultMapper = scopes.SingleOrDefault(x => x is ExceptionToResponseMapper);
        return defaultMapper?.Map(exception);
    }
}
