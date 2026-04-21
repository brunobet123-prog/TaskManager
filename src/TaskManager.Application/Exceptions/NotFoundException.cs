namespace TaskManager.Application.Exceptions;

public sealed class NotFoundException : AppException
{
    public NotFoundException(string message) : base(statusCode: 404, message)
    {
    }
}
