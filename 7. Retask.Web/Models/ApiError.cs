namespace Retask.Web.Models;

public sealed record ApiError(
    string? Title,
    string? Detail,
    int? Status,
    string? Code,
    Dictionary<string, string[]>? Errors)
{
    public string GetMessage()
    {
        if (Errors is { Count: > 0 })
        {
            return string.Join(" ", Errors.SelectMany(entry => entry.Value));
        }

        return Detail ?? Title ?? "Unexpected error.";
    }
}
