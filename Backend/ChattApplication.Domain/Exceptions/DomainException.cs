namespace ChattApplication.Domain.Exceptions;



public abstract class DomainException : Exception
{
    public string Code { get; }
    public int StatusCode { get; }


protected DomainException(string code, string message, int statusCode = 400)
    : base(message)
{
    Code = code;
    StatusCode = statusCode;
}

}


public class NotFoundException : DomainException
{
    public NotFoundException(string entityName, object key)
        : base("NOT_FOUND", $"{entityName} with key '{key}' was not found.", 404) { }
}


public class UnauthorizedException : DomainException
{
    public UnauthorizedException(string message = "You are not authorized to perform this action.")
        : base("UNAUTHORIZED", message, 401) { }
}


public class ForbiddenException : DomainException
{
    public ForbiddenException(string message = "You do not have permission to perform this action.")
        : base("FORBIDDEN", message, 403) { }
}


public class ConflictException : DomainException
{
    public ConflictException(string message)
        : base("CONFLICT", message, 409) { }
}


public class ValidationException : DomainException
{
    public ValidationException(string message)
        : base("VALIDATION_ERROR", message, 422) { }
}