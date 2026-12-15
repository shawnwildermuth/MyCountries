using MyCountries.Web.Data;
using MyCountries.Web.Models;

namespace MyCountries.Web.Helpers;

public static class VisitMappings
{
  public static VisitResponse ToResponse(this Visit v) =>
    new(v.Id, v.City, v.Country, v.VisitDate, v.ForWork, v.ForFun, v.FirstVisit, v.Notes, v.Duration);

  public static IReadOnlyList<VisitResponse> ToResponses(this IEnumerable<Visit> visits) =>
    [.. visits.Select(ToResponse)];
}
