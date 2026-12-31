namespace Project.Application.Exceptions;

/// <summary>
/// Exception thrown when a request cannot be processed due to invalid input or state (HTTP 400).
/// </summary>
public class BadRequestException : Exception
{
    public BadRequestException(string message)
        : base(message)
    {
    }
}
