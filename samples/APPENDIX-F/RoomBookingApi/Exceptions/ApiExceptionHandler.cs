using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace RoomBookingApi.Exceptions;

// 7.3: a saját kivételekből egységes hibaválaszt (ProblemDetails) készít.
public class ApiExceptionHandler(IProblemDetailsService problemDetailsService)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext,
        Exception exception, CancellationToken cancellationToken)
    {
        ProblemDetails? problem = exception switch
        {
            NotFoundException => new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Detail = exception.Message
            },
            ConflictException => new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Detail = exception.Message
            },
            PreconditionFailedException => new ProblemDetails
            {
                Status = StatusCodes.Status412PreconditionFailed,
                Detail = exception.Message
            },
            InvalidInputException invalid => new ValidationProblemDetails(
                new Dictionary<string, string[]>
                {
                    // Ugyanolyan alak, mint a beépített modellellenőrzésé: a kliens egyformán
                    // kezeli.
                    [invalid.Field] = [invalid.Message]
                })
            {
                Status = StatusCodes.Status400BadRequest
            },
            _ => null
        };
        if (problem is null)
        {
            return false; // a többi kivételből 500 lesz
        }
        httpContext.Response.StatusCode = problem.Status!.Value;
        return await problemDetailsService.TryWriteAsync(
            new ProblemDetailsContext
            {
                HttpContext = httpContext,
                ProblemDetails = problem,
                Exception = exception
            });
    }
}
