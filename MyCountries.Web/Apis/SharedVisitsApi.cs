using Microsoft.AspNetCore.Http.HttpResults;
using MinimalApis.Discovery;
using MyCountries.Web.Data;
using MyCountries.Web.Helpers;
using MyCountries.Web.Models;

namespace MyCountries.Web.Apis;

public class SharedVisitsApi : IApi
{
  public void Register(IEndpointRouteBuilder app)
  {
    app.MapGet("/api/shared/{shareId:guid}", GetAsync).WithTags("Sharing").AllowAnonymous();
  }

  public static async Task<Results<Ok<IReadOnlyList<VisitResponse>>, NotFound>> GetAsync(
    Guid shareId, IMyCountriesRepository repository, CancellationToken cancellationToken)
  {
    var ownerId = await repository.GetOwnerIdByShareIdAsync(shareId, cancellationToken);
    if (ownerId is null) { return TypedResults.NotFound(); }

    var visits = await repository.GetVisitsByOwnerIdAsync(ownerId, cancellationToken);
    return TypedResults.Ok(visits.ToResponses());
  }
}
