using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Cryptography;
using System.Security.Claims;
using System.Text;

using PennyPilotApi.Interfaces;
using PennyPilotApi.Enums;

namespace PennyPilotApi.Services;

public class TokenService(IConfiguration configuration) : ITokenService
{
  public string CreateToken(string userId, UserRole role, DateTime expiryTime)
  {
    var claims = new[]
    {
      new Claim(ClaimTypes.NameIdentifier, userId),
      new Claim(ClaimTypes.Role, role.ToString())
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
      expires: expiryTime,
      signingCredentials: credentials
    );

    return new JwtSecurityTokenHandler().WriteToken(token);
  }

  public string GenerateRefreshToken()
  {
    var randomBytes = RandomNumberGenerator.GetBytes(64);
    return Convert.ToBase64String(randomBytes);
  }

  public string HashRefreshToken(string token)
  {
    var bytes = SHA256.HashData(
      Encoding.UTF8.GetBytes(token)
    );
    return Convert.ToBase64String(bytes);
  }
}