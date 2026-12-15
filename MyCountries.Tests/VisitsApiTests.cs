using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
using NSubstitute;
using MyCountries.Web.Apis;
using MyCountries.Web.Data;
using MyCountries.Web.Models;

namespace MyCountries.Tests;

public class VisitsApiTests
{
  private const string Me = "tenant1.user1";

  private static ClaimsPrincipal User(string tenantId = "tenant1", string objectId = "user1") =>
    new(new ClaimsIdentity(
      [new Claim("tid", tenantId), new Claim("oid", objectId), new Claim("preferred_username", "me@x.com")], "test"));

  private static readonly VisitRequest Request =
    new("Paris", "France", new DateTime(2014, 6, 4), false, true, true, null);

  [Fact]
  public async Task GetAsyncReturnsOnlyCurrentUsersVisits()
  {
    var repo = Substitute.For<IMyCountriesRepository>();
    repo.GetVisitsByOwnerIdAsync(Me, Arg.Any<CancellationToken>())
      .Returns([new Visit { Id = 1, OwnerId = Me }]);

    var result = await VisitsApi.GetAsync(User(), repo, CancellationToken.None);

    var ok = Assert.IsType<Ok<IReadOnlyList<VisitResponse>>>(result.Result);
    Assert.Single(ok.Value!);
  }

  [Fact]
  public async Task GetAsyncTokenWithoutObjectIdForbids()
  {
    var repo = Substitute.For<IMyCountriesRepository>();
    var user = new ClaimsPrincipal(new ClaimsIdentity([new Claim("preferred_username", "me@x.com")], "test"));

    var result = await VisitsApi.GetAsync(user, repo, CancellationToken.None);

    Assert.IsType<ForbidHttpResult>(result.Result);
  }

  [Fact]
  public async Task PostAsyncSetsOwnerFromTenantAndObjectId()
  {
    var repo = Substitute.For<IMyCountriesRepository>();
    repo.AddVisitAsync(Arg.Any<Visit>(), Arg.Any<CancellationToken>()).Returns(true);

    var result = await VisitsApi.PostAsync(Request, User(), repo, CancellationToken.None);

    Assert.IsType<Created<VisitResponse>>(result.Result);
    await repo.Received().AddVisitAsync(Arg.Is<Visit>(v => v.OwnerId == Me), Arg.Any<CancellationToken>());
  }

  [Fact]
  public async Task PutAsyncSameUserNameInAnotherTenantForbids()
  {
    var repo = Substitute.For<IMyCountriesRepository>();
    repo.GetVisitByIdAsync(1, Arg.Any<CancellationToken>()).Returns(new Visit { Id = 1, OwnerId = Me });

    var result = await VisitsApi.PutAsync(1, Request, User("tenant2"), repo, CancellationToken.None);

    Assert.IsType<ForbidHttpResult>(result.Result);
    await repo.DidNotReceive().UpdateVisitAsync(Arg.Any<Visit>(), Arg.Any<CancellationToken>());
  }

  [Fact]
  public async Task DeleteAsyncMissingVisitReturnsNotFound()
  {
    var repo = Substitute.For<IMyCountriesRepository>();

    var result = await VisitsApi.DeleteAsync(5, User(), repo, CancellationToken.None);

    Assert.IsType<NotFound>(result.Result);
  }
}
