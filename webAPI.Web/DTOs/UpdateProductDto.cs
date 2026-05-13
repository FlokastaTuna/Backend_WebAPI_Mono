using System.ComponentModel.DataAnnotations;

namespace webAPI.Web.DTOs;

public class UpdateProductDto
{
    [Required]
    public string Name { get; set; } = null!;

    [Range(0.01, double.MaxValue)]
    public decimal Price { get; set; }

    public int StockQuantity { get; set; }

    public bool IsActive { get; set; }

    [Required]
    public int CategoryId { get; set; }
}