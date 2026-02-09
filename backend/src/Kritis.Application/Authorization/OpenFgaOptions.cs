using System.ComponentModel.DataAnnotations;

namespace Kritis.Application.Authorization;

public sealed class OpenFgaOptions
{
  public bool Enabled { get; init; }

  [Required]
  public string ApiUrl { get; init; } = "http://openfga:8080";

  // Optional for template (depends on how you provision stores/models).
  public string StoreId { get; init; } = string.Empty;
  public string AuthorizationModelId { get; init; } = string.Empty;
}

