using System.Security.Claims;
using Kritis.Application.Documents;

namespace Kritis.Application.Authorization;

public interface IDocumentAuthorizationService
{
  Task<bool> CanReadAsync(ClaimsPrincipal principal, DocumentDto document, CancellationToken cancellationToken);
  Task<bool> CanWriteAsync(ClaimsPrincipal principal, CancellationToken cancellationToken);
}

