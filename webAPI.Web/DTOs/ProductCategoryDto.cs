using System.ComponentModel.DataAnnotations;

namespace webAPI.Web.DTOs;

public class ProductCategoryDto
{
    [Required]
    public int CategoryId { get; set; }

    [Required, MinLength(2)]
    public string Name { get; set; } = null!;

    [Range(0.01, double.MaxValue)]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue)]
    public int StockQuantity { get; set; }

    public bool IsActive { get; set; } = true;
}