using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace MyCountries.Tests;

/// <summary>Stands in for Entra ID: the X-Test-Scope header signs in a user holding that scope.</summary>
public class TestAuthHandler(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder)
  : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
  public const string SchemeName = "Test";
  public const string ScopeHeader = "X-Test-Scope";

  protected override Task<AuthenticateResult> HandleAuthenticateAsync()
  {
    if (!Request.Headers.TryGetValue(ScopeHeader, out var scope))
    {
      return Task.FromResult(AuthenticateResult.NoResult());
    }

    var identity = new ClaimsIdentity(
      [new Claim("tid", "tenant1"), new Claim("oid", "user1"), new Claim("scp", scope.ToString())], SchemeName);
    var ticket = new AuthenticationTicket(new ClaimsPrincipal(identity), SchemeName);

    return Task.FromResult(AuthenticateResult.Success(ticket));
  }
}
