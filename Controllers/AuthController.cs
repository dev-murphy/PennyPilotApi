using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.RateLimiting;

using PennyPilotApi.Interfaces;
using PennyPilotApi.DTOs.Auth;
using PennyPilotApi.DTOs.User;

namespace PennyPilotApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[EnableRateLimiting("fixed")]
public class AuthController(IAuthService authService) : ControllerBase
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
  public async Task<IActionResult> Logout(RefreshTokenRequest request)
  {
    await _authService.LogoutAsync(request.RefreshToken);
    return NoContent();
  }

  [HttpPost("refresh")]
  public async Task<IActionResult> Refresh(RefreshTokenRequest request)
  {
    var result = await _authService.RefreshTokenAsync(request.RefreshToken);
    return Ok(result);
  }
}