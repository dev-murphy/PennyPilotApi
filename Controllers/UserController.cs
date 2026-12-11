using Microsoft.AspNetCore.Mvc;
using PennyPilotApi.DTOs;
using PennyPilotApi.Interfaces;

namespace PennyPilotApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController(IUserService userService) : ControllerBase
{
  private readonly IUserService _userService = userService;

  [HttpGet]
  public async Task<IActionResult> GetUsers()
  {
    var users = await _userService.GetAllAsync();
    return Ok(users);
  }

  [HttpGet("email")]
  public async Task<IActionResult> GetUserByEmail([FromQuery] string email)
  {
    var user = await _userService.GetByEmailAsync(email);
    return user is null ? NotFound() : Ok(user);
  }

  [HttpPut]
  public async Task<IActionResult> UpdateUser([FromBody] UpdateUserDto dto)
  {
    var user = await _userService.UpdateAsync(dto);
    return user is null ? NotFound() : Ok(user);
  }

  [HttpDelete("{id:guid}")]
  public async Task<IActionResult> DeleteUser([FromRoute] Guid id)
  {
    var isDeleted = await _userService.DeleteAsync(id);
    return !isDeleted ? NotFound() : Ok(isDeleted);
  }
}
