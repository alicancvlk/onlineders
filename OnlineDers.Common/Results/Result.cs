namespace OnlineDers.Common.Results
{
    public class PagedResult<T>
    {
        public IEnumerable<T> Items { get; set; } = Enumerable.Empty<T>();
        public int Total { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
    }

    public class Result
    {
        public bool Success { get; init; }
        public string? Message { get; init; }

        public static Result Ok(string? message = null) => new Result { Success = true, Message = message };
        public static Result Fail(string? message = null) => new Result { Success = false, Message = message };
    }

    public class Result<T> : Result
    {
        public T? Data { get; init; }

        public static Result<T> Ok(T data, string? message = null) => new Result<T> { Success = true, Data = data, Message = message };
        public static new Result<T> Fail(string? message = null) => new Result<T> { Success = false, Message = message };
    }
}


