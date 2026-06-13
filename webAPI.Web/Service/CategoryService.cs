using webAPI.Web.Data;
using webAPI.Web.DTOs;
using webAPI.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace webAPI.Web.Service
{
    public class CategoryService : ICategoryService
    {
        private readonly AppDbContext _context;

        public CategoryService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CategoryDto>> GetAllAsync(
            int page,
            int pageSize,
            string? sortBy,
            bool ascending,
            string? search)
        {
            var query = _context.ProductCategories
                .AsNoTracking()
                .AsQueryable();

            //filter
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(c =>
                    c.Name.Contains(search) ||
                    (c.Description != null && c.Description.Contains(search)));
            }

            //sortiranje
            query = sortBy?.ToLower() switch
            {
                "description" => ascending
                    ? query.OrderBy(c => c.Description)
                    : query.OrderByDescending(c => c.Description),

                _ => ascending
                    ? query.OrderBy(c => c.Name)
                    : query.OrderByDescending(c => c.Name)
            };

            //paging
            var skip = (page - 1) * pageSize;

            return await query
                .Skip(skip)
                .Take(pageSize)
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description
                })
                .ToListAsync();
        }

        public async Task<CategoryDto?> GetByIdAsync(int id)
        {
            return await _context.ProductCategories
                .AsNoTracking()
                .Where(c => c.Id == id)
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description
                })
                .FirstOrDefaultAsync();
        }

        public async Task<CategoryDto> CreateAsync(CreateCategoryDto dto)
        {
            var category = new ProductCategory
            {
                Name = dto.Name,
                Description = dto.Description
            };

            _context.ProductCategories.Add(category);
            await _context.SaveChangesAsync();

            return new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description
            };
        }

        public async Task<bool> UpdateAsync(int id, CreateCategoryDto dto)
        {
            var category = await _context.ProductCategories.FindAsync(id);

            if (category == null)
                return false;

            category.Name = dto.Name;
            category.Description = dto.Description;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var category = await _context.ProductCategories.FindAsync(id);

            if (category == null)
                return false;

            _context.ProductCategories.Remove(category);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
