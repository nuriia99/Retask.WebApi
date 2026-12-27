namespace Retask.Web.Models;

public sealed record ProjectDto(int Id, string Name, string? Description, DateTime CreatedAt);
