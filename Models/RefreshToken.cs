namespace PennyPilotApi.Models;

public class RefreshToken: BaseEntity
{
  public Guid UserId { get; set; }
  public User User { get; set; } = null!;
  public string TokenHash { get; set; } = "";
  public DateTime ExpiresAt { get; set; }
  public DateTime? RevokedAt { get; set; }
  public string? ReplacedByTokenHash { get; set; }
  public Guid FamilyId { get; set; }
  public DateTime FamilyExpiresAt { get; set; }
}