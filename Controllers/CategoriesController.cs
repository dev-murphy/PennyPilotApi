using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.RateLimiting;

using PennyPilotApi.DTOs.Category;
using PennyPilotApi.Interfaces;

namespace PennyPilotApi.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
[EnableRateLimiting("SensitivePolicy")]
public class CategoriesController(ICategoryService categoryService) : ControllerBase
{
  private readonly ICategoryService _categoryService = categoryService;

  [HttpGet]
  public async Task<IActionResult> GetAllCategories()
  {
    var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
    var categories = await _categoryService.GetAllAsync(userId);
    return Ok(categories);
  }

  [HttpGet("{categoryId:guid}")]
  public async Task<IActionResult> GetCategoryById([FromRoute] Guid categoryId)
  {
    var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
    var category = await _categoryService.GetByIdAsync(categoryId, userId);
    return category is null ? NotFound() : Ok(category);
  }

  [HttpPost]
  public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryDto dto)
  {
    var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
    var newCategory = await _categoryService.CreateAsync(dto, userId);
    return Ok(newCategory);
  }

  [HttpPut("{categoryId:guid}")]
  public async Task<IActionResult> UpdateCategory([FromRoute] Guid categoryId, [FromBody] UpdateCategoryDto dto)
  {
    var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
    var updatedCategory = await _categoryService.UpdateAsync(dto, categoryId, userId);
    return updatedCategory is null ? NotFound() : Ok(updatedCategory);
  }

  [HttpDelete("{categoryId:guid}")]
  public async Task<IActionResult> DeleteCategory([FromRoute] Guid categoryId)
  {
    var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
    var isDeleted = await _categoryService.DeleteAsync(categoryId, userId);
    return isDeleted ? NoContent() : NotFound();
  }
}