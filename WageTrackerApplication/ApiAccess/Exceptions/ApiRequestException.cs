using System.Net;

namespace WageTrackerApplication.ApiAccess.Exceptions;

public sealed class ApiRequestException : Exception
{
    public HttpStatusCode? StatusCode { get; }
    
    public ApiRequestException(string message, HttpStatusCode? statusCode = null)
        : base(message)
    {
        StatusCode = statusCode;
    }
}