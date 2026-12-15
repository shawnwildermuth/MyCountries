using FluentValidation;
using MyCountries.Web.Models;

namespace MyCountries.Web.Validators;

public class VisitRequestValidator : AbstractValidator<VisitRequest>
{
  public VisitRequestValidator()
  {
    RuleFor(v => v.City).NotEmpty().MinimumLength(3).MaximumLength(128);
    RuleFor(v => v.Country).NotEmpty().MaximumLength(128);
    RuleFor(v => v.VisitDate).NotEmpty();
    RuleFor(v => v.Notes).MaximumLength(1024);
    RuleFor(v => v.Duration).GreaterThanOrEqualTo(0);
  }
}
