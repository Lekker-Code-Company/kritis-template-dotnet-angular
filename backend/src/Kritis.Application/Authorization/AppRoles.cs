namespace Kritis.Application.Authorization;

public static class AppRoles
{
  // RBAC baseline. In production, prefer centrally managed roles (IdP groups/roles)
  // and avoid inventing per-service role taxonomies.
  public const string Admin = "kritis.admin";
  public const string Writer = "kritis.writer";
  public const string Reader = "kritis.reader";
}

