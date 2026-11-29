namespace DomainLayer.Common;

public class OperationResult
{
    public bool Succeeded => Errors.Count == 0;
    public string? Message { get; protected set; }

    public List<string> Errors { get; } = [];

    public static OperationResult Ok() => new();
    public static OperationResult Success(string? message = null)
          => new() { Message = message };
    public static OperationResult Fail(params string[] errors)
    {
        var r = new OperationResult();
        r.Errors.AddRange(errors);
        return r;
    }
}

public class OperationResult<T> : OperationResult
{
    public T? Value { get; private set; }

    public static OperationResult<T> Ok(T value) => new() { Value = value };
    public static OperationResult<T> Success(T value, string? message = null)
    => new() { Value = value, Message = message };
    public new static OperationResult<T> Fail(params string[] errors)
    {
        var r = new OperationResult<T>();
        r.Errors.AddRange(errors);
        return r;
    }
}