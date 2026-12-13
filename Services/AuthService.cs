using Microsoft.AspNetCore.Identity;

using PennyPilotApi.DTOs.User;
using PennyPilotApi.DTOs.Auth;
using PennyPilotApi.Models;
using PennyPilotApi.Interfaces;

namespace PennyPilotApi.Services;

public class AuthService(
  IUserService userService,
  IRefreshTokenService refreshTokenService,
  ITokenService tokenService,
  IPasswordHasher<User> passwordHasher) 
: IAuthService
{
  private readonly IUserService _userService = userService;
  private readonly IRefreshTokenService _refreshTokenService = refreshTokenService;
  private readonly ITokenService _tokenService = tokenService;
  private readonly IPasswordHasher<User> _passwordHasher = passwordHasher;

  public async Task<AuthResponseDto> RegisterAsync(CreateUserDto dto)
  {
    var result = await _userService.CreateAsync(dto);
    var user = await _userService.GetByIdAsync(result.Id) ?? throw new InvalidOperationException(
      "User could not be retreived after registration"
    );

    var expiryToken = DateTime.UtcNow.AddMinutes(20);

    var token = _tokenService.CreateToken(user.Id.ToString(), user.Role, expiryToken);
    var refreshToken = _tokenService.GenerateRefreshToken();


    await _refreshTokenService.CreateAsync(user.Id, refreshToken);

    return new AuthResponseDto
    {
      AccessToken = token,
      TokenType = "Bearer",
      RefreshToken = refreshToken,
      ExpiresAt = expiryToken,
      User = new UserResponseDto
      {
        Id = result.Id,
        FirstName = result.FirstName,
        LastName = result.LastName,
        Email = result.Email,
        Role = result.Role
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

    var now = DateTime.UtcNow;
    var expiryTime = DateTime.UtcNow.AddHours(1);
    var token = _tokenService.CreateToken(user.Id.ToString(), user.Role, expiryTime);
    var refreshToken = _tokenService.GenerateRefreshToken();

    await _refreshTokenService.CreateAsync(user.Id, refreshToken);

    return new AuthResponseDto
    {
      AccessToken = token,
      RefreshToken = refreshToken,
      TokenType = "Bearer",
      ExpiresAt = expiryTime,
      User = new UserResponseDto
      {
        Id = user.Id,
        FirstName = user.FirstName,
        LastName = user.LastName,
        Email = user.Email,
        Role = user.Role
      }
    };
  }

  public async Task<AuthResponseDto> RefreshTokenAsync(string token)
  {
    var (user, newRefreshToken) = await _refreshTokenService.RotateAsync(token);
    var expiryTime = DateTime.UtcNow.AddMinutes(15);
    var newAccessToken = _tokenService.CreateToken(user.Id.ToString(), user.Role, expiryTime);

    return new AuthResponseDto
    {
      AccessToken = newAccessToken,
      RefreshToken = newRefreshToken,
      ExpiresAt = expiryTime
    };
  }


  public async Task LogoutAsync(string token, Guid userId)
  {
    await _refreshTokenService.RevokeFamilyAsync(token, userId);
  }
}