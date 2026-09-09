namespace Retask.Application.DTOs.Responses.Project;

public record ProjectDto(int Id, string Name, string? Description, DateTime CreatedAt);
