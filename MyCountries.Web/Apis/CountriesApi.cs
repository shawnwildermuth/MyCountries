using MinimalApis.Discovery;

namespace MyCountries.Web.Apis;

public class CountriesApi : IApi
{
  public void Register(IEndpointRouteBuilder app)
  {
    app.MapGet("/api/countries", Get).WithTags("Countries").AllowAnonymous();
  }

  public static IEnumerable<string> Get() => ISO3166.Country.List.Select(c => c.Name);
}
