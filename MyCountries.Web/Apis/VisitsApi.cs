using Microsoft.AspNetCore.Http.HttpResults;
using MinimalApis.Discovery;
using MyCountries.Web.Data;
using MyCountries.Web.Helpers;
using MyCountries.Web.Models;
using System.Security.Claims;

namespace MyCountries.Web.Apis;

public class VisitsApi : IApi
{
  public void Register(IEndpointRouteBuilder app)
  {
    var group = app.MapGroup("/api/visits").WithTags("Visits");

    group.MapGet("latest", GetLatestAsync).AllowAnonymous();

    var secured = group.MapGroup("").RequireAuthorization(AuthPolicies.ApiAccess);
    secured.MapGet("", GetAsync);
    secured.MapGet("{id:int}", GetByIdAsync);
    secured.MapPost("", PostAsync).AddEndpointFilter<ValidationFilter<VisitRequest>>();
    secured.MapPut("{id:int}", PutAsync).AddEndpointFilter<ValidationFilter<VisitRequest>>();
    secured.MapDelete("{id:int}", DeleteAsync);
  }

  public static async Task<Ok<IReadOnlyList<VisitResponse>>> GetLatestAsync(
    IMyCountriesRepository repository, CancellationToken cancellationToken)
  {
    var visits = await repository.GetLatestVisitsAsync(5, cancellationToken);
    return TypedResults.Ok(visits.ToResponses());
  }

  public static async Task<Results<Ok<IReadOnlyList<VisitResponse>>, ForbidHttpResult>> GetAsync(
    ClaimsPrincipal user, IMyCountriesRepository repository, CancellationToken cancellationToken)
  {
    var ownerId = user.GetOwnerId();
    if (ownerId is null) { return TypedResults.Forbid(); }

    var visits = await repository.GetVisitsByOwnerIdAsync(ownerId, cancellationToken);
    return TypedResults.Ok(visits.ToResponses());
  }

  public static async Task<Results<Ok<VisitResponse>, NotFound, ForbidHttpResult>> GetByIdAsync(
    int id, ClaimsPrincipal user, IMyCountriesRepository repository, CancellationToken cancellationToken)
  {
    var visit = await repository.GetVisitByIdAsync(id, cancellationToken);
    if (visit is null) { return TypedResults.NotFound(); }
    if (!IsOwner(visit, user)) { return TypedResults.Forbid(); }

    return TypedResults.Ok(visit.ToResponse());
  }

  public static async Task<Results<Created<VisitResponse>, BadRequest, ForbidHttpResult>> PostAsync(
    VisitRequest request, ClaimsPrincipal user, IMyCountriesRepository repository, CancellationToken cancellationToken)
  {
    var ownerId = user.GetOwnerId();
    if (ownerId is null) { return TypedResults.Forbid(); }

    var visit = new Visit { OwnerId = ownerId };
    Apply(visit, request);

    if (!await repository.AddVisitAsync(visit, cancellationToken)) { return TypedResults.BadRequest(); }

    return TypedResults.Created($"/api/visits/{visit.Id}", visit.ToResponse());
  }

  public static async Task<Results<Ok<VisitResponse>, NotFound, ForbidHttpResult, BadRequest>> PutAsync(
    int id, VisitRequest request, ClaimsPrincipal user, IMyCountriesRepository repository, CancellationToken cancellationToken)
  {
    var visit = await repository.GetVisitByIdAsync(id, cancellationToken);
    if (visit is null) { return TypedResults.NotFound(); }
    if (!IsOwner(visit, user)) { return TypedResults.Forbid(); }

    Apply(visit, request);

    if (!await repository.UpdateVisitAsync(visit, cancellationToken)) { return TypedResults.BadRequest(); }

    return TypedResults.Ok(visit.ToResponse());
  }

  public static async Task<Results<Ok, NotFound, ForbidHttpResult, BadRequest>> DeleteAsync(
    int id, ClaimsPrincipal user, IMyCountriesRepository repository, CancellationToken cancellationToken)
  {
    var visit = await repository.GetVisitByIdAsync(id, cancellationToken);
    if (visit is null) { return TypedResults.NotFound(); }
    if (!IsOwner(visit, user)) { return TypedResults.Forbid(); }

    if (!await repository.DeleteVisitAsync(id, cancellationToken)) { return TypedResults.BadRequest(); }

    return TypedResults.Ok();
  }

  private static bool IsOwner(Visit visit, ClaimsPrincipal user) =>
    string.Equals(visit.OwnerId, user.GetOwnerId(), StringComparison.Ordinal);

  private static void Apply(Visit visit, VisitRequest request)
  {
    visit.City = request.City;
    visit.Country = request.Country;
    visit.VisitDate = request.VisitDate;
    visit.ForWork = request.ForWork;
    visit.ForFun = request.ForFun;
    visit.FirstVisit = request.FirstVisit;
    visit.Notes = request.Notes;
    visit.Duration = request.Duration;
  }
}
