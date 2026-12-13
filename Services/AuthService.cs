using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

using PennyPilotApi.DTOs.User;
using PennyPilotApi.DTOs.Auth;
using PennyPilotApi.Models;
using PennyPilotApi.Interfaces;
using PennyPilotApi.Data;

namespace PennyPilotApi.Services;

public class AuthService(
  AppDbContext context,
  IUserService userService,
  IRefreshTokenService refreshTokenService,
  ITokenService tokenService,
  IPasswordHasher<User> passwordHasher) 
: IAuthService
{
  private readonly AppDbContext _context = context;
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

    var token = _tokenService.CreateToken(user.Id.ToString(), "User");
    var refreshToken = _tokenService.GenerateRefreshToken();
    await _refreshTokenService.CreateAsync(user.Id, refreshToken);

    return new AuthResponseDto
    {
      AccessToken = token,
      TokenType = "Bearer",
      RefreshToken = refreshToken,
      ExpiresAt = DateTime.UtcNow.AddHours(1),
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

    var token = _tokenService.CreateToken(user.Id.ToString(), "User");
    var refreshToken = _tokenService.GenerateRefreshToken();

    await _refreshTokenService.CreateAsync(user.Id, refreshToken);

    return new AuthResponseDto
    {
      AccessToken = token,
      RefreshToken = refreshToken,
      TokenType = "Bearer",
      ExpiresAt = DateTime.UtcNow.AddHours(1),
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
    var tokenHash = _tokenService.HashRefreshToken(token);

    var storedToken = await _context.RefreshTokens
      .Include(x => x.User)
      .FirstOrDefaultAsync(x => x.TokenHash == tokenHash);

    if (storedToken == null || storedToken.RevokedAt != null || storedToken.ExpiresAt <= DateTime.UtcNow)
    {
      throw new UnauthorizedAccessException(
        "Invalid or expired refresh token."
      );
    }

    var newAccessToken = _tokenService.CreateToken(storedToken.User.Id.ToString(), storedToken.User.Role);
    var newRefreshToken = await _refreshTokenService.UpdateAsync(storedToken);

    return new AuthResponseDto
    {
      AccessToken = newAccessToken,
      RefreshToken = newRefreshToken,
      ExpiresAt = DateTime.UtcNow.AddMinutes(15)
    };
  }


  public async Task LogoutAsync(string token, Guid userId)
  {
    var tokenHash = _tokenService.HashRefreshToken(token);
    var storedToken = await _context.RefreshTokens.FirstOrDefaultAsync(x => x.TokenHash == tokenHash && x.UserId == userId);

    if (storedToken == null || storedToken.RevokedAt != null) return;
    storedToken.RevokedAt = DateTime.UtcNow;

    await _context.SaveChangesAsync();
  }
}