using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.RateLimiting;

using PennyPilotApi.Interfaces;
using PennyPilotApi.DTOs.Auth;
using PennyPilotApi.DTOs.User;
using System.Security.Claims;

namespace PennyPilotApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthService authService) : ControllerBase
{
  private readonly IAuthService _authService = authService;

  [HttpPost("login")]
  [EnableRateLimiting("LoginPolicy")]
  public async Task<IActionResult> Login(LoginDto dto)
  {
    var result = await _authService.LoginAsync(dto);
    return Ok(result);
  }

  [HttpPost("register")]
  [EnableRateLimiting("RegisterPolicy")]
  public async Task<IActionResult> Register(CreateUserDto dto)
  {
    var result = await _authService.RegisterAsync(dto);
    return Ok(result);
  }

  [Authorize]
  [HttpPost("logout")]
  public async Task<IActionResult> Logout(RefreshTokenRequest request)
  {
    var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
    await _authService.LogoutAsync(request.RefreshToken, userId);
    return NoContent();
  }

  [HttpPost("refresh")]
  [EnableRateLimiting("RefreshTokenPolicy")]
  public async Task<IActionResult> Refresh(RefreshTokenRequest request)
  {
    var result = await _authService.RefreshTokenAsync(request.RefreshToken);
    return Ok(result);
  }
}