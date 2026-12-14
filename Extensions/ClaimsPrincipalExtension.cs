using System.Security.Claims;

namespace PennyPilotApi.Extensions;

public static class ClaimsPrincipalExtension
{
  public static Guid GetUserId(this ClaimsPrincipal user)
  {
    var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
    {
      throw new UnauthorizedAccessException("User ID Claim not found.");
    }

    return Guid.Parse(userId);
  }
}