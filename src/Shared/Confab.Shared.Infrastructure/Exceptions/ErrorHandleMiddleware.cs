using System.Net;
using Confab.Shared.Abstractions.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Confab.Shared.Infrastructure.Exceptions;

internal class ErrorHandleMiddleware : IMiddleware
{
    private readonly ILogger<ErrorHandleMiddleware> _logger;
    private readonly IExceptionCompositionRoot _exceptionToResponseMapper;

    public ErrorHandleMiddleware(ILogger<ErrorHandleMiddleware> logger, IExceptionCompositionRoot exceptionToResponseMapper)
    {
        _logger = logger;
        _exceptionToResponseMapper = exceptionToResponseMapper;
    }

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (ConfabException exception)
        {
            _logger.LogError(exception, exception.Message);
            await HandleErrorAsync(context, exception);
        }
    }

    private async Task HandleErrorAsync(HttpContext context, Exception exception)
    {
        var errorResponse = _exceptionToResponseMapper.Map(exception);
        context.Response.StatusCode = (int)(errorResponse?.StatusCode ?? HttpStatusCode.InternalServerError);
        var response = errorResponse?.Response;
        if (response is null)
        {
            return;
        }
        await context.Response.WriteAsJsonAsync(errorResponse);
    }
}
