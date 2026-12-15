using Microsoft.EntityFrameworkCore;
using PennyPilotApi.Interfaces;
using PennyPilotApi.Models;
using PennyPilotApi.Data;
using PennyPilotApi.DTOs.Category;
using PennyPilotApi.Exceptions;

namespace PennyPilotApi.Services;

public class CategoryService(AppDbContext context): ICategoryService
{
  private readonly AppDbContext _context = context;

  public async Task<IEnumerable<CategoryResponseDto>> GetAllAsync(Guid? userId)
  {
    var categories = await (userId is null ?
      _context.Categories.Where(ct => ct.UserId == null) :
      _context.Categories.Where(ct => ct.UserId == userId || ct.UserId == null))
        .Select(ct => MapToResponse(ct))
        .ToListAsync();

    return categories;
  }

  public async Task<CategoryResponseDto?> GetByIdAsync(Guid id, Guid? userId)
  {
    var category = await _context.Categories.FirstOrDefaultAsync(ct => ct.Id == id && (ct.UserId == userId || ct.UserId == null));
    return category is null ? null : MapToResponse(category);
  }

  public async Task<CategoryResponseDto> CreateAsync(CreateCategoryDto dto, Guid userId)
  {
    var newCategory = new Category
    {
      Name = dto.Name,
      Type = dto.Type,
      UserId = userId
    };

    _context.Categories.Add(newCategory);
    await _context.SaveChangesAsync();
    return MapToResponse(newCategory);
  }

  public async Task<CategoryResponseDto?> UpdateAsync(UpdateCategoryDto dto, Guid id, Guid userId)
  {
    var category = await _context.Categories.FirstOrDefaultAsync(ct => ct.Id == id && ct.UserId == userId);
    if (category is null) return null;

    var isCategoryUsed = await _context.Transactions.AnyAsync(t => t.CategoryId == id);
    if (isCategoryUsed && category.Type != dto.Type)
    {
      throw new UnprocessableEntityException("Category type can't be changed when it is in use");
    }

    category.Name = dto.Name;
    category.Type = dto.Type;
    category.UpdatedAt = DateTime.UtcNow;
    
    await _context.SaveChangesAsync();
    return MapToResponse(category);
  }

  public async Task<bool> DeleteAsync(Guid id, Guid userId)
  {
    var category = await _context.Categories.FirstOrDefaultAsync(ct => ct.Id == id && ct.UserId == userId);
    if (category is null) return false;

    _context.Categories.Remove(category);
    await _context.SaveChangesAsync();
    return true;
  }

  private static CategoryResponseDto MapToResponse(Category categpory)
  {
    return new CategoryResponseDto
    {
      Id = categpory.Id,
      Name = categpory.Name,
      Type = categpory.Type
    };
  }
}
