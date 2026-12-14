using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace PennyPilotApi.Exceptions;

public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger): IExceptionHandler
{
  public async ValueTask<bool> TryHandleAsync(
    HttpContext httpContext,
    Exception exception,
    CancellationToken cancellationToken)
  {
    logger.LogError(exception, "An unhandler exception has occured");

    var statusCode = exception switch
    {
      InvalidOperationException => StatusCodes.Status400BadRequest,
      UnauthorizedAccessException => StatusCodes.Status401Unauthorized,
      DuplicateUserException => StatusCodes.Status409Conflict, 
      KeyNotFoundException => StatusCodes.Status404NotFound,
      InvalidCurrencyException => StatusCodes.Status400BadRequest,
      _ => StatusCodes.Status500InternalServerError
    };

    var title = statusCode switch
    {
      400 => "Bad Request",
      401 => "Unauthorized",
      409 => "Conflict",
      404 => "Resource not found",
      _ => "Unexpected error occurred"
    };

    httpContext.Response.StatusCode = statusCode;
    await httpContext.Response.WriteAsJsonAsync(
      new ProblemDetails
      {
        Status = statusCode,
        Title = title
      },
      cancellationToken
    );

    return true;
  }
}