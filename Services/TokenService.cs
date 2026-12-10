using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using PennyPilotApi.Interfaces;

namespace PennyPilotApi.Services;

public class TokenService(IConfiguration configuration) : ITokenService
{
  public string CreateToken(string userId, string role)
  {
    var claims = new[]
    {
      new Claim(ClaimTypes.NameIdentifier, userId),
      new Claim(ClaimTypes.Role, role)
    };

    var key = new SymmetricSecurityKey(
      Encoding.UTF8.GetBytes(
        configuration["Jwt:Key"]!
      )
    );

    var credentials = new SigningCredentials(
      key,
      SecurityAlgorithms.HmacSha256
    );

    var token = new JwtSecurityToken(
      issuer: configuration["Jwt:Issuer"],
      audience: configuration["Jwt:Audience"],
      claims: claims,
      expires: DateTime.UtcNow.AddMinutes(20),
      signingCredentials: credentials
    );

    return new JwtSecurityTokenHandler().WriteToken(token);
  }
}