using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;
using MorgueManager.Core.Common;
using MorgueManager.Core.DTOs;
using MorgueManager.Core.Interfaces.Services;
using System.Text;

namespace MorgueManager.Infrastructure.Services;

/// <summary>
/// Email service implementation using MailKit
/// Phase 4: Email Integration
/// </summary>
public class EmailService : IEmailService
{
    private readonly EmailSettings _emailSettings;
    private readonly IReportService _reportService;
    private readonly IConfiguration _configuration;

    public EmailService(IConfiguration configuration, IReportService reportService)
    {
        _configuration = configuration;
        _reportService = reportService;

        // Load email settings from appsettings.json
        _emailSettings = new EmailSettings
        {
            SmtpHost = configuration["EmailSettings:SmtpHost"] ?? "smtp.gmail.com",
            SmtpPort = int.Parse(configuration["EmailSettings:SmtpPort"] ?? "587"),
            SenderEmail = configuration["EmailSettings:SenderEmail"] ?? "",
            SenderName = configuration["EmailSettings:SenderName"] ?? "Morgue Manager System",
            Username = configuration["EmailSettings:Username"] ?? "",
            Password = configuration["EmailSettings:Password"] ?? "",
            EnableSsl = bool.Parse(configuration["EmailSettings:EnableSsl"] ?? "true")
        };
    }

