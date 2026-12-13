namespace PennyPilotApi.Models;

public class Currency: BaseEntity
{
  public string Code { get; set; } = "";
  public string Name { get; set; } = "";
  public string Symbol { get; set; } = "";
  public int Precision { get; set; }
  public List<string> Country { get; set; } = [];
  public bool IsActive { get; set; }
}