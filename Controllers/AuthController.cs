using Microsoft.AspNetCore.Mvc;
using PennyPilotApi.Interfaces;
using PennyPilotApi.DTOs;
using Microsoft.AspNetCore.Authorization;

namespace PennyPilotApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthService authService): ControllerBase
{
  private readonly IAuthService _authService = authService;

  [HttpPost("login")]
  public async Task<IActionResult> Login(LoginDto dto)
  {
    var result = await _authService.LoginAsync(dto);
    return Ok(result);
  }

  [HttpPost("register")]
  public async Task<IActionResult> Register(CreateUserDto dto)
  {
    var result = await _authService.RegisterAsync(dto);
    return Ok(result);
  }

  [Authorize]
  [HttpPost("logout")]
  public async Task<IActionResult> Logout()
  {
    return Ok(new
    {
      Message = "Logged out successfully"
    });
  }
}