using System.ComponentModel.DataAnnotations;

namespace Retask.Application.DTOs.Requests.Project;

public record CreateProjectRequest
{
    [Required, StringLength(200)]
    public required string Name { get; init; }

    [StringLength(1000)]
    public string? Description { get; init; }
}
