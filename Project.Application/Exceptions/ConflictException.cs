namespace Project.Application.Exceptions;

/// <summary>
/// Exception thrown when an operation conflicts with existing state (HTTP 409).
/// </summary>
public class ConflictException : Exception
{
    public ConflictException(string message)
        : base(message)
    {
    }
}
