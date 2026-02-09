namespace Kritis.Infrastructure.Authorization;

public interface IOpenFgaClient
{
  Task<bool> CheckAsync(string user, string relation, string @object, CancellationToken cancellationToken);
}

