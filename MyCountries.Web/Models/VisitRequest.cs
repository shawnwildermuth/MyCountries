namespace MyCountries.Web.Models;

public record VisitRequest(
  string City,
  string Country,
  DateTime VisitDate,
  bool ForWork,
  bool ForFun,
  bool FirstVisit,
  string? Notes,
  int Duration = 0);
