namespace PennyPilotApi.DTOs.Currency;

public class CurrencySeedDto
{
  public string Name { get; set; } = "";
  public List<string> Country { get; set; } = [];
  public string Symbol { get; set; } = "";
  public int Precision { get; set; }
}