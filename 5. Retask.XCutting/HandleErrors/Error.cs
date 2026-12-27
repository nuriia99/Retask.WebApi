namespace Retask.XCutting.HandleErrors;

public sealed record Error(ErrorType Type, string Code, string Description);
