using ToDo.Core.DTOs;

namespace ToDo.Core.Interfaces
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryResponseDto>> GetCategoriesAsync(int userId);
        Task<CategoryResponseDto> CreateCategoryAsync(CreateCategoryDto dto, int userId);
        Task<CategoryResponseDto> UpdateCategoryAsync(int id, CreateCategoryDto dto, int userId);
        Task DeleteCategoryAsync(int id, int userId);
    }
}