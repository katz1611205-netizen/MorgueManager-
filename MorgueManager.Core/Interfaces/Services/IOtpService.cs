using MorgueManager.Core.DTOs;

namespace MorgueManager.Core.Interfaces.Services;

/// <summary>
/// Service quản lý OTP (One-Time Password)
/// </summary>
public interface IOtpService
{
    /// <summary>
    /// Tạo và gửi OTP qua email
    /// </summary>
    /// <param name="email">Email nhận OTP</param>
    /// <param name="purpose">Mục đích (Login, ResetPassword, Verification)</param>
    /// <param name="ipAddress">IP address của người yêu cầu</param>
    /// <param name="userAgent">User Agent</param>
    /// <returns>Kết quả gửi OTP</returns>
    Task<OtpResponseDto> GenerateOtpAsync(string email, string purpose, string? ipAddress = null, string? userAgent = null);

    /// <summary>
    /// Xác thực OTP
    /// </summary>
    /// <param name="email">Email đã nhận OTP</param>
    /// <param name="otpCode">Mã OTP (6 chữ số)</param>
    /// <param name="purpose">Mục đích cần khớp</param>
    /// <returns>True nếu OTP hợp lệ</returns>
    Task<OtpResponseDto> ValidateOtpAsync(string email, string otpCode, string purpose);

    /// <summary>
    /// Gửi lại OTP (có giới hạn thời gian)
    /// </summary>
    /// <param name="email">Email nhận OTP</param>
    /// <param name="purpose">Mục đích</param>
    /// <param name="ipAddress">IP address</param>
    /// <param name="userAgent">User Agent</param>
    /// <returns>Kết quả gửi lại OTP</returns>
    Task<OtpResponseDto> ResendOtpAsync(string email, string purpose, string? ipAddress = null, string? userAgent = null);

    /// <summary>
    /// Hủy OTP (ví dụ: khi user đăng xuất hoặc đổi ý)
    /// </summary>
    /// <param name="email">Email</param>
    /// <param name="purpose">Mục đích</param>
    /// <returns>True nếu hủy thành công</returns>
    Task<bool> InvalidateOtpAsync(string email, string purpose);

    /// <summary>
    /// Cleanup OTP hết hạn (chạy định kỳ)
    /// </summary>
    /// <returns>Số OTP đã xóa</returns>
    Task<int> CleanupExpiredOtpsAsync();
}
