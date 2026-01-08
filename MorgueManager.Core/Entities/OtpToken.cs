using MorgueManager.Core.Common;

namespace MorgueManager.Core.Entities;

/// <summary>
/// OTP Token Entity - Quản lý mã OTP gửi qua email
/// </summary>
public class OtpToken : BaseEntity
{
    /// <summary>
    /// Email nhận OTP
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Mã OTP đã hash (SHA256)
    /// </summary>
    public string OtpCodeHash { get; set; } = string.Empty;

    /// <summary>
    /// Mục đích sử dụng OTP (Login, ResetPassword, Verification)
    /// </summary>
    public string Purpose { get; set; } = string.Empty;

    /// <summary>
    /// Thời gian hết hạn
    /// </summary>
    public DateTime ExpiresAt { get; set; }

    /// <summary>
    /// Đã sử dụng chưa
    /// </summary>
    public bool IsUsed { get; set; }

    /// <summary>
    /// Số lần thử sai
    /// </summary>
    public int AttemptCount { get; set; }

    /// <summary>
    /// IP address của người yêu cầu
    /// </summary>
    public string? IpAddress { get; set; }

    /// <summary>
    /// User Agent
    /// </summary>
    public string? UserAgent { get; set; }
}
