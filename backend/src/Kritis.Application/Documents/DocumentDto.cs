namespace Kritis.Application.Documents;

public sealed record DocumentDto(
  Guid Id,
  string Title,
  string Body,
  string OwnerSubject,
  DateTimeOffset CreatedAt,
  DateTimeOffset UpdatedAt)
{
  public static DocumentDto CreateNew(string title, string body, string ownerSubject)
  {
    var now = DateTimeOffset.UtcNow;
    return new DocumentDto(
      Id: Guid.NewGuid(),
      Title: title.Trim(),
      Body: body,
      OwnerSubject: ownerSubject,
      CreatedAt: now,
      UpdatedAt: now);
  }
}

