using Microsoft.EntityFrameworkCore;
using MyCountries.Web.Data;

namespace MyCountries.Tests;

public class MyCountriesRepositoryTests
{
  private static MyCountriesRepository CreateRepository() =>
    new(new MyCountriesContext(new DbContextOptionsBuilder<MyCountriesContext>()
      .UseInMemoryDatabase(Guid.NewGuid().ToString())
      .Options));

  [Fact]
  public async Task GetOrCreateShareIdAsyncCalledTwiceReturnsSameId()
  {
    var repository = CreateRepository();

    var first = await repository.GetOrCreateShareIdAsync("a");
    var second = await repository.GetOrCreateShareIdAsync("a");

    Assert.Equal(first, second);
    Assert.Equal("a", await repository.GetOwnerIdByShareIdAsync(first));
  }

  [Fact]
  public async Task GetOwnerIdByShareIdAsyncUnknownIdReturnsNull()
  {
    var repository = CreateRepository();

    Assert.Null(await repository.GetOwnerIdByShareIdAsync(Guid.NewGuid()));
  }

  [Fact]
  public async Task GetVisitsByOwnerIdAsyncExcludesOtherOwners()
  {
    var repository = CreateRepository();
    await repository.AddVisitAsync(new Visit { OwnerId = "a", City = "Paris", Country = "France" });
    await repository.AddVisitAsync(new Visit { OwnerId = "b", City = "Rome", Country = "Italy" });

    var visits = await repository.GetVisitsByOwnerIdAsync("a");

    Assert.Equal("Paris", Assert.Single(visits).City);
  }
}
