using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.RateLimiting;

using PennyPilotApi.DTOs.User;
using PennyPilotApi.Interfaces;
using System.Security.Claims;

namespace PennyPilotApi.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
[EnableRateLimiting("SensitivePolicy")]
public class UsersController(IUserService userService) : ControllerBase
{
  private readonly IUserService _userService = userService;

  [HttpGet]
  [Authorize(Roles = "Admin")]
  public async Task<IActionResult> GetUsers([FromQuery] string? email)
  {
    if (email is not null)
    {
      var user = await _userService.GetByEmailAsync(email);
      return user is null ? NotFound() : Ok(user);
    }

    var users = await _userService.GetAllAsync();
    return Ok(users);
  }

  [HttpGet("me")]
  public async Task<IActionResult> GetCurrentUser()
  {
    var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ??
      throw new UnauthorizedAccessException(
        "Unauthorized access to user information"
      );

    if (Guid.TryParse(userId, out Guid id))
    {
      var user = await _userService.GetByIdAsync(id);
      
      return user is null ? NotFound() : 
      Ok(new UserResponseDto
      {
        Id = user.Id,
        FirstName = user.FirstName,
        LastName = user.LastName,
        Email = user.Email,
        Role = user.Role
      });
    }
    else
    {
      throw new InvalidOperationException(
        "Invalid user information."
      );
    }
  }

  [HttpPut]
  [Authorize(Roles = "Admin")]
  public async Task<IActionResult> UpdateUser([FromBody] UpdateUserDto dto)
  {
    var user = await _userService.UpdateAsync(dto);
    return user is null ? NotFound() : Ok(user);
  }

  [HttpDelete("{id:guid}")]
  [Authorize(Roles = "Admin")]
  public async Task<IActionResult> DeleteUser([FromRoute] Guid id)
  {
    var isDeleted = await _userService.DeleteAsync(id);
    return !isDeleted ? NotFound() : NoContent();
  }
}
