using MorgueManager.Core.Common;

namespace MorgueManager.Core.Entities;

/// <summary>
/// Trusted device fingerprints for OTP bypass
/// </summary>
public class TrustedDevice : BaseEntity
{
    /// <summary>
    /// Email của user
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Device fingerprint (hash của browser + OS info)
    /// </summary>
    public string DeviceFingerprint { get; set; } = string.Empty;

    /// <summary>
    /// Tên thiết bị (user-defined hoặc auto-generated)
    /// </summary>
    public string DeviceName { get; set; } = string.Empty;

    /// <summary>
    /// Browser info
    /// </summary>
    public string? BrowserInfo { get; set; }

    /// <summary>
    /// OS info
    /// </summary>
    public string? OsInfo { get; set; }

    /// <summary>
    /// IP Address khi trust
    /// </summary>
    public string? IpAddress { get; set; }

    /// <summary>
    /// Ngày trust
    /// </summary>
    public DateTime TrustedAt { get; set; }

    /// <summary>
    /// Hết hạn sau N ngày (default 30)
    /// </summary>
    public DateTime ExpiresAt { get; set; }

    /// <summary>
    /// Lần cuối sử dụng
    /// </summary>
    public DateTime? LastUsedAt { get; set; }

    /// <summary>
    /// Đã revoke chưa
    /// </summary>
    public bool IsRevoked { get; set; }

    /// <summary>
    /// Ngày revoke
    /// </summary>
    public DateTime? RevokedAt { get; set; }
}
