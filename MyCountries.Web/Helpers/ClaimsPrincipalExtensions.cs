using Microsoft.Identity.Web;
using System.Security.Claims;

namespace MyCountries.Web.Helpers;

public static class ClaimsPrincipalExtensions
{
  /// <summary>
  /// Stable, unique owner key from the access token: tenant ID + object ID.
  /// Never authorize on preferred_username or email: they can change and are not unique.
  /// </summary>
  public static string? GetOwnerId(this ClaimsPrincipal user)
  {
    var tenantId = user.GetTenantId();
    var objectId = user.GetObjectId();

    return string.IsNullOrEmpty(tenantId) || string.IsNullOrEmpty(objectId) ? null : $"{tenantId}.{objectId}";
  }
}
