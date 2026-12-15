namespace PennyPilotApi.Models;

public class Account: BaseEntity
{
  public Guid UserId { get; set; }
  public User User { get; set; } = null!;
  
  public string Name { get; set; } = "";
  public AccountType AccountType { get; set; }
  
  public string CurrencyCode { get; set; } = "JMD";
  public Currency Currency { get; set; } = null!;
  
  public decimal OriginalBalance { get; set; }
}

public enum AccountType
{
  Bank,
  Cash,
  Wallet,
  CreditCard,
  DebitCard
}