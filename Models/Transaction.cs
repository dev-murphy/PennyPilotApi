namespace PennyPilotApi.Models;

public class Transaction()
{
  public Guid Id { get; set; }
  public Guid UserId { get; set; }
  public Guid? CategoryId { get; set; }
  public TransactionType Type { get; set; }
  public decimal Amount { get; set; }
  public string Currency { get; set; } = "JMD";
  public string? Description { get; set; }
  public DateOnly TransactionDate { get; set; }
  public DateTime CreatedAt { get; set; }
  public DateTime UpdatedAt { get; set; }
}

public enum TransactionType
{
  Income,
  Expense,
  BalanceCorrection
}