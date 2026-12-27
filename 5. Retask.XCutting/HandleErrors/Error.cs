namespace Retask.XCutting.HandleErrors;

public enum ErrorType
{
    Validation,
    Unauthorized,
    Forbidden,
    NotFound,
    Conflict
}

public sealed record Error(ErrorType Type, string Code, string Description);
