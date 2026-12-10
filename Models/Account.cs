namespace PennyPilotApi.Models;

public class Account: BaseEntity
{
  public Guid UserId { get; set; }
  public string Name { get; set; } = "";
  public AccountType AccountType { get; set; }
  public string Currency { get; set; } = "JMD";
}

public enum AccountType
{
  Bank,
  Cash,
  Wallet
}