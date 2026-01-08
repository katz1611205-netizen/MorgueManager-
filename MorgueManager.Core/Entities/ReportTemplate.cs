using MorgueManager.Core.Enums;

namespace MorgueManager.Core.Entities
{
    /// <summary>
    /// Mẫu báo cáo đã lưu - cho phép tái sử dụng
    /// </summary>
    public class ReportTemplate
    {
        public int Id { get; set; }
        
        /// <summary>
        /// Tên mẫu báo cáo
        /// </summary>
        public string Name { get; set; } = string.Empty;
        
        /// <summary>
        /// Mô tả mẫu báo cáo
        /// </summary>
        public string? Description { get; set; }
        
        /// <summary>
        /// Loại báo cáo: Summary, Financial, Storage, etc.
        /// </summary>
        public string ReportType { get; set; } = string.Empty;
        
        /// <summary>
        /// Cấu hình filters dạng JSON
        /// </summary>
        public string FiltersJson { get; set; } = "{}";
        
        /// <summary>
        /// Format xuất: pdf, excel
        /// </summary>
        public string ExportFormat { get; set; } = "pdf";
        
        /// <summary>
        /// Khoảng thời gian: Last7Days, Last30Days, ThisMonth, Custom
        /// </summary>
        public string DateRangeType { get; set; } = "Last30Days";
        
        /// <summary>
        /// Custom date range (nếu DateRangeType = Custom)
        /// </summary>
        public DateTime? CustomFromDate { get; set; }
        public DateTime? CustomToDate { get; set; }
        
        /// <summary>
        /// User ID của người tạo
        /// </summary>
        public int CreatedByUserId { get; set; }
        
        /// <summary>
        /// Đánh dấu yêu thích
        /// </summary>
        public bool IsFavorite { get; set; }
        
        /// <summary>
        /// Số lần sử dụng template
        /// </summary>
        public int UsageCount { get; set; }
        
        /// <summary>
        /// Lần sử dụng cuối
        /// </summary>
        public DateTime? LastUsedAt { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }
        
        // Navigation
        public virtual AppUser? CreatedByUser { get; set; }
    }
    
    /// <summary>
    /// Scheduled Report - Báo cáo tự động theo lịch
    /// </summary>
    public class ScheduledReport
    {
        public int Id { get; set; }
        
        /// <summary>
        /// Tên schedule
        /// </summary>
        public string Name { get; set; } = string.Empty;
        
        /// <summary>
        /// Mô tả
        /// </summary>
        public string? Description { get; set; }
        
        /// <summary>
        /// Template ID tham chiếu
        /// </summary>
        public int? TemplateId { get; set; }
        
        /// <summary>
        /// Loại báo cáo
        /// </summary>
        public string ReportType { get; set; } = string.Empty;
        
        /// <summary>
        /// Cấu hình filters
        /// </summary>
        public string FiltersJson { get; set; } = "{}";
        
        /// <summary>
        /// Cron expression: "0 0 * * *" = daily at midnight
        /// </summary>
        public string CronExpression { get; set; } = "0 0 * * *";
        
        /// <summary>
        /// Tần suất: Daily, Weekly, Monthly
        /// </summary>
        public string Frequency { get; set; } = "Daily";
        
        /// <summary>
        /// Email recipients (comma separated)
        /// </summary>
        public string EmailRecipients { get; set; } = string.Empty;
        
        /// <summary>
        /// Export format
        /// </summary>
        public string ExportFormat { get; set; } = "pdf";
        
        /// <summary>
        /// Có kích hoạt hay không
        /// </summary>
        public bool IsActive { get; set; } = true;
        
        /// <summary>
        /// Lần chạy tiếp theo
        /// </summary>
        public DateTime? NextRunAt { get; set; }
        
        /// <summary>
        /// Lần chạy cuối
        /// </summary>
        public DateTime? LastRunAt { get; set; }
        
        /// <summary>
        /// Trạng thái lần chạy cuối
        /// </summary>
        public string? LastRunStatus { get; set; }
        
        /// <summary>
        /// Lỗi (nếu có)
        /// </summary>
        public string? LastRunError { get; set; }
        
        /// <summary>
        /// Số lần chạy thành công
        /// </summary>
        public int SuccessCount { get; set; }
        
        /// <summary>
        /// Số lần thất bại
        /// </summary>
        public int FailureCount { get; set; }
        
        public int CreatedByUserId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }
        
        // Navigation
        public virtual AppUser? CreatedByUser { get; set; }
        public virtual ReportTemplate? Template { get; set; }
    }
    
    /// <summary>
    /// Report History - Lịch sử báo cáo đã tạo
    /// </summary>
    public class ReportHistory
    {
        public int Id { get; set; }
        
        /// <summary>
        /// Tên báo cáo
        /// </summary>
        public string Name { get; set; } = string.Empty;
        
        /// <summary>
        /// Loại báo cáo
        /// </summary>
        public string ReportType { get; set; } = string.Empty;
        
        /// <summary>
        /// Format
        /// </summary>
        public string Format { get; set; } = string.Empty;
        
        /// <summary>
        /// File path (relative)
        /// </summary>
        public string? FilePath { get; set; }
        
        /// <summary>
        /// File size (bytes)
        /// </summary>
        public long? FileSize { get; set; }
        
        /// <summary>
        /// Khoảng thời gian báo cáo
        /// </summary>
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        
        /// <summary>
        /// Filters applied
        /// </summary>
        public string? FiltersJson { get; set; }
        
        /// <summary>
        /// Trạng thái: Success, Failed, Pending
        /// </summary>
        public string Status { get; set; } = "Pending";
        
        /// <summary>
        /// Lỗi (nếu có)
        /// </summary>
        public string? ErrorMessage { get; set; }
        
        /// <summary>
        /// Thời gian tạo (ms)
        /// </summary>
        public int? GenerationTimeMs { get; set; }
        
        /// <summary>
        /// Người tạo
        /// </summary>
        public int CreatedByUserId { get; set; }
        
        /// <summary>
        /// Scheduled report ID (nếu là auto)
        /// </summary>
        public int? ScheduledReportId { get; set; }
        
        /// <summary>
        /// Đã email chưa
        /// </summary>
        public bool EmailSent { get; set; }
        
        /// <summary>
        /// Email recipients
        /// </summary>
        public string? EmailRecipients { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? ExpiresAt { get; set; }
        
        // Navigation
        public virtual AppUser? CreatedByUser { get; set; }
        public virtual ScheduledReport? ScheduledReport { get; set; }
    }
}
