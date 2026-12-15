using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Web;
using MinimalApis.Discovery;
using MyCountries.Web.Data;
using MyCountries.Web.Helpers;

var builder = WebApplication.CreateBuilder(args);

// MSAL / Microsoft Entra ID: the Vue SPA signs in with MSAL.js and sends an access token;
// the API validates that bearer token.
builder.Services
  .AddAuthentication(Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)
  .AddMicrosoftIdentityWebApi(builder.Configuration.GetSection("AzureAd"));
builder.Services.AddAuthorizationBuilder()
  .AddPolicy(AuthPolicies.ApiAccess, policy => policy
    .RequireAuthenticatedUser()
    .RequireScope(AuthPolicies.ApiScope));
builder.Services.AddProblemDetails();

builder.Services.AddDbContext<MyCountriesContext>(options =>
  options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IMyCountriesRepository, MyCountriesRepository>();
builder.Services.AddTransient<SampleDataInitializer>();
builder.Services.AddValidatorsFromAssemblyContaining<Program>();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
  app.MapOpenApi();

  using var scope = app.Services.CreateScope();
  await scope.ServiceProvider.GetRequiredService<SampleDataInitializer>().InitializeDataAsync();
}
else
{
  app.UseExceptionHandler();
  app.UseHsts();
}

app.UseStatusCodePages();

app.UseHttpsRedirection();
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();

app.MapApis();

// Unknown API paths are a 404, not the SPA page.
app.MapFallback("/api/{**path}", () => Results.NotFound());

// Vue SPA (history-mode routing) fallback
app.MapFallbackToFile("index.html");

app.Run();

public partial class Program;
