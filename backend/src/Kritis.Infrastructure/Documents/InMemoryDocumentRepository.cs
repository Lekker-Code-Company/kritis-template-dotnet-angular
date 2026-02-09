using System.Collections.Concurrent;
using Kritis.Application.Documents;

namespace Kritis.Infrastructure.Documents;

public sealed class InMemoryDocumentRepository : IDocumentRepository
{
  private readonly ConcurrentDictionary<Guid, DocumentDto> _docs = new();

  public Task<DocumentDto?> GetAsync(Guid id, CancellationToken cancellationToken)
  {
    _docs.TryGetValue(id, out var doc);
    return Task.FromResult(doc);
  }

  public Task UpsertAsync(DocumentDto document, CancellationToken cancellationToken)
  {
    _docs.AddOrUpdate(document.Id, document, (_, existing) => document with { CreatedAt = existing.CreatedAt });
    return Task.CompletedTask;
  }
}

