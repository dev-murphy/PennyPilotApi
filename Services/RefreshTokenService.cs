using Microsoft.EntityFrameworkCore;
using PennyPilotApi.Data;
using PennyPilotApi.Interfaces;
using PennyPilotApi.Models;

namespace PennyPilotApi.Services;

public class RefreshTokenService(AppDbContext context, ITokenService tokenService): IRefreshTokenService
{
  private readonly AppDbContext _context = context;
  private readonly ITokenService _tokenService = tokenService;

  public async Task CreateAsync(Guid userId, string refreshToken)
  {
    var now = DateTime.UtcNow;
    var refreshTokenHash = _tokenService.HashRefreshToken(refreshToken);
    var refreshEntity = new RefreshToken
    {
      UserId = userId,
      TokenHash = refreshTokenHash,
      ExpiresAt = now.AddDays(7),
      FamilyId = Guid.NewGuid(),
      FamilyExpiresAt = now.AddDays(30)
    };
    _context.RefreshTokens.Add(refreshEntity);
    await _context.SaveChangesAsync();
  }

  public async Task<(User User, string NewRefreshToken)> RotateAsync(string token)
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
        await _context.RefreshTokens
          .Where(t => t.FamilyId == stored.FamilyId && t.RevokedAt == null)
          .ExecuteUpdateAsync(s => s.SetProperty(t => t.RevokedAt, now));
      }
      throw new UnauthorizedAccessException("Invalid or expired refresh token.");
    }

    _context.RefreshTokens.Add(new RefreshToken
    {
      UserId = stored!.UserId,
      TokenHash = newHash,
      FamilyId = stored.FamilyId,
      FamilyExpiresAt = stored.FamilyExpiresAt,
      ExpiresAt = now.AddDays(7) > stored.FamilyExpiresAt ? now.AddDays(7) : stored.FamilyExpiresAt
    });

    await _context.SaveChangesAsync();
    await tx.CommitAsync();
    return (stored.User, newToken);
  }

  public async Task RevokeFamilyAsync(string refreshToken, Guid userId)
  {
    var tokenHash = _tokenService.HashRefreshToken(refreshToken);
    var familyId = await _context.RefreshTokens
      .Where(t => t.TokenHash == refreshToken && t.UserId == userId)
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