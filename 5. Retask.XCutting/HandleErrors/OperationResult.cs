namespace Retask.XCutting.HandleErrors;

public class OperationResult
{
    protected OperationResult(Error? error)
    {
        Error = error;
    }

    public Error? Error { get; }

    public bool IsSuccess => Error is null;

    public bool IsFailure => !IsSuccess;

    public virtual bool HasValue => false;

    public virtual object? UntypedValue => null;

    public static OperationResult Success() => new(null);

    public static OperationResult Failure(Error error) => new(error);
}

public sealed class OperationResult<T> : OperationResult
{
    private readonly T? _value;

    private OperationResult(T? value, Error? error) : base(error)
    {
        _value = value;
    }

    public T? Value => _value;

    public override bool HasValue => IsSuccess;

    public override object? UntypedValue => _value;

    public static OperationResult<T> Success(T value) => new(value, null);

    public static new OperationResult<T> Failure(Error error) => new(default, error);
}
