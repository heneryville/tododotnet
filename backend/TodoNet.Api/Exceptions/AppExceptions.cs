namespace TodoNet.Api.Exceptions;

public class ValidationException : Exception
{
    public List<string> Errors { get; }

    public ValidationException(List<string> errors) : base("Validation failed")
        => Errors = errors;

    public ValidationException(string error) : base("Validation failed")
        => Errors = [error];
}

public class NotFoundException : Exception
{
    public NotFoundException() : base("Not found") { }
}

public class ForbiddenException : Exception
{
    public ForbiddenException() : base("Forbidden") { }
}

public class UnauthorizedException : Exception
{
    public UnauthorizedException() : base("Unauthorized") { }
}

public class PreconditionFailedException : Exception
{
    public PreconditionFailedException() : base("Precondition failed") { }
}
