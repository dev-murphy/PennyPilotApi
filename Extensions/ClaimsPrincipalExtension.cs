using System.Security.Claims;

namespace PennyPilotApi.Extensions;

public static class ClaimsPrincipalExtension
{
  public static Guid GetUserId(this ClaimsPrincipal user)
  {
    var id = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (!string.IsNullOrEmpty(id) && Guid.TryParse(id, out Guid userId))
    {
      return userId;
    }
    else 
    {
      throw new UnauthorizedAccessException("User ID Claim not found.");
    }
  }
}