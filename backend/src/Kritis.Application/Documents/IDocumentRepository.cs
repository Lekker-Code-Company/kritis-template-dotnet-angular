namespace Kritis.Application.Documents;

public interface IDocumentRepository
{
  Task<DocumentDto?> GetAsync(Guid id, CancellationToken cancellationToken);
  Task UpsertAsync(DocumentDto document, CancellationToken cancellationToken);
}

