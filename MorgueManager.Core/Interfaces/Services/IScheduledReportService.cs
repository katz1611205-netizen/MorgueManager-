using MorgueManager.Core.Common;
using MorgueManager.Core.DTOs;

namespace MorgueManager.Core.Interfaces.Services;

/// <summary>
/// Scheduled Report Service - Phase 5
/// Quản lý báo cáo tự động theo lịch
/// </summary>
public interface IScheduledReportService
{
    // ========== SCHEDULED REPORT CRUD ==========
    
    /// <summary>
    /// Lấy tất cả scheduled reports
    /// </summary>
    Task<ServiceResult<List<ScheduledReportDto>>> GetAllScheduledReportsAsync(int userId);

    /// <summary>
    /// Lấy scheduled report theo ID
    /// </summary>
    Task<ServiceResult<ScheduledReportDto>> GetScheduledReportByIdAsync(int id);

    /// <summary>
    /// Tạo scheduled report mới
    /// </summary>
    Task<ServiceResult<ScheduledReportDto>> CreateScheduledReportAsync(CreateScheduledReportRequest request, int userId);

    /// <summary>
    /// Update scheduled report
    /// </summary>
    Task<ServiceResult<ScheduledReportDto>> UpdateScheduledReportAsync(UpdateScheduledReportRequest request, int userId);

    /// <summary>
    /// Xóa scheduled report
    /// </summary>
    Task<ServiceResult<bool>> DeleteScheduledReportAsync(int id, int userId);

    /// <summary>
    /// Toggle active/inactive
    /// </summary>
    Task<ServiceResult<bool>> ToggleScheduledReportAsync(int id, int userId);

    // ========== EXECUTION ==========

    /// <summary>
    /// Chạy scheduled report ngay (manual trigger)
    /// </summary>
    Task<ServiceResult<bool>> RunScheduledReportNowAsync(int id);

    /// <summary>
    /// Execute scheduled report (được gọi bởi Hangfire)
    /// </summary>
    Task ExecuteScheduledReportAsync(int scheduledReportId);

    /// <summary>
    /// Tính next run time dựa trên frequency
    /// </summary>
    DateTime? CalculateNextRunTime(string frequency, DateTime? lastRunAt = null);

    // ========== HISTORY ==========

    /// <summary>
    /// Lấy execution history
    /// </summary>
    Task<ServiceResult<PagedResult<ReportHistoryDto>>> GetExecutionHistoryAsync(
        int scheduledReportId,
        int pageNumber = 1,
        int pageSize = 20);
}

/// <summary>
/// Update scheduled report request
/// </summary>
public class UpdateScheduledReportRequest
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Frequency { get; set; } = "Daily";
    public string EmailRecipients { get; set; } = string.Empty;
    public string ExportFormat { get; set; } = "pdf";
    public bool IsActive { get; set; }
}
