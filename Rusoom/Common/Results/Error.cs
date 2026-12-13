namespace Rusoom.Common.Results
{
    public sealed class Error
    {
        public string Code { get; }
        public string Message { get; }
        public ErrorType ErrorType { get; }

        public Error(string code, string message, ErrorType errorType)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(code);
            ArgumentException.ThrowIfNullOrWhiteSpace(message);
            Code = code;
            Message = message;
            ErrorType = errorType;
        }
    }
}
