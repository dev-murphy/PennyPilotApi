namespace PennyPilotApi.Models;

public class Currency: BaseEntity
{
  public string Code { get; set; } = "";
  public string Name { get; set; } = "";
  public string Symbol { get; set; } = "";
  public bool IsActive { get; set; }
}