using Kritis.Application.Authorization;
using Microsoft.Extensions.Options;
using OpenFga.Sdk.Client;
using OpenFga.Sdk.Client.Model;

namespace Kritis.Infrastructure.Authorization;

public sealed class OpenFgaClientFacade : IOpenFgaClient
{
  private readonly IOptionsMonitor<OpenFgaOptions> _options;
  private readonly Lazy<OpenFgaClient> _client;

  public OpenFgaClientFacade(IOptionsMonitor<OpenFgaOptions> options)
  {
    _options = options;
    _client = new Lazy<OpenFgaClient>(CreateClient);
  }

  public async Task<bool> CheckAsync(string user, string relation, string @object, CancellationToken cancellationToken)
  {
    var opt = _options.CurrentValue;
    if (!opt.Enabled)
      return false;

    if (string.IsNullOrWhiteSpace(opt.StoreId))
      throw new InvalidOperationException("OpenFGA is enabled but OpenFga:StoreId is empty.");

    var body = new ClientCheckRequest
    {
      User = user,
      Relation = relation,
      Object = @object
    };

    var checkOptions = new ClientCheckOptions
    {
      AuthorizationModelId = string.IsNullOrWhiteSpace(opt.AuthorizationModelId) ? null : opt.AuthorizationModelId
    };

    var resp = await _client.Value.Check(body, checkOptions, cancellationToken);
    return resp.Allowed == true;
  }

  private OpenFgaClient CreateClient()
  {
    var opt = _options.CurrentValue;
    return new OpenFgaClient(new ClientConfiguration
    {
      ApiUrl = opt.ApiUrl,
      StoreId = string.IsNullOrWhiteSpace(opt.StoreId) ? null : opt.StoreId,
      AuthorizationModelId = string.IsNullOrWhiteSpace(opt.AuthorizationModelId) ? null : opt.AuthorizationModelId
    });
  }
}

