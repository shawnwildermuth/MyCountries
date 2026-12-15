namespace MyCountries.Web.Data;

public interface IMyCountriesRepository
{
  Task<IReadOnlyList<Visit>> GetLatestVisitsAsync(int number, CancellationToken cancellationToken = default);
  Task<IReadOnlyList<Visit>> GetVisitsByOwnerIdAsync(string ownerId, CancellationToken cancellationToken = default);
  Task<Guid> GetOrCreateShareIdAsync(string ownerId, CancellationToken cancellationToken = default);
  Task<string?> GetOwnerIdByShareIdAsync(Guid shareId, CancellationToken cancellationToken = default);
  Task<Visit?> GetVisitByIdAsync(int id, CancellationToken cancellationToken = default);
  Task<bool> AddVisitAsync(Visit newVisit, CancellationToken cancellationToken = default);
  Task<bool> UpdateVisitAsync(Visit visit, CancellationToken cancellationToken = default);
  Task<bool> DeleteVisitAsync(int id, CancellationToken cancellationToken = default);
}
