using Gateway.Application;
using Gateway.Domain;

namespace Gateway.Infrastructure;

public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlingMiddleware> _logger;

    public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (DomainException ex)
        {
            await WriteAsync(context, StatusCodes.Status400BadRequest, ex.Message, null);
        }
        catch (ServiceException ex)
        {
            _logger.LogWarning("{Service}: {Status} {Message}", ex.Service, ex.StatusCode, ex.Message);
            await WriteAsync(context, ex.StatusCode, ex.Message, ex.Service);
        }
        catch (BadHttpRequestException ex)
        {
            await WriteAsync(context, StatusCodes.Status400BadRequest, ex.Message, null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Необработанная ошибка");
            await WriteAsync(context, StatusCodes.Status500InternalServerError, "Внутренняя ошибка API Gateway", null);
        }
    }

    private static async Task WriteAsync(HttpContext context, int status, string message, string? service)
    {
        context.Response.StatusCode = status;
        await context.Response.WriteAsJsonAsync(new { error = message, service });
    }
}
