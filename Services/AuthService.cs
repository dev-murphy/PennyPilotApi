using PennyPilotApi.DTOs;
using PennyPilotApi.Models;
using PennyPilotApi.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace PennyPilotApi.Services;

public class AuthService(
  IUserService userService,
  ITokenService tokenService,
  IPasswordHasher<User> passwordHasher) 
: IAuthService
{
  private readonly IUserService _userService = userService;
  private readonly ITokenService _tokenService = tokenService;
  private readonly IPasswordHasher<User> _passwordHasher = passwordHasher;

  public async Task<AuthResponseDto> RegisterAsync(CreateUserDto dto)
  {
    var result = await _userService.CreateAsync(dto);
    var user = await _userService.GetByIdAsync(result.Id) ?? throw new InvalidOperationException(
      "User could not be retreived after registration"
    );

    var token = _tokenService.CreateToken(user.Id.ToString(), "");

    return new AuthResponseDto
    {
      AccessToken = token,
      TokenType = "Bearer",
      ExpiresAt = DateTime.UtcNow.AddHours(1),
      User = new UserResponseDto
      {
        Id = result.Id,
        FirstName = result.FirstName,
        LastName = result.LastName,
        Email = result.Email
      }
    };
  }

  public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
  {
    var response = await _userService.GetByEmailAsync(dto.Email) ?? throw new UnauthorizedAccessException(
      "Invalid email or password."
    );

    var user = await _userService.GetByIdAsync(response.Id) ?? throw new UnauthorizedAccessException(
      "User not found"
    );
   
    var result = _passwordHasher.VerifyHashedPassword(
      user,
      user.PasswordHash,
      dto.Password
    );

    if (result is PasswordVerificationResult.Failed)
    {
      throw new UnauthorizedAccessException(
        "Invalid email or password."
      );
    }

    if (result is PasswordVerificationResult.SuccessRehashNeeded)
    {
      user.PasswordHash = _passwordHasher.HashPassword(
        user,
        dto.Password
      );

      await _userService.UpdatePasswordHashAsync(user);
    }

    var token = _tokenService.CreateToken(user.Email, "User");

    return new AuthResponseDto
    {
      AccessToken = token,
      TokenType = "Bearer",
      ExpiresAt = DateTime.UtcNow.AddHours(1),
      User = new UserResponseDto
      {
        Id = user.Id,
        FirstName = user.FirstName,
        LastName = user.LastName,
        Email = user.Email
      }
    };
  }

  public Task LogoutAsync()
  {
    return Task.CompletedTask;
  }
}