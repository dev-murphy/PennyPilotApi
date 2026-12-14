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
  public decimal Amount { get; set; }
  public string CurrencyCode { get; set; } = "JMD";
  public Currency Currency { get; set; } = null!;
  public string? Description { get; set; }
  public DateOnly TransactionDate { get; set; }
}

public enum TransactionType
{
  Income,
  Expense,
  BalanceCorrection
}