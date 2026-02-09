using System.Security.Claims;
using Kritis.Application.Authorization;
using Kritis.Application.Documents;
using Microsoft.Extensions.Options;

namespace Kritis.Infrastructure.Authorization;

public sealed class DocumentAuthorizationService : IDocumentAuthorizationService
{
  private readonly IOpenFgaClient _openFga;
  private readonly IOptionsMonitor<OpenFgaOptions> _openFgaOptions;

  public DocumentAuthorizationService(IOpenFgaClient openFga, IOptionsMonitor<OpenFgaOptions> openFgaOptions)
  {
    _openFga = openFga;
    _openFgaOptions = openFgaOptions;
  }

  public async Task<bool> CanReadAsync(ClaimsPrincipal principal, DocumentDto document, CancellationToken cancellationToken)
  {
    // RBAC: baseline coarse-grained access.
    if (principal.IsInRole(AppRoles.Admin) || principal.IsInRole(AppRoles.Reader) || principal.IsInRole(AppRoles.Writer))
      return true;

    // Owner always sees their own docs.
    var subject = principal.GetSubject();
    if (string.Equals(document.OwnerSubject, subject, StringComparison.Ordinal))
      return true;

    // ReBAC (OpenFGA): fine-grained access.
    if (_openFgaOptions.CurrentValue.Enabled)
    {
      // Example model:
      // - type user
      // - type document
      //   relations: owner, writer, viewer
      //   viewer = this or writer
      var allowed = await _openFga.CheckAsync(
        user: $"user:{subject}",
        relation: "viewer",
        @object: $"document:{document.Id:D}",
        cancellationToken);
      return allowed;
    }

    return false;
  }

  public Task<bool> CanWriteAsync(ClaimsPrincipal principal, CancellationToken cancellationToken)
  {
    var allowed = principal.IsInRole(AppRoles.Admin) || principal.IsInRole(AppRoles.Writer);
    return Task.FromResult(allowed);
  }
}

file static class ClaimsPrincipalExtensions
{
  public static string GetSubject(this ClaimsPrincipal principal) =>
    principal.FindFirst("sub")?.Value
    ?? principal.FindFirst(ClaimTypes.NameIdentifier)?.Value
    ?? "anonymous";
}

