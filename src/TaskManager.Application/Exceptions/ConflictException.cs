namespace TaskManager.Application.Exceptions;

public sealed class ConflictException : AppException
{
    public ConflictException(string message) : base(statusCode: 409, message)
    {
    }
}
