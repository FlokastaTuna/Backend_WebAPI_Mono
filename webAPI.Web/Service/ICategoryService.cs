using webAPI.Web.DTOs;

namespace webAPI.Web.Service
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryDto>> GetAllAsync(
               int page,
               int pageSize,
               string? sortBy,
               bool ascending,
               string? name);

        Task<CategoryDto?> GetByIdAsync(int id);

        Task<CategoryDto> CreateAsync(CreateCategoryDto dto);

        Task<bool> UpdateAsync(int id, CreateCategoryDto dto);

        Task<bool> DeleteAsync(int id);
    }
}
