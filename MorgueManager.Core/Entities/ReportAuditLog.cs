using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MorgueManager.Core.Entities;

/// <summary>
/// Audit log cho hoạt động trên Reports
/// </summary>
[Table("ReportAuditLogs")]
public class ReportAuditLog
{
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// User thực hiện hành động
    /// </summary>
    [Required]
    [MaxLength(100)]
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// User ID (nếu có)
    /// </summary>
    public int? UserId { get; set; }

    /// <summary>
    /// Hành động thực hiện
    /// </summary>
    [Required]
    [MaxLength(100)]
    public string Action { get; set; } = string.Empty;

    /// <summary>
    /// Loại báo cáo
    /// </summary>
    [MaxLength(50)]
    public string? ReportType { get; set; }

    /// <summary>
    /// Format xuất (PDF, Excel)
    /// </summary>
    [MaxLength(20)]
    public string? ExportFormat { get; set; }

    /// <summary>
    /// Khoảng thời gian báo cáo
    /// </summary>
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }

    /// <summary>
    /// IP Address
    /// </summary>
    [MaxLength(50)]
    public string? IpAddress { get; set; }

    /// <summary>
    /// User Agent
    /// </summary>
    [MaxLength(500)]
    public string? UserAgent { get; set; }

    /// <summary>
    /// Kết quả (Success, Failed)
    /// </summary>
    [Required]
    [MaxLength(20)]
    public string Status { get; set; } = "Success";

    /// <summary>
    /// Thông báo lỗi (nếu failed)
    /// </summary>
    [MaxLength(1000)]
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// File size (nếu export thành công)
    /// </summary>
    public long? FileSizeBytes { get; set; }

    /// <summary>
    /// Thời gian thực hiện (milliseconds)
    /// </summary>
    public int? DurationMs { get; set; }

    /// <summary>
    /// Metadata bổ sung (JSON)
    /// </summary>
    [Column(TypeName = "nvarchar(max)")]
    public string? AdditionalData { get; set; }

    /// <summary>
    /// Thời điểm thực hiện
    /// </summary>
    [Required]
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    /// <summary>
    /// Có phải hành động nhạy cảm không
    /// </summary>
    public bool IsSensitive { get; set; } = false;
}
