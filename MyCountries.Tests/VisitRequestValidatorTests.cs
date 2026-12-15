using MyCountries.Web.Models;
using MyCountries.Web.Validators;

namespace MyCountries.Tests;

public class VisitRequestValidatorTests
{
  private readonly VisitRequestValidator _validator = new();

  [Fact]
  public void ValidateValidRequestIsValid()
  {
    var result = _validator.Validate(new VisitRequest("Paris", "France", DateTime.Today, false, true, false, "ok"));
    Assert.True(result.IsValid);
  }

  [Fact]
  public void ValidateShortCityIsInvalid()
  {
    var result = _validator.Validate(new VisitRequest("Pa", "France", DateTime.Today, false, true, false, null));
    Assert.Contains(result.Errors, e => e.PropertyName == "City");
  }

  [Fact]
  public void ValidateLongNotesIsInvalid()
  {
    var result = _validator.Validate(new VisitRequest("Paris", "France", DateTime.Today, false, true, false, new string('x', 1025)));
    Assert.Contains(result.Errors, e => e.PropertyName == "Notes");
  }
}
