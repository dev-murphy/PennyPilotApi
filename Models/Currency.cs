namespace PennyPilotApi.Models;

public class Currency()
{
  public Guid Id { get; set; }
  public string Code { get; set; } = "";
  public string Name { get; set; } = "";
  public string Symbol { get; set; } = "";
  public bool IsActive { get; set; }
}