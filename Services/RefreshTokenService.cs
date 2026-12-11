using Microsoft.EntityFrameworkCore.Update.Internal;
using PennyPilotApi.Data;
using PennyPilotApi.DTOs;
using PennyPilotApi.Interfaces;
using PennyPilotApi.Models;

namespace PennyPilotApi.Services;

public class RefreshTokenService(AppDbContext context, ITokenService tokenService): IRefreshTokenService
{
  private readonly AppDbContext _context = context;
  private readonly ITokenService _tokenService = tokenService;

  public async Task CreateAsync(Guid userId, string refreshToken)
  {
    var refreshTokenHash = _tokenService.HashRefreshToken(refreshToken);
    var refreshEntity = new RefreshToken
    {
      UserId = userId,
      TokenHash = refreshTokenHash,
      ExpiresAt = DateTime.UtcNow.AddDays(7)
    };

    _context.RefreshTokens.Add(refreshEntity);
    await _context.SaveChangesAsync();
  }

  public async Task<string> UpdateAsync(RefreshToken token)
  {
    var newRefreshToken = _tokenService.GenerateRefreshToken();
    var newRefreshTokenHash = _tokenService.HashRefreshToken(newRefreshToken);
    
    token.RevokedAt = DateTime.UtcNow;
    token.UpdatedAt = DateTime.UtcNow;
    token.ReplacedByTokenHash = newRefreshTokenHash;

    var refreshEntity = new RefreshToken
    {
      UserId = token.UserId,
      TokenHash = newRefreshTokenHash,
      ExpiresAt = DateTime.UtcNow.AddDays(7)
    };

    _context.RefreshTokens.Add(refreshEntity);
    await _context.SaveChangesAsync();

    if (newRefreshToken is null)
    {
      throw new InvalidOperationException(
        "Invalid or expired refresh token"
      );
    }
    
    return newRefreshToken;
  }
}