using MorgueManager.Core.Entities;

namespace MorgueManager.Core.Interfaces.Services;

/// <summary>
/// Service để ghi audit log cho Reports
/// </summary>
public interface IReportAuditService
{
    /// <summary>
    /// Ghi log khi xem báo cáo
    /// </summary>
    Task LogReportViewAsync(string username, string reportType, DateTime fromDate, DateTime toDate, string? ipAddress = null);

    /// <summary>
    /// Ghi log khi xuất báo cáo
    /// </summary>
    Task LogReportExportAsync(
        string username, 
        string reportType, 
        string exportFormat, 
        DateTime fromDate, 
        DateTime toDate,
        bool success,
        long? fileSizeBytes = null,
        int? durationMs = null,
        string? errorMessage = null,
        string? ipAddress = null);

    /// <summary>
    /// Ghi log khi gửi email báo cáo
    /// </summary>
    Task LogReportEmailAsync(
        string username,
        string reportType,
        string recipients,
        bool success,
        string? errorMessage = null,
        string? ipAddress = null);

    /// <summary>
    /// Ghi log khi tạo/sửa/xóa schedule
    /// </summary>
    Task LogScheduleActionAsync(
        string username,
        string action,
        int? scheduleId,
        string? scheduleName,
        bool success,
        string? errorMessage = null,
        string? ipAddress = null);

    /// <summary>
    /// Ghi log hành động nhạy cảm
    /// </summary>
    Task LogSensitiveActionAsync(
        string username,
        string action,
        string details,
        string? ipAddress = null);

    /// <summary>
    /// Lấy audit logs theo filter
    /// </summary>
    Task<List<ReportAuditLog>> GetAuditLogsAsync(
        DateTime? fromDate = null,
        DateTime? toDate = null,
        string? username = null,
        string? action = null,
        string? status = null,
        int pageNumber = 1,
        int pageSize = 50);

    /// <summary>
    /// Lấy thống kê audit logs
    /// </summary>
    Task<AuditLogStatisticsDto> GetAuditStatisticsAsync(DateTime fromDate, DateTime toDate);

    /// <summary>
    /// Xóa audit logs cũ (older than retention period)
    /// </summary>
    Task<int> CleanupOldLogsAsync(int retentionDays = 90);
}

/// <summary>
/// DTO cho thống kê audit logs
/// </summary>
public class AuditLogStatisticsDto
{
    public int TotalActions { get; set; }
    public int SuccessfulActions { get; set; }
    public int FailedActions { get; set; }
    public int TotalExports { get; set; }
    public int PdfExports { get; set; }
    public int ExcelExports { get; set; }
    public int EmailsSent { get; set; }
    public Dictionary<string, int> ActionsByType { get; set; } = new();
    public Dictionary<string, int> ActionsByUser { get; set; } = new();
    public List<string> MostActiveUsers { get; set; } = new();
    public double AverageExportDurationMs { get; set; }
}
