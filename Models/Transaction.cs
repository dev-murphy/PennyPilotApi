namespace PennyPilotApi.Models;

public class Transaction: BaseEntity
{
  public Guid UserId { get; set; }
  public User User { get; set; } = null!;

  public Guid? CategoryId { get; set; }
  public Category? Category { get; set; }

  public Guid AccountId { get; set; }
  public Account Account { get; set; } = null!;

  public Guid? TransferAccountId { get; set; }
  public Account? TransferAccount { get; set; }

  public TransactionType TransactionType { get; set; }
  public BalanceCorrectionType? BalanceCorrectionType { get; set; }
  public TransferDirection? TransferDirection { get; set; }

  public decimal Amount { get; set; }
  public string? Description { get; set; }
  public DateOnly TransactionDate { get; set; }
}

public enum TransactionType
{
  Income,
  Expense,
  BalanceCorrection,
  Transfer
}

public enum BalanceCorrectionType
{
  Increase,
  Decrease
}

public enum TransferDirection
{
  Incoming,
  Outgoing
}