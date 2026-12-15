namespace PennyPilotApi.Models;

public class Transfer: BaseEntity
{
  public Guid SourceAccountId { get; set; }
  public Account SourceAccount { get; set; } = null!;

  public Guid DestinationAccountId { get; set; }
  public Account DestinationAccount { get; set; } = null!;

  public decimal SourceAmount { get; set; }
  public decimal DestinationAmount { get; set; }

  public DateOnly TransferDate { get; set; }

  public string? Description { get; set; }

  public Guid UserId { get; set; }
  public User User { get; set; } = null!;

  public ICollection<Transaction> Transactions { get; set; } = [];
}