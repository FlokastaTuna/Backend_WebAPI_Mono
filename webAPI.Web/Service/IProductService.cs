using webAPI.Web.Models;

namespace webAPI.Web.Services;

public interface IProductService
{
    Task<List<Product>> GetAllAsync(
        int page,
        int pageSize,
        string? sortBy,
        bool ascending,
        int? categoryId,
        decimal? minPrice,
        decimal? maxPrice,
        bool? isActive,
        bool? inStock);

    Task<Product?> GetByIdAsync(int id);

    Task<Product> CreateAsync(Product product);

    Task<bool> UpdateAsync(Product product);

    Task<bool> DeleteAsync(int id);
}