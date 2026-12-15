using Microsoft.EntityFrameworkCore;

namespace MyCountries.Web.Data;

public class MyCountriesRepository(MyCountriesContext context) : IMyCountriesRepository
{
  public async Task<IReadOnlyList<Visit>> GetVisitsByOwnerIdAsync(string ownerId, CancellationToken cancellationToken = default)
  {
    return await context.Visits
      .AsNoTracking()
      .Where(v => v.OwnerId == ownerId)
      .OrderBy(v => v.VisitDate)
      .ToListAsync(cancellationToken);
  }

  public async Task<Guid> GetOrCreateShareIdAsync(string ownerId, CancellationToken cancellationToken = default)
  {
    var link = await context.ShareLinks.FirstOrDefaultAsync(s => s.OwnerId == ownerId, cancellationToken);
    if (link is null)
    {
      // Guid.NewGuid is random, so the public URL can't be derived from the user.
      link = new ShareLink { OwnerId = ownerId, ShareId = Guid.NewGuid() };
      context.ShareLinks.Add(link);
      await context.SaveChangesAsync(cancellationToken);
    }

    return link.ShareId;
  }

  public async Task<string?> GetOwnerIdByShareIdAsync(Guid shareId, CancellationToken cancellationToken = default)
  {
    return await context.ShareLinks
      .Where(s => s.ShareId == shareId)
      .Select(s => s.OwnerId)
      .FirstOrDefaultAsync(cancellationToken);
  }

  public async Task<IReadOnlyList<Visit>> GetLatestVisitsAsync(int number, CancellationToken cancellationToken = default)
  {
    return await context.Visits
      .AsNoTracking()
      .OrderByDescending(v => v.VisitDate)
      .Take(number)
      .ToListAsync(cancellationToken);
  }

  public async Task<Visit?> GetVisitByIdAsync(int id, CancellationToken cancellationToken = default)
  {
    return await context.Visits.FirstOrDefaultAsync(v => v.Id == id, cancellationToken);
  }

  public async Task<bool> AddVisitAsync(Visit newVisit, CancellationToken cancellationToken = default)
  {
    context.Visits.Add(newVisit);
    return await context.SaveChangesAsync(cancellationToken) > 0;
  }

  public async Task<bool> UpdateVisitAsync(Visit visit, CancellationToken cancellationToken = default)
  {
    context.Visits.Update(visit);
    return await context.SaveChangesAsync(cancellationToken) > 0;
  }

  public async Task<bool> DeleteVisitAsync(int id, CancellationToken cancellationToken = default)
  {
    var visit = await GetVisitByIdAsync(id, cancellationToken);
    if (visit is null) { return false; }

    context.Visits.Remove(visit);
    return await context.SaveChangesAsync(cancellationToken) > 0;
  }
}
