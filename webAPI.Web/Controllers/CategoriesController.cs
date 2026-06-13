using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using webAPI.Web.Data;
using webAPI.Web.DTOs;
using webAPI.Web.Models;
using webAPI.Web.Service;

namespace webAPI.Web.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _categoryService;

    public CategoriesController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    //GET/api/categories
    [HttpGet]
    public async Task<IActionResult> GetAll(
        int page = 1,
        int pageSize = 10,
        string? sortBy = "name",
        bool ascending = true,
        string? name = null)
    {
        var result = await _categoryService.GetAllAsync(
            page, pageSize, sortBy, ascending, name);

        return Ok(result);
    }

    //GET/api/categories/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var category = await _categoryService.GetByIdAsync(id);

        if (category == null)
            return NotFound();

        return Ok(category);
    }

    //POST/api/categories
    [HttpPost]
    public async Task<IActionResult> Create(CreateCategoryDto dto)
    {
        var result = await _categoryService.CreateAsync(dto);

        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    //PUT/api/categories/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, CreateCategoryDto dto)
    {
        var updated = await _categoryService.UpdateAsync(id, dto);

        return updated ? NoContent() : NotFound();
    }

    //DELETE/api/categories/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _categoryService.DeleteAsync(id);

        return deleted ? NoContent() : NotFound();
    }
}