    public async Task<ServiceResult<EmailSendResult>> SendEmailAsync(EmailMessage message)
    {
        try
        {
            // Validate settings
            var validationResult = await ValidateEmailSettingsAsync();
            if (!validationResult.Success)
            {
                return ServiceResult<EmailSendResult>.Fail(validationResult.Message);
            }

            // Create MimeMessage
            var mimeMessage = new MimeMessage();
            mimeMessage.From.Add(new MailboxAddress(_emailSettings.SenderName, _emailSettings.SenderEmail));

            // Add recipients
            foreach (var recipient in message.To)
            {
                mimeMessage.To.Add(MailboxAddress.Parse(recipient));
            }

            foreach (var cc in message.Cc)
            {
                mimeMessage.Cc.Add(MailboxAddress.Parse(cc));
            }

            foreach (var bcc in message.Bcc)
            {
                mimeMessage.Bcc.Add(MailboxAddress.Parse(bcc));
            }

            mimeMessage.Subject = message.Subject;

            // Build body
            var bodyBuilder = new BodyBuilder();

            if (message.IsHtml)
            {
                bodyBuilder.HtmlBody = message.Body;
            }
            else
            {
                bodyBuilder.TextBody = message.Body;
            }

            // Add attachments
            foreach (var attachment in message.Attachments)
            {
                bodyBuilder.Attachments.Add(
                    attachment.FileName,
                    attachment.Content,
                    ContentType.Parse(attachment.ContentType));
            }

            mimeMessage.Body = bodyBuilder.ToMessageBody();

            // Send email
            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(_emailSettings.SmtpHost, _emailSettings.SmtpPort, SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync(_emailSettings.Username, _emailSettings.Password);
            await smtp.SendAsync(mimeMessage);
            await smtp.DisconnectAsync(true);

            var result = new EmailSendResult
            {
                Success = true,
                Message = "Email đã được gửi thành công",
                SentAt = DateTime.Now,
                Recipients = message.To
            };

            return ServiceResult<EmailSendResult>.Ok(result);
        }
        catch (Exception ex)
        {
            return ServiceResult<EmailSendResult>.Fail($"Lỗi gửi email: {ex.Message}");
        }
    }

    public async Task<ServiceResult<EmailSendResult>> SendReportEmailAsync(SendReportEmailRequest request)
    {
        try
        {
            // Generate report file
            byte[] reportBytes;
            string fileName;
            string contentType;

            switch (request.ReportType.ToLower())
            {
                case "summary":
                    if (request.ExportFormat.ToLower() == "pdf")
                    {
                        var pdfResult = await _reportService.ExportSummaryToPdfAsync(request.FromDate, request.ToDate);
                        if (!pdfResult.Success || pdfResult.Data == null)
                            return ServiceResult<EmailSendResult>.Fail(pdfResult.Message);
                        reportBytes = pdfResult.Data;
                        fileName = $"Bao_Cao_Tong_Hop_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
                        contentType = "application/pdf";
                    }
                    else
                    {
                        var excelResult = await _reportService.ExportSummaryToExcelAsync(request.FromDate, request.ToDate);
                        if (!excelResult.Success || excelResult.Data == null)
                            return ServiceResult<EmailSendResult>.Fail(excelResult.Message);
                        reportBytes = excelResult.Data;
                        fileName = $"Bao_Cao_Tong_Hop_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                        contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    }
                    break;

                case "storage":
                    if (request.ExportFormat.ToLower() == "pdf")
                    {
                        var pdfResult = await _reportService.ExportStorageToPdfAsync(request.FromDate, request.ToDate);
                        if (!pdfResult.Success || pdfResult.Data == null)
                            return ServiceResult<EmailSendResult>.Fail(pdfResult.Message);
                        reportBytes = pdfResult.Data;
                        fileName = $"Bao_Cao_Kho_Lanh_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
                        contentType = "application/pdf";
                    }
                    else
                    {
                        var excelResult = await _reportService.ExportStorageToExcelAsync(request.FromDate, request.ToDate);
                        if (!excelResult.Success || excelResult.Data == null)
                            return ServiceResult<EmailSendResult>.Fail(excelResult.Message);
                        reportBytes = excelResult.Data;
                        fileName = $"Bao_Cao_Kho_Lanh_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                        contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    }
                    break;

                case "financial":
                    if (request.ExportFormat.ToLower() == "pdf")
                    {
                        var pdfResult = await _reportService.ExportFinancialToPdfAsync(request.FromDate, request.ToDate);
                        if (!pdfResult.Success || pdfResult.Data == null)
                            return ServiceResult<EmailSendResult>.Fail(pdfResult.Message);
                        reportBytes = pdfResult.Data;
                        fileName = $"Bao_Cao_Tai_Chinh_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
                        contentType = "application/pdf";
                    }
                    else
                    {
                        var excelResult = await _reportService.ExportFinancialToExcelAsync(request.FromDate, request.ToDate);
                        if (!excelResult.Success || excelResult.Data == null)
                            return ServiceResult<EmailSendResult>.Fail(excelResult.Message);
                        reportBytes = excelResult.Data;
                        fileName = $"Bao_Cao_Tai_Chinh_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                        contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    }
                    break;

                case "overdue":
                    if (request.ExportFormat.ToLower() == "pdf")
                    {
                        var pdfResult = await _reportService.ExportOverdueToPdfAsync();
                        if (!pdfResult.Success || pdfResult.Data == null)
                            return ServiceResult<EmailSendResult>.Fail(pdfResult.Message);
                        reportBytes = pdfResult.Data;
                        fileName = $"Bao_Cao_Qua_Han_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
                        contentType = "application/pdf";
                    }
                    else
                    {
                        var excelResult = await _reportService.ExportOverdueToExcelAsync();
                        if (!excelResult.Success || excelResult.Data == null)
                            return ServiceResult<EmailSendResult>.Fail(excelResult.Message);
                        reportBytes = excelResult.Data;
                        fileName = $"Bao_Cao_Qua_Han_{DateTime.Now:yyyyMMdd_HHmms}.xlsx";
                        contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    }
                    break;

                default:
                    return ServiceResult<EmailSendResult>.Fail($"Loại báo cáo không hợp lệ: {request.ReportType}");
            }

            // Parse recipients
            var recipients = request.Recipients.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(r => r.Trim())
                .ToList();

            if (!recipients.Any())
            {
                return ServiceResult<EmailSendResult>.Fail("Vui lòng nhập ít nhất một email người nhận");
            }

            // Build email message
            var emailMessage = new EmailMessage
            {
                To = recipients,
                Subject = request.Subject ?? GenerateEmailSubject(request.ReportType, request.FromDate, request.ToDate),
                Body = request.Body ?? GenerateEmailBody(request.ReportType, request.FromDate, request.ToDate),
                IsHtml = true
            };

            // Add CC and BCC if provided
            if (!string.IsNullOrWhiteSpace(request.Cc))
            {
                emailMessage.Cc = request.Cc.Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(c => c.Trim())
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(request.Bcc))
            {
                emailMessage.Bcc = request.Bcc.Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(b => b.Trim())
                    .ToList();
            }

            // Add attachment if requested
            if (request.AttachFile)
            {
                emailMessage.Attachments.Add(new EmailAttachment
                {
                    FileName = fileName,
                    Content = reportBytes,
                    ContentType = contentType
                });
            }

            // Send email
            return await SendEmailAsync(emailMessage);
        }
        catch (Exception ex)
        {
            return ServiceResult<EmailSendResult>.Fail($"Lỗi gửi email báo cáo: {ex.Message}");
        }
    }

    public async Task<ServiceResult<EmailSendResult>> SendTestEmailAsync(string recipientEmail)
    {
        try
        {
            var message = new EmailMessage
            {
                To = new List<string> { recipientEmail },
                Subject = "🧪 Test Email - Morgue Manager System",
                Body = GenerateTestEmailBody(),
                IsHtml = true
            };

            return await SendEmailAsync(message);
        }
        catch (Exception ex)
        {
            return ServiceResult<EmailSendResult>.Fail($"Lỗi gửi email test: {ex.Message}");
        }
    }

    public async Task<ServiceResult<EmailSendResult>> SendScheduledReportEmailAsync(
        string reportType,
        DateTime fromDate,
        DateTime toDate,
        string exportFormat,
        List<string> recipients)
    {
        var request = new SendReportEmailRequest
        {
            ReportType = reportType,
            FromDate = fromDate,
            ToDate = toDate,
            ExportFormat = exportFormat,
            Recipients = string.Join(",", recipients),
            AttachFile = true
        };

        return await SendReportEmailAsync(request);
    }

    public async Task<ServiceResult<EmailSendResult>> SendOverdueReminderEmailAsync(
        List<string> recipients,
        int criticalCount,
        int warningCount)
    {
        try
        {
            var message = new EmailMessage
            {
                To = recipients,
                Subject = "⚠️ Cảnh báo: Thi thể quá hạn cần xử lý",
                Body = GenerateOverdueReminderBody(criticalCount, warningCount),
                IsHtml = true
            };

            return await SendEmailAsync(message);
        }
        catch (Exception ex)
        {
            return ServiceResult<EmailSendResult>.Fail($"Lỗi gửi email nhắc nhở: {ex.Message}");
        }
    }

    public Task<ServiceResult<bool>> ValidateEmailSettingsAsync()
    {
        try
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(_emailSettings.SmtpHost))
                errors.Add("SMTP Host không được để trống");

            if (_emailSettings.SmtpPort <= 0)
                errors.Add("SMTP Port không hợp lệ");

            if (string.IsNullOrWhiteSpace(_emailSettings.SenderEmail))
                errors.Add("Sender Email không được để trống");

            if (string.IsNullOrWhiteSpace(_emailSettings.Username))
                errors.Add("Username không được để trống");

            if (string.IsNullOrWhiteSpace(_emailSettings.Password))
                errors.Add("Password không được để trống");

            if (errors.Any())
            {
                return Task.FromResult(ServiceResult<bool>.Fail(
                    $"Cấu hình email không hợp lệ:\n- {string.Join("\n- ", errors)}"));
            }

            return Task.FromResult(ServiceResult<bool>.Ok(true));
        }
        catch (Exception ex)
        {
            return Task.FromResult(ServiceResult<bool>.Fail($"Lỗi validate email settings: {ex.Message}"));
        }
    }

    public async Task<ServiceResult<EmailSendResult>> SendOtpEmailAsync(
        string recipientEmail,
        string otpCode,
        string purpose,
        DateTime expiresAt)
    {
        try
        {
            var message = new EmailMessage
            {
                To = new List<string> { recipientEmail },
                Subject = GenerateOtpEmailSubject(purpose),
                Body = GenerateOtpEmailBody(otpCode, purpose, expiresAt),
                IsHtml = true
            };

            return await SendEmailAsync(message);
        }
        catch (Exception ex)
        {
            return ServiceResult<EmailSendResult>.Fail($"Lỗi gửi email OTP: {ex.Message}");
        }
    }

    #region Email Body Generators

    private string GenerateOtpEmailSubject(string purpose)
    {
        var purposeText = purpose.ToLower() switch
        {
            "login" => "đăng nhập",
            "resetpassword" => "đặt lại mật khẩu",
            "verification" => "xác thực tài khoản",
            _ => "xác thực"
        };

        return $"🔐 Mã OTP {purposeText} - Morgue Manager";
    }

    private string GenerateOtpEmailBody(string otpCode, string purpose, DateTime expiresAt)
    {
        var purposeText = purpose.ToLower() switch
        {
            "login" => "đăng nhập vào hệ thống",
            "resetpassword" => "đặt lại mật khẩu",
            "verification" => "xác thực tài khoản",
            _ => "xác thực"
        };

        var minutesRemaining = (int)(expiresAt - DateTime.UtcNow).TotalMinutes;

        var html = new StringBuilder();
        html.AppendLine("<!DOCTYPE html>");
        html.AppendLine("<html>");
        html.AppendLine("<head><meta charset='utf-8'></head>");
        html.AppendLine("<body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>");
        html.AppendLine("<div style='max-width: 600px; margin: 0 auto; padding: 20px; background-color: #f0f9ff; border: 2px solid #0ea5e9;'>");
        html.AppendLine("<h2 style='color: #0284c7;'>🔐 Mã OTP Xác Thực</h2>");
        html.AppendLine($"<p>Bạn đã yêu cầu mã OTP để <strong>{purposeText}</strong>.</p>");
        
        html.AppendLine("<div style='background-color: white; padding: 30px; border-radius: 8px; margin: 20px 0; text-align: center;'>");
        html.AppendLine("<p style='font-size: 14px; color: #666; margin-bottom: 10px;'>MÃ OTP CỦA BẠN:</p>");
        html.AppendLine($"<p style='font-size: 36px; font-weight: bold; color: #0284c7; letter-spacing: 8px; margin: 0;'>{otpCode}</p>");
        html.AppendLine("</div>");
        
        html.AppendLine("<div style='background-color: #fef3c7; padding: 15px; border-radius: 5px; border-left: 4px solid #f59e0b; margin: 20px 0;'>");
        html.AppendLine("<p style='margin: 0; color: #92400e;'>");
        html.AppendLine($"⏰ <strong>Mã OTP có hiệu lực trong {minutesRemaining} phút</strong>");
        html.AppendLine("</p>");
        html.AppendLine("</div>");
        
        html.AppendLine("<p><strong>Lưu ý bảo mật:</strong></p>");
        html.AppendLine("<ul style='color: #666;'>");
        html.AppendLine("<li>KHÔNG chia sẻ mã OTP này với bất kỳ ai</li>");
        html.AppendLine("<li>Nhân viên Morgue Manager sẽ KHÔNG BAO GIỜ yêu cầu mã OTP</li>");
        html.AppendLine("<li>Nếu bạn không thực hiện yêu cầu này, vui lòng bỏ qua email</li>");
        html.AppendLine("</ul>");
        
        html.AppendLine("<hr style='margin: 20px 0; border: none; border-top: 1px solid #ddd;'>");
        html.AppendLine("<p style='font-size: 12px; color: #666;'>");
        html.AppendLine($"<strong>Thời gian gửi:</strong> {DateTime.Now:dd/MM/yyyy HH:mm:ss}<br>");
        html.AppendLine($"<strong>Hết hạn lúc:</strong> {expiresAt.ToLocalTime():dd/MM/yyyy HH:mm:ss}<br>");
        html.AppendLine("<strong>Hệ thống:</strong> Morgue Manager System");
        html.AppendLine("</p>");
        html.AppendLine("<p style='font-size: 11px; color: #999;'>Email này được gửi tự động, vui lòng không trả lời.</p>");
        html.AppendLine("</div>");
        html.AppendLine("</body>");
        html.AppendLine("</html>");

        return html.ToString();
    }

    private string GenerateEmailSubject(string reportType, DateTime? fromDate, DateTime? toDate)
    {
        var reportName = reportType.ToLower() switch
        {
            "summary" => "Báo cáo Tổng hợp",
            "storage" => "Báo cáo Kho lạnh",
            "financial" => "Báo cáo Tài chính",
            "overdue" => "Báo cáo Quá hạn",
            _ => "Báo cáo"
        };

        var dateRange = fromDate.HasValue && toDate.HasValue
            ? $" ({fromDate.Value:dd/MM/yyyy} - {toDate.Value:dd/MM/yyyy})"
            : "";

        return $"📊 {reportName}{dateRange} - Morgue Manager";
    }

    private string GenerateEmailBody(string reportType, DateTime? fromDate, DateTime? toDate)
    {
        var reportName = reportType.ToLower() switch
        {
            "summary" => "Báo cáo Tổng hợp",
            "storage" => "Báo cáo Kho lạnh",
            "financial" => "Báo cáo Tài chính",
            "overdue" => "Báo cáo Quá hạn",
            _ => "Báo cáo"
        };

        var dateRange = fromDate.HasValue && toDate.HasValue
            ? $"<p><strong>Kỳ báo cáo:</strong> {fromDate.Value:dd/MM/yyyy} - {toDate.Value:dd/MM/yyyy}</p>"
            : "";

        var html = new StringBuilder();
        html.AppendLine("<!DOCTYPE html>");
        html.AppendLine("<html>");
        html.AppendLine("<head><meta charset='utf-8'></head>");
        html.AppendLine("<body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>");
        html.AppendLine("<div style='max-width: 600px; margin: 0 auto; padding: 20px; background-color: #f9f9f9; border: 1px solid #ddd;'>");
        html.AppendLine("<h2 style='color: #2563eb; border-bottom: 2px solid #2563eb; padding-bottom: 10px;'>📊 " + reportName + "</h2>");
        html.AppendLine(dateRange);
        html.AppendLine("<p>Xin chào,</p>");
        html.AppendLine("<p>Đây là " + reportName.ToLower() + " được tạo tự động từ hệ thống <strong>Morgue Manager</strong>.</p>");
        html.AppendLine("<p>Vui lòng xem file đính kèm để biết thêm chi tiết.</p>");
        html.AppendLine("<hr style='margin: 20px 0; border: none; border-top: 1px solid #ddd;'>");
        html.AppendLine("<p style='font-size: 12px; color: #666;'>");
        html.AppendLine($"<strong>Thời gian tạo:</strong> {DateTime.Now:dd/MM/yyyy HH:mm:ss}<br>");
        html.AppendLine("<strong>Hệ thống:</strong> Morgue Manager System<br>");
        html.AppendLine("</p>");
        html.AppendLine("<p style='font-size: 11px; color: #999;'>Email này được gửi tự động, vui lòng không trả lời.</p>");
        html.AppendLine("</div>");
        html.AppendLine("</body>");
        html.AppendLine("</html>");

        return html.ToString();
    }

    private string GenerateTestEmailBody()
    {
        var html = new StringBuilder();
        html.AppendLine("<!DOCTYPE html>");
        html.AppendLine("<html>");
        html.AppendLine("<head><meta charset='utf-8'></head>");
        html.AppendLine("<body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>");
        html.AppendLine("<div style='max-width: 600px; margin: 0 auto; padding: 20px; background-color: #f0fdf4; border: 2px solid #22c55e;'>");
        html.AppendLine("<h2 style='color: #16a34a;'>✅ Email Test Thành Công!</h2>");
        html.AppendLine("<p>Chúc mừng! Hệ thống email đã được cấu hình thành công.</p>");
        html.AppendLine("<div style='background-color: white; padding: 15px; border-radius: 5px; margin: 20px 0;'>");
        html.AppendLine("<h3 style='margin-top: 0; color: #2563eb;'>Thông tin cấu hình:</h3>");
        html.AppendLine($"<p><strong>SMTP Host:</strong> {_emailSettings.SmtpHost}</p>");
        html.AppendLine($"<p><strong>SMTP Port:</strong> {_emailSettings.SmtpPort}</p>");
        html.AppendLine($"<p><strong>Sender:</strong> {_emailSettings.SenderName} &lt;{_emailSettings.SenderEmail}&gt;</p>");
        html.AppendLine($"<p><strong>SSL Enabled:</strong> {(_emailSettings.EnableSsl ? "Yes" : "No")}</p>");
        html.AppendLine($"<p><strong>Test Time:</strong> {DateTime.Now:dd/MM/yyyy HH:mm:ss}</p>");
        html.AppendLine("</div>");
        html.AppendLine("<p style='color: #16a34a;'>✨ Hệ thống sẵn sàng gửi email báo cáo!</p>");
        html.AppendLine("</div>");
        html.AppendLine("</body>");
        html.AppendLine("</html>");

        return html.ToString();
    }

    private string GenerateOverdueReminderBody(int criticalCount, int warningCount)
    {
        var html = new StringBuilder();
        html.AppendLine("<!DOCTYPE html>");
        html.AppendLine("<html>");
        html.AppendLine("<head><meta charset='utf-8'></head>");
        html.AppendLine("<body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>");
        html.AppendLine("<div style='max-width: 600px; margin: 0 auto; padding: 20px; background-color: #fef2f2; border: 2px solid #ef4444;'>");
        html.AppendLine("<h2 style='color: #dc2626;'>⚠️ Cảnh báo: Thi thể quá hạn</h2>");
        html.AppendLine("<p>Hiện có thi thể cần được xử lý khẩn cấp:</p>");
        html.AppendLine("<div style='background-color: white; padding: 15px; border-radius: 5px; margin: 20px 0;'>");
        
        if (criticalCount > 0)
        {
            html.AppendLine($"<p style='color: #dc2626; font-weight: bold;'>🔴 Mức nghiêm trọng: {criticalCount} thi thể (>30 ngày)</p>");
        }
        
        if (warningCount > 0)
        {
            html.AppendLine($"<p style='color: #f59e0b; font-weight: bold;'>🟡 Mức cảnh báo: {warningCount} thi thể (>15 ngày)</p>");
        }
        
        html.AppendLine("</div>");
        html.AppendLine("<p>Vui lòng đăng nhập vào hệ thống để xem chi tiết và thực hiện các hành động cần thiết.</p>");
        html.AppendLine("<p><strong>Hành động đề xuất:</strong></p>");
        html.AppendLine("<ul>");
        html.AppendLine("<li>Liên hệ gia đình để bàn giao</li>");
        html.AppendLine("<li>Chuẩn bị giấy tờ cần thiết</li>");
        html.AppendLine("<li>Thông báo cơ quan chức năng (nếu cần)</li>");
        html.AppendLine("</ul>");
        html.AppendLine($"<p style='font-size: 12px; color: #666;'><strong>Thời gian cảnh báo:</strong> {DateTime.Now:dd/MM/yyyy HH:mm:ss}</p>");
        html.AppendLine("</div>");
        html.AppendLine("</body>");
        html.AppendLine("</html>");

        return html.ToString();
    }

    #endregion
}
