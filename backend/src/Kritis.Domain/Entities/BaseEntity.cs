namespace Kritis.Domain.Entities;

/// <summary>
/// Base entity with audit fields.
/// NIS-2 Requirement: All data changes must be auditable.
/// </summary>
public abstract class BaseEntity : IAuditableEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }
    public string? DeletedBy { get; set; }
}

public interface IAuditableEntity
{
    DateTimeOffset CreatedAt { get; set; }
    DateTimeOffset UpdatedAt { get; set; }
    string? CreatedBy { get; set; }
    string? UpdatedBy { get; set; }
}

/// <summary>
/// User entity with security considerations.
/// </summary>
public class User : BaseEntity
{
    public string Email { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    
    // GOOD PRACTICE: Store external identity provider ID, not local passwords
    public string? ExternalId { get; set; }
    public string? IdentityProvider { get; set; }
    
    // GOOD PRACTICE: Track security-relevant events
    public DateTimeOffset? LastLoginAt { get; set; }
    public int FailedLoginAttempts { get; set; }
    public DateTimeOffset? LockedUntil { get; set; }
    
    // GOOD PRACTICE: MFA status
    public bool IsMfaEnabled { get; set; }
    
    // ========================================================================
    // BAD EXAMPLE - NEVER STORE PASSWORDS LIKE THIS:
    // ========================================================================
    // public string Password { get; set; }  // BAD: Plain text password
    // public string PasswordMd5 { get; set; }  // BAD: Weak hash
    // public string PasswordSha1 { get; set; }  // BAD: Weak hash
    // ========================================================================
}

/// <summary>
/// Document entity for demonstrating ReBAC.
/// </summary>
public class Document : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    
    // GOOD PRACTICE: Store encrypted content for sensitive documents
    public bool IsEncrypted { get; set; }
    public string? EncryptedContent { get; set; }
    
    // Owner for ReBAC
    public Guid OwnerId { get; set; }
    public User? Owner { get; set; }
}

/// <summary>
/// Audit log entity for security monitoring.
/// NIS-2 Requirement: Maintain comprehensive audit logs.
/// </summary>
public class AuditLog : BaseEntity
{
    public string Action { get; set; } = string.Empty;
    public string EntityType { get; set; } = string.Empty;
    public string? EntityId { get; set; }
    public string? UserId { get; set; }
    public string? UserName { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    
    // GOOD PRACTICE: Store before/after state for changes
    public string? OldValues { get; set; }
    public string? NewValues { get; set; }
    
    // GOOD PRACTICE: Correlation ID for distributed tracing
    public string? CorrelationId { get; set; }
    
    // Timestamp with timezone
    public DateTimeOffset Timestamp { get; set; } = DateTimeOffset.UtcNow;
}
