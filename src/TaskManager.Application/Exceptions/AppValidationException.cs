namespace TaskManager.Application.Exceptions;

public sealed class AppValidationException : AppException
{
    public AppValidationException(string message) : base(statusCode: 400, message)
    {
    }
}
