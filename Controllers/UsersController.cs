using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.RateLimiting;

using PennyPilotApi.DTOs.User;
using PennyPilotApi.Interfaces;
using PennyPilotApi.Services;
using PennyPilotApi.Extensions;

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
      return user is null ? NotFound() : Ok(UserService.MapToResponse(user));
    }

    var users = await _userService.GetAllAsync();
    return Ok(users);
  }

  [HttpPost]
  [Authorize(Roles = "Admin")]
  public async Task<IActionResult> CreateUser([FromBody] CreateUserDto dto)
  {
    var user = await _userService.CreateAsync(dto);
    return Ok(UserService.MapToResponse(user));
  }

  [HttpGet("{id:guid}")]
  [Authorize(Roles = "Admin")]
  public async Task<IActionResult> GetUserById([FromRoute] Guid id)
  {
    var user = await _userService.GetByIdAsync(id);
    return Ok(UserService.MapToResponse(user));
  }

  [HttpGet("me")]
  public async Task<IActionResult> GetCurrentUser()
  {
    var userId = User.GetUserId();
    var user = await _userService.GetByIdAsync(userId);
    return Ok(UserService.MapToResponse(user));
  }

  [HttpPut("me")]
  public async Task<IActionResult> UpdateCurrentUser([FromBody] UpdateUserDto dto)
  {
    var userId = User.GetUserId();
    var updatedUser = await _userService.UpdateAsync(dto, userId);
    return Ok(updatedUser);
  }

  [HttpPut("{id:guid}")]
  [Authorize(Roles = "Admin")]
  public async Task<IActionResult> UpdateUser([FromBody] UpdateUserDto dto, [FromRoute] Guid id)
  {
    var user = await _userService.UpdateAsync(dto, id);
    return Ok(user);
  }

  [HttpDelete("{id:guid}")]
  [Authorize(Roles = "Admin")]
  public async Task<IActionResult> DeleteUser([FromRoute] Guid id)
  {
    var userId = User.GetUserId();
    await _userService.DeleteAsync(id, userId);
    return NoContent();
  }
}
