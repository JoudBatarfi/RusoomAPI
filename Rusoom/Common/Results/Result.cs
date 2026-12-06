namespace Rusoom.Common.Results
{
    public sealed class Result<T>
    {
        public bool Success { get; }
        public Error? Error { get; }
        public T? Data { get; }

        private Result(bool success, Error? error, T? data)
        {
            Success = success;
            Error = error;
            Data = data;
        }

        public static Result<T> Ok(T data)
        {
            ArgumentNullException.ThrowIfNull(data);
            return new Result<T>(true, null, data);

        }
        public static Result<T> Fail(Error error)
        {
            ArgumentNullException.ThrowIfNull(error);
            return new Result<T>(false, error, default);
        }
    }
}
