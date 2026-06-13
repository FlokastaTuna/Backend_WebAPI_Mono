using Microsoft.AspNetCore.Mvc;
using webAPI.Web.DTOs;
using webAPI.Web.Models;
using webAPI.Web.Services;

namespace webAPI.Web.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _service;

    public ProductsController(IProductService service)
    {
        _service = service;
    }

    //GET/api/products
    [HttpGet]
    public async Task<IActionResult> GetAll(
        int page = 1,
        int pageSize = 10,
        string? sortBy = "name",
        bool ascending = true,
        int? categoryId = null,
        decimal? minPrice = null,
        decimal? maxPrice = null,
        bool? isActive = null,
        bool? inStock = null)
    {
        var products = await _service.GetAllAsync(
            page, pageSize, sortBy, ascending,
            categoryId, minPrice, maxPrice, isActive, inStock);

        var result = products.Select(p => new ProductDto
        {
            Id = p.Id,
            Name = p.Name,
            Price = p.Price,
            StockQuantity = p.StockQuantity,
            IsActive = p.IsActive,
            CreatedAt = p.CreatedAt,
            CategoryName = p.Category?.Name
        });

        return Ok(result);
    }

    //GET/api/products/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _service.GetByIdAsync(id);

        if (product == null)
            return NotFound();

        return Ok(new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            StockQuantity = product.StockQuantity,
            IsActive = product.IsActive,
            CreatedAt = product.CreatedAt,
            CategoryName = product.Category?.Name
        });
    }

    //POST/api/products
    [HttpPost]
    public async Task<IActionResult> Create(ProductCategoryDto dto)
    {
        var product = new Product
        {
            Name = dto.Name,
            Price = dto.Price,
            StockQuantity = dto.StockQuantity,
            IsActive = dto.IsActive,
            CategoryId = dto.CategoryId,
            CreatedAt = DateTime.UtcNow
        };

        var created = await _service.CreateAsync(product);

        var created_f = await _service.GetByIdAsync(created.Id);
        if (created_f == null)
            return NotFound();

        var result = new ProductDto
        {
            Id = created_f.Id,
            Name = created_f.Name,
            Price = created_f.Price,
            StockQuantity = created_f.StockQuantity,
            IsActive = created_f.IsActive,
            CreatedAt = created_f.CreatedAt,
            CategoryName = created_f.Category?.Name
        };

        return CreatedAtAction(
            nameof(GetById),
            new { id = created_f.Id },
            result);
    }
  

    //PUT/api/products/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateProductDto dto)
    {
        var product = new Product
        {
            Id = id,
            Name = dto.Name,
            Price = dto.Price,
            StockQuantity = dto.StockQuantity,
            IsActive = dto.IsActive,
            CategoryId = dto.CategoryId
        };

        var result = await _service.UpdateAsync(product);

        if (!result)
            return NotFound();

        return NoContent();
    }

    //DELETE/api/products/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _service.DeleteAsync(id);

        if (!result)
            return NotFound();

        return NoContent();
    }
}