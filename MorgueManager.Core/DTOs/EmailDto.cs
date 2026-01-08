namespace MorgueManager.Core.DTOs;

/// <summary>
/// Email configuration settings
/// </summary>
public class EmailSettings
{
    public string SmtpHost { get; set; } = string.Empty;
    public int SmtpPort { get; set; }
    public string SenderEmail { get; set; } = string.Empty;
    public string SenderName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public bool EnableSsl { get; set; } = true;
}

/// <summary>
/// Request để gửi email báo cáo
/// </summary>
public class SendReportEmailRequest
{
    /// <summary>
    /// Loại báo cáo: Summary, Storage, Financial, Overdue
    /// </summary>
    public string ReportType { get; set; } = string.Empty;

    /// <summary>
    /// Ngày bắt đầu
    /// </summary>
    public DateTime? FromDate { get; set; }

    /// <summary>
    /// Ngày kết thúc
    /// </summary>
    public DateTime? ToDate { get; set; }

    /// <summary>
    /// Format xuất file: pdf, excel
    /// </summary>
    public string ExportFormat { get; set; } = "pdf";

    /// <summary>
    /// Danh sách email người nhận (cách nhau bởi dấu phẩy)
    /// </summary>
    public string Recipients { get; set; } = string.Empty;

    /// <summary>
    /// CC (optional)
    /// </summary>
    public string? Cc { get; set; }

    /// <summary>
    /// BCC (optional)
    /// </summary>
    public string? Bcc { get; set; }

    /// <summary>
    /// Tiêu đề email (optional - sẽ tự generate nếu null)
    /// </summary>
    public string? Subject { get; set; }

    /// <summary>
    /// Nội dung email (optional - sẽ dùng template nếu null)
    /// </summary>
    public string? Body { get; set; }

    /// <summary>
    /// Có đính kèm file không
    /// </summary>
    public bool AttachFile { get; set; } = true;
}

/// <summary>
/// Email message data
/// </summary>
public class EmailMessage
{
    public List<string> To { get; set; } = new();
    public List<string> Cc { get; set; } = new();
    public List<string> Bcc { get; set; } = new();
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public bool IsHtml { get; set; } = true;
    public List<EmailAttachment> Attachments { get; set; } = new();
}

/// <summary>
/// Email attachment
/// </summary>
public class EmailAttachment
{
    public string FileName { get; set; } = string.Empty;
    public byte[] Content { get; set; } = Array.Empty<byte>();
    public string ContentType { get; set; } = "application/octet-stream";
}

/// <summary>
/// Email send result
/// </summary>
public class EmailSendResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public DateTime SentAt { get; set; }
    public List<string> Recipients { get; set; } = new();
    public string? ErrorDetails { get; set; }
}

/// <summary>
/// Test email request
/// </summary>
public class TestEmailRequest
{
    public string RecipientEmail { get; set; } = string.Empty;
}
