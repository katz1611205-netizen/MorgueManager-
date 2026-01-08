namespace MorgueManager.Core.DTOs;

/// <summary>
/// DTO yêu cầu gửi OTP
/// </summary>
public class OtpRequestDto
{
    /// <summary>
    /// Email nhận OTP
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Mục đích (Login, ResetPassword, Verification)
    /// </summary>
    public string Purpose { get; set; } = string.Empty;
}

/// <summary>
/// DTO xác thực OTP
/// </summary>
public class OtpValidationDto
{
    /// <summary>
    /// Email đã nhận OTP
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Mã OTP (6 chữ số)
    /// </summary>
    public string OtpCode { get; set; } = string.Empty;

    /// <summary>
    /// Mục đích cần khớp
    /// </summary>
    public string Purpose { get; set; } = string.Empty;
}

/// <summary>
/// DTO phản hồi OTP
/// </summary>
public class OtpResponseDto
{
    /// <summary>
    /// Thành công hay không
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// Thông báo
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Thời gian hết hạn (nếu gửi thành công)
    /// </summary>
    public DateTime? ExpiresAt { get; set; }

    /// <summary>
    /// Số giây còn lại trước khi có thể gửi lại
    /// </summary>
    public int? RetryAfterSeconds { get; set; }

    /// <summary>
    /// Số lần thử còn lại
    /// </summary>
    public int? AttemptsRemaining { get; set; }
}
