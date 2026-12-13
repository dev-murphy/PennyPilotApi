namespace PennyPilotApi.Models;

public class Category: BaseEntity
{
  public string Name { get; set; } = "";
  public TransactionType Type { get; set; }
  public Guid? UserId { get; set; } = null;
  public User? User { get; set; } = null;
}