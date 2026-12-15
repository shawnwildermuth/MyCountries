using Microsoft.EntityFrameworkCore;

namespace MyCountries.Web.Data;

public class SampleDataInitializer(MyCountriesContext context)
{
  public async Task InitializeDataAsync(CancellationToken cancellationToken = default)
  {
    await context.Database.MigrateAsync(cancellationToken);

    if (await context.Visits.AnyAsync(cancellationToken)) { return; }

    const string owner = "sample";

    context.Visits.AddRange(
      new Visit
      {
        OwnerId = owner,
        Country = "France",
        City = "Paris",
        VisitDate = new DateTime(2014, 6, 4),
        Duration = 31,
        Notes = "Start of our round-the-world trip",
        ForFun = true,
        FirstVisit = true
      },
      new Visit
      {
        OwnerId = owner,
        Country = "United Kingdom",
        City = "London",
        VisitDate = new DateTime(2014, 7, 2),
        Duration = 28,
        Notes = "Our visit to the UK",
        ForWork = true,
        ForFun = true
      });

    await context.SaveChangesAsync(cancellationToken);
  }
}
