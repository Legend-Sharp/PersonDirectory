using System.Net;
using System.Text.Json;
using FluentValidation;
using PersonDirectory.Domain.Exceptions;

namespace PersonDirectory.Api.Middleware;

public class ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
{
    public async Task Invoke(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex, logger);
        }
    }

    private static async Task HandleExceptionAsync(
        HttpContext context,
        Exception ex,
        ILogger logger)
    {
        HttpStatusCode status;
        string title;
        var detail = ex.Message;
        object? errors = null;
        string? code = null;

        switch (ex)
        {
            case DomainException de:
                status = de.StatusCode;
                title = "Domain error";
                detail = de.Message;
                code = de.Code;
                break;

            case ValidationException vex:
                status = HttpStatusCode.BadRequest;
                title = "Validation error";
                detail = vex.Message;
                errors = vex.Errors.Select(e => new
                {
                    field = e.PropertyName,
                    error = e.ErrorMessage
                }).ToList();
                break;

            case KeyNotFoundException:
                status = HttpStatusCode.NotFound;
                title = "Not found";
                break;

            case InvalidOperationException:
                status = HttpStatusCode.BadRequest;
                title = "Invalid operation";
                break;

            default:
                status = HttpStatusCode.InternalServerError;
                title = "Server error";
                break;
        }

        logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);

        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = (int)status;

        var problem = new
        {
            title,
            status = (int)status,
            code,
            detail,
            errors,
            traceId = context.TraceIdentifier
        };

        var json = JsonSerializer.Serialize(problem);
        await context.Response.WriteAsync(json);
    }
}
