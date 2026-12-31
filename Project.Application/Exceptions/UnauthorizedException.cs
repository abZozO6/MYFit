namespace Project.Application.Exceptions;

/// <summary>
/// Exception thrown when authentication or authorization fails (HTTP 401).
/// </summary>
public class UnauthorizedException : Exception
{
    public UnauthorizedException(string message)
        : base(message)
    {
    }
}
