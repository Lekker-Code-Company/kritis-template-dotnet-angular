namespace Kritis.Domain.Interfaces;

/// <summary>
/// Encryption service interface.
/// </summary>
public interface IEncryptionService
{
    string Encrypt(string plaintext);
    string Decrypt(string ciphertext);
}

/// <summary>
/// Password hashing service interface.
/// </summary>
public interface IPasswordHashingService
{
    string HashPassword(string password);
    bool VerifyPassword(string password, string hash);
    bool NeedsRehash(string hash);
}

/// <summary>
/// Secret service interface for Key Vault operations.
/// </summary>
public interface ISecretService
{
    Task<string> GetSecretAsync(string secretName);
    Task SetSecretAsync(string secretName, string secretValue);
    Task DeleteSecretAsync(string secretName);
}

/// <summary>
/// Audit service interface.
/// </summary>
public interface IAuditService
{
    Task LogAsync(AuditEntry entry);
    Task<IEnumerable<AuditEntry>> GetAuditLogsAsync(AuditQuery query);
}

public record AuditEntry(
    string Action,
    string EntityType,
    string? EntityId,
    string? UserId,
    string? UserName,
    string? IpAddress,
    object? OldValues,
    object? NewValues,
    string? CorrelationId);

public record AuditQuery(
    string? EntityType = null,
    string? EntityId = null,
    string? UserId = null,
    DateTimeOffset? FromDate = null,
    DateTimeOffset? ToDate = null,
    int Skip = 0,
    int Take = 100);
