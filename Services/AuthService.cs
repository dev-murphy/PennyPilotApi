using Microsoft.AspNetCore.Identity;

using PennyPilotApi.DTOs.User;
using PennyPilotApi.DTOs.Auth;
using PennyPilotApi.Models;
using PennyPilotApi.Interfaces;
using Microsoft.Extensions.Options;

namespace PennyPilotApi.Services;

public class AuthService(
  IUserService userService,
  IRefreshTokenService refreshTokenService,
  ITokenService tokenService,
  IPasswordHasher<User> passwordHasher,
  IOptions<JwtSettings> jwtSettngs) 
: IAuthService
{
  private readonly IUserService _userService = userService;
  private readonly IRefreshTokenService _refreshTokenService = refreshTokenService;
  private readonly ITokenService _tokenService = tokenService;
  private readonly IPasswordHasher<User> _passwordHasher = passwordHasher;
  private readonly JwtSettings _jwtSettings = jwtSettngs.Value;

  public async Task<AuthResponseDto> RegisterAsync(CreateUserDto dto)
  {
    var user = await _userService.CreateAsync(dto);
    var expiryToken = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes);

    var token = _tokenService.CreateToken(user.Id.ToString(), user.Role, expiryToken);
    var refreshToken = _tokenService.GenerateRefreshToken();
    
    var refreshTokenExpiresAt = await _refreshTokenService.CreateAsync(user.Id, refreshToken);
    return new AuthResponseDto
    {
      AccessToken = token,
      TokenType = "Bearer",
      RefreshToken = refreshToken,
      ExpiresAt = expiryToken,
      RefreshTokenExpiresAt = refreshTokenExpiresAt,
      User = UserService.MapToResponse(user)
    };
  }

  public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
  {
    var normalizedEmail = dto.Email.Trim().ToLowerInvariant();
    var user = await _userService.GetByEmailAsync(normalizedEmail) ??
      throw new UnauthorizedAccessException(
        "Invalid email or password."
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

    var expiryTime = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes);
    var token = _tokenService.CreateToken(user.Id.ToString(), user.Role, expiryTime);
    var refreshToken = _tokenService.GenerateRefreshToken();
    var refreshTokenExpiresAt = await _refreshTokenService.CreateAsync(user.Id, refreshToken);

    return new AuthResponseDto
    {
      AccessToken = token,
      RefreshToken = refreshToken,
      TokenType = "Bearer",
      ExpiresAt = expiryTime,
      RefreshTokenExpiresAt = refreshTokenExpiresAt,
      User = UserService.MapToResponse(user)
    };
  }

  public async Task<AuthResponseDto> RefreshTokenAsync(string token)
  {
    var (user, newRefreshToken, refreshTokenExpiresAt) = await _refreshTokenService.RotateAsync(token);
    var expiryTime = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes);
    var newAccessToken = _tokenService.CreateToken(user.Id.ToString(), user.Role, expiryTime);

    return new AuthResponseDto
    {
      AccessToken = newAccessToken,
      RefreshToken = newRefreshToken,
      ExpiresAt = expiryTime,
      TokenType = "Bearer",
      RefreshTokenExpiresAt = refreshTokenExpiresAt,
      User = UserService.MapToResponse(user)
    };
  }

  public async Task LogoutAsync(string token, Guid userId)
  {
    await _refreshTokenService.RevokeFamilyAsync(token, userId);
  }
}