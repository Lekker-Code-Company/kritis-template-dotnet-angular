using System.ComponentModel.DataAnnotations;

namespace Kritis.Application.Documents;

public sealed class CreateDocumentRequest
{
  [Required]
  [MinLength(3)]
  [MaxLength(200)]
  public string Title { get; init; } = string.Empty;

  [Required]
  [MinLength(1)]
  [MaxLength(20_000)]
  public string Body { get; init; } = string.Empty;
}

