namespace QuestionBank.Api.Common.Errors;

/// <summary>
/// Throw these from services. GlobalExceptionHandler turns them into ProblemDetails
/// with the right HTTP status, so controllers stay clean.
/// </summary>
public abstract class AppException(string message, int statusCode, string title) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
    public string Title { get; } = title;
    public IDictionary<string, object?> Extensions { get; } = new Dictionary<string, object?>();
}

public sealed class NotFoundException(string message) : AppException(message, StatusCodes.Status404NotFound, "Not found");

public sealed class ConflictException(string message) : AppException(message, StatusCodes.Status409Conflict, "Conflict");

public sealed class ForbiddenException(string message) : AppException(message, StatusCodes.Status403Forbidden, "Forbidden");

public sealed class BadRequestException(string message) : AppException(message, StatusCodes.Status400BadRequest, "Bad request");

/// <summary>422 — the request is valid but a business rule rejects it (e.g. meal cut-off passed).</summary>
public sealed class BusinessRuleException(string message) : AppException(message, StatusCodes.Status422UnprocessableEntity, "Business rule violated");

public sealed class UnauthorizedException(string message) : AppException(message, StatusCodes.Status401Unauthorized, "Unauthorized");
