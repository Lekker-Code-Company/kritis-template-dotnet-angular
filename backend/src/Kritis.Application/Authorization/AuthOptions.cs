using System.ComponentModel.DataAnnotations;

namespace Kritis.Application.Authorization;

public sealed class AuthOptions
{
  public bool Enabled { get; init; } = true;

  [Required]
  public JwtOptions Jwt { get; init; } = new();

  public sealed class JwtOptions
  {
    [Required]
    public string Authority { get; init; } = string.Empty;

    [Required]
    public string Audience { get; init; } = string.Empty;

    public bool RequireHttpsMetadata { get; init; } = true;
  }
}

