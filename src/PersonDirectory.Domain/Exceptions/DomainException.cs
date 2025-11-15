using System.Net;

namespace PersonDirectory.Domain.Exceptions;

public sealed class DomainException(
    string code,
    string? message = null,
    HttpStatusCode statusCode = HttpStatusCode.BadRequest,
    Exception? inner = null)
    : Exception(message ?? code, inner)
{
    public string Code { get; } = code;
    public HttpStatusCode StatusCode { get; } = statusCode;

    public static DomainException NotFound(string code, string? message = null)
        => new(code, message, HttpStatusCode.NotFound);

    public static DomainException Conflict(string code, string? message = null)
        => new(code, message, HttpStatusCode.Conflict);
}