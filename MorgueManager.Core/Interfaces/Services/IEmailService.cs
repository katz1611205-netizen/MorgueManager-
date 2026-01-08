using MorgueManager.Core.Common;
using MorgueManager.Core.DTOs;

namespace MorgueManager.Core.Interfaces.Services;

/// <summary>
/// Email service interface - Phase 4
/// </summary>
public interface IEmailService
{
    /// <summary>
    /// Gửi email với message tùy chỉnh
    /// </summary>
    Task<ServiceResult<EmailSendResult>> SendEmailAsync(EmailMessage message);

    /// <summary>
    /// Gửi email báo cáo
    /// </summary>
    Task<ServiceResult<EmailSendResult>> SendReportEmailAsync(SendReportEmailRequest request);

    /// <summary>
    /// Gửi email test để kiểm tra cấu hình SMTP
    /// </summary>
    Task<ServiceResult<EmailSendResult>> SendTestEmailAsync(string recipientEmail);

    /// <summary>
    /// Gửi email cho scheduled report
    /// </summary>
    Task<ServiceResult<EmailSendResult>> SendScheduledReportEmailAsync(
        string reportType,
        DateTime fromDate,
        DateTime toDate,
        string exportFormat,
        List<string> recipients);

    /// <summary>
    /// Gửi email nhắc nhở về thi thể quá hạn
    /// </summary>
    Task<ServiceResult<EmailSendResult>> SendOverdueReminderEmailAsync(
        List<string> recipients,
        int criticalCount,
        int warningCount);

    /// <summary>
    /// Validate email settings
    /// </summary>
    Task<ServiceResult<bool>> ValidateEmailSettingsAsync();

    /// <summary>
    /// Gửi email chứa mã OTP
    /// </summary>
    Task<ServiceResult<EmailSendResult>> SendOtpEmailAsync(
        string recipientEmail,
        string otpCode,
        string purpose,
        DateTime expiresAt);
}
