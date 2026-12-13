namespace Rusoom.Common.Results
{
    public enum ErrorType
    {
        Failure = 0,
        Validation,
        Conflict,
        NotFound,
        Unauthorized,
        Forbidden,
        ServiceUnavailable,
        TooManyRequests
    }
}