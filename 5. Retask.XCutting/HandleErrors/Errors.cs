namespace Retask.XCutting.HandleErrors;

public static class Errors
{
    public static readonly Error Unauthenticated = new(
        ErrorType.Unauthorized, "auth.unauthenticated", "Authentication is required.");

    public static readonly Error InvalidCredentials = new(
        ErrorType.Unauthorized, "auth.invalid_credentials", "Invalid email or password.");

    public static readonly Error InvalidRefreshToken = new(
        ErrorType.Unauthorized, "auth.invalid_refresh_token", "Refresh token is invalid or expired.");

    public static readonly Error InvalidCurrentPassword = new(
        ErrorType.Validation, "auth.invalid_current_password", "Current password is incorrect.");

    public static readonly Error EmailAlreadyExists = new(
        ErrorType.Conflict, "auth.email_already_exists", "A user with that email already exists.");

    public static readonly Error Forbidden = new(
        ErrorType.Forbidden, "common.forbidden", "You do not have permission to access this resource.");

    public static readonly Error ProjectNotFound = new(
        ErrorType.NotFound, "project.not_found", "Project was not found.");

    public static readonly Error TaskNotFound = new(
        ErrorType.NotFound, "task.not_found", "Task was not found.");
}
