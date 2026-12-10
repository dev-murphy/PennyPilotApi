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
    if (user is null) return NotFound();
    return Ok(user);
  }

  [HttpPut("email")]
  public async Task<IActionResult> UpdateUser(
    [FromQuery] string email,
    [FromBody] UpdateUserDto dto)
  {
    var user = await _userService.GetByEmailAsync(email);
    if (user is null) return NotFound();
    await _userService.UpdateAsync(dto);
    return Ok(user);
  }

  [HttpDelete("email")]
  public async Task<IActionResult> DeleteUser([FromQuery] string email)
  {
    var isDeleted = await _userService.DeleteAsync(email);
    if (isDeleted) return NotFound();
    return Ok(isDeleted);
  }
}