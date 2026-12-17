using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PennyPilotApi.Data;
using PennyPilotApi.DTOs.Auth;
using PennyPilotApi.Interfaces;
using PennyPilotApi.Models;

namespace PennyPilotApi.Services;

public class RefreshTokenService(
  AppDbContext context,
  ITokenService tokenService,
  IOptions<JwtSettings> jwtSettings)
: IRefreshTokenService
{
  private readonly AppDbContext _context = context;
  private readonly ITokenService _tokenService = tokenService;
  private readonly JwtSettings _jwtSettings = jwtSettings.Value;

  public async Task<DateTime> CreateAsync(Guid userId, string refreshToken)
  {
    var now = DateTime.UtcNow;
    var refreshTokenExpiresAt = now.AddDays(_jwtSettings.RefreshTokenExpirationDays);
    var refreshTokenHash = _tokenService.HashRefreshToken(refreshToken);
    var refreshEntity = new RefreshToken
    {
      UserId = userId,
      TokenHash = refreshTokenHash,
      ExpiresAt = refreshTokenExpiresAt,
      FamilyId = Guid.NewGuid(),
      FamilyExpiresAt = now.AddDays(_jwtSettings.FamilyExpirationDays)
    };
    _context.RefreshTokens.Add(refreshEntity);
    await _context.SaveChangesAsync();

    return refreshTokenExpiresAt;
  }

  public async Task<(User User, string NewRefreshToken, DateTime RefreshTokenExpiryTime)> RotateAsync(string token)
  {
    var now = DateTime.UtcNow;
    var tokenHash = _tokenService.HashRefreshToken(token);
    var newToken = _tokenService.GenerateRefreshToken();
    var newHash = _tokenService.HashRefreshToken(newToken);

    await using var tx = await _context.Database.BeginTransactionAsync();

    var claimed = await _context.RefreshTokens
      .Where(t => t.TokenHash == tokenHash
          && t.RevokedAt == null
          && t.ExpiresAt > now
          && t.FamilyExpiresAt > now)
      .ExecuteUpdateAsync(s => s
        .SetProperty(t => t.RevokedAt, now)
        .SetProperty(t => t.UpdatedAt, now)
        .SetProperty(t => t.ReplacedByTokenHash, newHash)
      );

    var stored = await _context.RefreshTokens
      .AsNoTracking()
      .Include(t => t.User)
      .FirstOrDefaultAsync(t => t.TokenHash == tokenHash);

    if (claimed == 0)
    {
      if (stored?.ReplacedByTokenHash != null)
      {
        await RevokeFamilyByIdAsync(stored.FamilyId);
        await tx.CommitAsync();
      }
      throw new UnauthorizedAccessException("Invalid or expired refresh token.");
    }

    _context.RefreshTokens.Add(new RefreshToken
    {
      UserId = stored!.UserId,
      TokenHash = newHash,
      FamilyId = stored.FamilyId,
      FamilyExpiresAt = stored.FamilyExpiresAt,
      ExpiresAt = now.AddDays(_jwtSettings.RefreshTokenExpirationDays) < stored.FamilyExpiresAt ? now.AddDays(_jwtSettings.RefreshTokenExpirationDays) : stored.FamilyExpiresAt
    });

    await _context.SaveChangesAsync();
    await tx.CommitAsync();
    return (stored.User, newToken, stored.ExpiresAt);
  }

  public async Task RevokeFamilyAsync(string refreshToken, Guid userId)
  {
    var tokenHash = _tokenService.HashRefreshToken(refreshToken);
    var familyId = await _context.RefreshTokens
      .Where(t => t.TokenHash == tokenHash && t.UserId == userId)
      .Select(t => (Guid?)t.FamilyId)
      .FirstOrDefaultAsync();

    if (familyId is null) return;
    
    await RevokeFamilyByIdAsync(familyId.Value);
  }

  private Task<int> RevokeFamilyByIdAsync(Guid familyId)
  {
    var now = DateTime.UtcNow;
    return _context.RefreshTokens
      .Where(t => t.FamilyId == familyId && t.RevokedAt == null)
      .ExecuteUpdateAsync(s => s
        .SetProperty(t => t.RevokedAt, now)
        .SetProperty(t => t.UpdatedAt, now)
      );
  }
}