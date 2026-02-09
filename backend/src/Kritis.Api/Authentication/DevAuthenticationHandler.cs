using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Kritis.Api.Authentication;

/// <summary>
/// Development-only authentication. Enabled when Auth.Enabled=false.
/// DO NOT enable in production; it trusts inbound headers.
/// </summary>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Performance", "CA1812:Avoid uninstantiated internal classes")]
internal sealed class DevAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
  public const string SchemeName = "Dev";

  public DevAuthenticationHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder)
    : base(options, logger, encoder)
  {
  }

  protected override Task<AuthenticateResult> HandleAuthenticateAsync()
  {
    // Prefer explicit header to make dev identity visible in logs/requests.
    var subject = Request.Headers.TryGetValue("X-Debug-Subject", out var subValues)
      ? subValues.ToString()
      : "user:dev";

    var rolesHeader = Request.Headers.TryGetValue("X-Debug-Roles", out var roleValues)
      ? roleValues.ToString()
      : "kritis.admin";

    var roles = rolesHeader
      .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
      .Distinct(StringComparer.OrdinalIgnoreCase)
      .ToArray();

    var claims = new List<Claim>
    {
      new("sub", subject),
      new(ClaimTypes.NameIdentifier, subject),
      new(ClaimTypes.Name, subject)
    };

    // Emit both `roles` (common JWT claim) and ClaimTypes.Role (IsInRole default)
    claims.AddRange(roles.SelectMany(r => new[]
    {
      new Claim("roles", r),
      new Claim(ClaimTypes.Role, r)
    }));

    var identity = new ClaimsIdentity(claims, authenticationType: SchemeName);
    var principal = new ClaimsPrincipal(identity);
    var ticket = new AuthenticationTicket(principal, SchemeName);
    return Task.FromResult(AuthenticateResult.Success(ticket));
  }
}

