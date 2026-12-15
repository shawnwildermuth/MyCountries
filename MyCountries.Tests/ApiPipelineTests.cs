using System.Net;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using MyCountries.Web.Data;

namespace MyCountries.Tests;

public class ApiPipelineTests : IClassFixture<WebApplicationFactory<Program>>
{
  private readonly HttpClient _client;

  public ApiPipelineTests(WebApplicationFactory<Program> factory)
  {
    var repository = Substitute.For<IMyCountriesRepository>();
    repository.GetVisitsByOwnerIdAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns([]);
    repository.GetLatestVisitsAsync(Arg.Any<int>(), Arg.Any<CancellationToken>())
      .Returns([new Visit { Id = 1, OwnerId = "secret-owner", City = "Paris", Country = "France" }]);

    _client = factory.WithWebHostBuilder(builder =>
    {
      // Not Development, so startup doesn't try to migrate a real database.
      builder.UseEnvironment("Testing");
      builder.ConfigureTestServices(services =>
      {
        services.AddSingleton(repository);
        services.AddAuthentication(TestAuthHandler.SchemeName)
          .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(TestAuthHandler.SchemeName, _ => { });
      });
    }).CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") });
  }

  private async Task<HttpStatusCode> GetStatusAsync(string url, string? scope = null)
  {
    using var request = new HttpRequestMessage(HttpMethod.Get, url);
    if (scope is not null) { request.Headers.Add(TestAuthHandler.ScopeHeader, scope); }

    using var response = await _client.SendAsync(request);
    return response.StatusCode;
  }

  [Fact]
  public async Task GetVisitsAnonymousReturnsUnauthorized()
  {
    Assert.Equal(HttpStatusCode.Unauthorized, await GetStatusAsync("/api/visits"));
  }

  [Fact]
  public async Task GetVisitsWrongScopeReturnsForbidden()
  {
    Assert.Equal(HttpStatusCode.Forbidden, await GetStatusAsync("/api/visits", "something_else"));
  }

  [Fact]
  public async Task GetVisitsRequiredScopeReturnsOk()
  {
    Assert.Equal(HttpStatusCode.OK, await GetStatusAsync("/api/visits", "access_as_user"));
  }

  [Fact]
  public async Task GetLatestVisitsDoesNotExposeOwner()
  {
    var body = await _client.GetStringAsync("/api/visits/latest");

    Assert.Contains("Paris", body);
    Assert.DoesNotContain("secret-owner", body);
    Assert.DoesNotContain("ownerId", body, StringComparison.OrdinalIgnoreCase);
  }

  [Fact]
  public async Task GetUnknownApiPathReturnsNotFound()
  {
    Assert.Equal(HttpStatusCode.NotFound, await GetStatusAsync("/api/nope"));
  }
}
