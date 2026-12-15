namespace MyCountries.Web.Models;

/// <summary>What the API returns for a visit. Deliberately carries nothing that identifies the owner.</summary>
public record VisitResponse(
  int Id,
  string City,
  string Country,
  DateTime VisitDate,
  bool ForWork,
  bool ForFun,
  bool FirstVisit,
  string? Notes,
  int Duration);
