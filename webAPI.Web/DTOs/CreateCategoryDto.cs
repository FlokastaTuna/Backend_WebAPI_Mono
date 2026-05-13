using System.ComponentModel.DataAnnotations;

namespace webAPI.Web.DTOs;

public class CreateCategoryDto
{
    [Required, MinLength(2)]
    public string Name { get; set; } = null!;

    public string? Description { get; set; }
}