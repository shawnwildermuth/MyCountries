using Microsoft.AspNetCore.Http.HttpResults;
using MinimalApis.Discovery;
using MyCountries.Web.Data;
using MyCountries.Web.Helpers;
using MyCountries.Web.Models;
using System.Security.Claims;

namespace MyCountries.Web.Apis;

public class ShareApi : IApi
{
  public void Register(IEndpointRouteBuilder app)
  {
    // POST because it creates the share link the first time (sharing is opt-in).
    app.MapPost("/api/share", PostAsync).WithTags("Sharing").RequireAuthorization(AuthPolicies.ApiAccess);
  }

  public static async Task<Results<Ok<ShareResponse>, ForbidHttpResult>> PostAsync(
    ClaimsPrincipal user, IMyCountriesRepository repository, CancellationToken cancellationToken)
  {
    var ownerId = user.GetOwnerId();
    if (ownerId is null) { return TypedResults.Forbid(); }

    var shareId = await repository.GetOrCreateShareIdAsync(ownerId, cancellationToken);
    return TypedResults.Ok(new ShareResponse(shareId));
  }
}
