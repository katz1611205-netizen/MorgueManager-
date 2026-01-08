using MorgueManager.Core.Common;

namespace MorgueManager.Core.Entities;

/// <summary>
/// Analytics data for OTP usage
/// </summary>
public class OtpAnalytics : BaseEntity
{
    /// <summary>
    /// Ngày thống kê
    /// </summary>
    public DateTime Date { get; set; }

    /// <summary>
    /// Mục đích (Login, ResetPassword, Verification)
    /// </summary>
    public string Purpose { get; set; } = string.Empty;

    /// <summary>
    /// Tổng số OTP được tạo
    /// </summary>
    public int TotalGenerated { get; set; }

    /// <summary>
    /// Số OTP thành công
    /// </summary>
    public int SuccessfulVerifications { get; set; }

    /// <summary>
    /// Số OTP thất bại
    /// </summary>
    public int FailedVerifications { get; set; }

    /// <summary>
    /// Số OTP hết hạn chưa dùng
    /// </summary>
    public int ExpiredUnused { get; set; }

    /// <summary>
    /// Thời gian xác thực trung bình (giây)
    /// </summary>
    public double AverageVerificationTime { get; set; }

    /// <summary>
    /// Số lần gửi lại OTP
    /// </summary>
    public int ResendCount { get; set; }

    /// <summary>
    /// Số IP bị block
    /// </summary>
    public int BlockedIpCount { get; set; }
}
