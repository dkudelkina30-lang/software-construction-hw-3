namespace Gateway.Application;

public class ServiceException : Exception
{
    public int StatusCode { get; }
    public string Service { get; }

    public ServiceException(int statusCode, string service, string message) : base(message)
    {
        StatusCode = statusCode;
        Service = service;
    }
}
