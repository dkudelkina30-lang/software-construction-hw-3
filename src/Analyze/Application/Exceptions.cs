namespace Analyze.Application;

public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message)
    {
    }
}

public class ExternalServiceException : Exception
{
    public int StatusCode { get; }

    public ExternalServiceException(int statusCode, string message) : base(message)
    {
        StatusCode = statusCode;
    }
}
