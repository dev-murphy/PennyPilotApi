namespace PennyPilotApi.Services;

public interface ITokenService
{
  string CreateToken(string userId, string role);
}