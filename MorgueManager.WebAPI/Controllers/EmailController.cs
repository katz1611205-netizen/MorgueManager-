using Microsoft.AspNetCore.Mvc;
using MorgueManager.Core.DTOs;
using MorgueManager.Core.Interfaces.Services;

namespace MorgueManager.WebAPI.Controllers;

/// <summary>
/// Email Controller - Phase 4
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class EmailController : ControllerBase
{
    private readonly IEmailService _emailService;

    public EmailController(IEmailService emailService)
    {
        _emailService = emailService;
    }

    /// <summary>
    /// Gửi email báo cáo
    /// POST /api/Email/send-report
    /// </summary>
    [HttpPost("send-report")]
    public async Task<IActionResult> SendReportEmail([FromBody] SendReportEmailRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new { success = false, message = "Dữ liệu không hợp lệ", errors = ModelState });
        }

        var result = await _emailService.SendReportEmailAsync(request);

        if (!result.Success)
        {
            return BadRequest(new { success = false, message = result.Message });
        }

        return Ok(new
        {
            success = true,
            message = result.Message,
            data = result.Data
        });
    }

    /// <summary>
    /// Gửi email test để kiểm tra cấu hình SMTP
    /// POST /api/Email/send-test
    /// </summary>
    [HttpPost("send-test")]
    public async Task<IActionResult> SendTestEmail([FromBody] TestEmailRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.RecipientEmail))
        {
            return BadRequest(new { success = false, message = "Email người nhận không được để trống" });
        }

        var result = await _emailService.SendTestEmailAsync(request.RecipientEmail);

        if (!result.Success)
        {
            return BadRequest(new { success = false, message = result.Message });
        }

        return Ok(new
        {
            success = true,
            message = result.Message,
            data = result.Data
        });
    }

    /// <summary>
    /// Gửi email tùy chỉnh
    /// POST /api/Email/send-custom
    /// </summary>
    [HttpPost("send-custom")]
    public async Task<IActionResult> SendCustomEmail([FromBody] EmailMessage message)
    {
        if (!message.To.Any())
        {
            return BadRequest(new { success = false, message = "Vui lòng nhập ít nhất một email người nhận" });
        }

        var result = await _emailService.SendEmailAsync(message);

        if (!result.Success)
        {
            return BadRequest(new { success = false, message = result.Message });
        }

        return Ok(new
        {
            success = true,
            message = result.Message,
            data = result.Data
        });
    }

    /// <summary>
    /// Gửi email nhắc nhở về thi thể quá hạn
    /// POST /api/Email/send-overdue-reminder
    /// </summary>
    [HttpPost("send-overdue-reminder")]
    public async Task<IActionResult> SendOverdueReminder([FromBody] SendOverdueReminderRequest request)
    {
        if (!request.Recipients.Any())
        {
            return BadRequest(new { success = false, message = "Vui lòng nhập ít nhất một email người nhận" });
        }

        var result = await _emailService.SendOverdueReminderEmailAsync(
            request.Recipients,
            request.CriticalCount,
            request.WarningCount);

        if (!result.Success)
        {
            return BadRequest(new { success = false, message = result.Message });
        }

        return Ok(new
        {
            success = true,
            message = result.Message,
            data = result.Data
        });
    }

    /// <summary>
    /// Kiểm tra cấu hình email
    /// GET /api/Email/validate-settings
    /// </summary>
    [HttpGet("validate-settings")]
    public async Task<IActionResult> ValidateSettings()
    {
        var result = await _emailService.ValidateEmailSettingsAsync();

        if (!result.Success)
        {
            return BadRequest(new { success = false, message = result.Message });
        }

        return Ok(new
        {
            success = true,
            message = "Cấu hình email hợp lệ",
            data = result.Data
        });
    }
}

/// <summary>
/// DTO for overdue reminder request
/// </summary>
public class SendOverdueReminderRequest
{
    public List<string> Recipients { get; set; } = new();
    public int CriticalCount { get; set; }
    public int WarningCount { get; set; }
}
