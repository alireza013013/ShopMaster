using Microsoft.AspNetCore.Diagnostics;
using ShopMaster.Api.Common;
using ShopMaster.Application.Common.Exceptions;

namespace ShopMaster.Api.ExceptionHandling;

public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (statusCode, code, message) = exception switch
        {
            NotFoundException ex => (StatusCodes.Status404NotFound, ex.Code, ex.Message),
            ConflictException ex => (StatusCodes.Status409Conflict, ex.Code, ex.Message),
            UnauthorizedException ex => (StatusCodes.Status401Unauthorized, ex.Code, ex.Message),
            BadRequestException ex => (StatusCodes.Status400BadRequest, ex.Code, ex.Message),
            _ => (StatusCodes.Status500InternalServerError, "InternalServerError", "An unexpected error occurred.")
        };

        if (statusCode == StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Unhandled exception occurred. TraceId: {TraceId}", httpContext.TraceIdentifier);
        }
        else
        {
            logger.LogWarning(
                "Handled application exception {ExceptionType}: {Message}",
                exception.GetType().Name,
                exception.Message);
        }

        var response = ApiResponse<object?>.Fail(message, new[]
        {
            new ApiError { Code = code, Message = message }
        });
        response.TraceId = httpContext.TraceIdentifier;

        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(response, cancellationToken);

        return true;
    }
}
