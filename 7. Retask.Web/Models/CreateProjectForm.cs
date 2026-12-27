using System.ComponentModel.DataAnnotations;

namespace Retask.Web.Models;

public sealed class CreateProjectForm
{
    [Required, StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }
}
