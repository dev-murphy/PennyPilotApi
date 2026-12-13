using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using PennyPilotApi.DTOs.Category;
using PennyPilotApi.Interfaces;

namespace PennyPilotApi.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class CategoriesController(ICategoryService categoryService) : ControllerBase
{
  private readonly ICategoryService _categoryService = categoryService;

  [HttpGet]
  public async Task<IActionResult> GetAllCategories()
  {
    var id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    Guid? userId = id is null ? null : Guid.Parse(id);
    var categories = await _categoryService.GetAllAsync(userId);
    return Ok(categories);
  }

  [HttpGet("{categoryId:guid}")]
  public async Task<IActionResult> GetCategoryById([FromRoute] Guid categoryId)
  {
    var id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    Guid? userId = id is null ? null : Guid.Parse(id);
    var category = await _categoryService.GetByIdAsync(categoryId, userId);

    return category is null ? NotFound() : Ok(category);
  }

  [HttpPost]
  public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryDto dto)
  {
    var id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (Guid.TryParse(id, out Guid userId))
    {
      var newCategory = await _categoryService.CreateAsync(dto, userId);
      return Ok(newCategory);
    }
    else
    {
      return Unauthorized();
    }
  }

  [HttpPut("{categoryId:guid}")]
  public async Task<IActionResult> UpdateCategory([FromRoute] Guid categoryId, [FromBody] UpdateCategoryDto dto)
  {
    var id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (Guid.TryParse(id, out Guid userId))
    {
      var updatedCategory = await _categoryService.UpdateAsync(dto, categoryId, userId);
      return updatedCategory is null ? NotFound() : Ok(updatedCategory);
    }
    else
    {
      return Unauthorized();
    }
  }

  [HttpDelete("{categoryId:guid}")]
  public async Task<IActionResult> DeleteCategory([FromRoute] Guid categoryId)
  {
    var id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (Guid.TryParse(id, out Guid userId))
    {
      var isDeleted = await _categoryService.DeleteAsync(categoryId, userId);
      return isDeleted ? NoContent() : NotFound();
    }
    else
    {
      return Unauthorized();
    }
  }
}