using PennyPilotApi.DTOs.Category;

namespace PennyPilotApi.Interfaces;

public interface ICategoryService
{
  Task<IEnumerable<CategoryResponseDto>> GetAllAsync(Guid? userId);
  Task<CategoryResponseDto?> GetByIdAsync(Guid id, Guid? userId);
  Task<CategoryResponseDto> CreateAsync(CreateCategoryDto dto, Guid userId);
  Task<CategoryResponseDto?> UpdateAsync(UpdateCategoryDto dto, Guid id, Guid userId);
  Task<bool> DeleteAsync(Guid id, Guid userId);
}

