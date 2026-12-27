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
