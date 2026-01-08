namespace MorgueManager.Core.DTOs
{
    /// <summary>
    /// DTO cho Report Template
    /// </summary>
    public class ReportTemplateDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string ReportType { get; set; } = string.Empty;
        public string FiltersJson { get; set; } = "{}";
        public string ExportFormat { get; set; } = "pdf";
        public string DateRangeType { get; set; } = "Last30Days";
        public DateTime? CustomFromDate { get; set; }
        public DateTime? CustomToDate { get; set; }
        public bool IsFavorite { get; set; }
        public int UsageCount { get; set; }
        public DateTime? LastUsedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CreatedByUserName { get; set; } = string.Empty;
    }

    /// <summary>
    /// Request tạo template
    /// </summary>
    public class CreateReportTemplateRequest
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string ReportType { get; set; } = string.Empty;
        public string FiltersJson { get; set; } = "{}";
        public string ExportFormat { get; set; } = "pdf";
        public string DateRangeType { get; set; } = "Last30Days";
        public DateTime? CustomFromDate { get; set; }
        public DateTime? CustomToDate { get; set; }
        public bool IsFavorite { get; set; }
    }

    /// <summary>
    /// Request update template
    /// </summary>
    public class UpdateReportTemplateRequest
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string FiltersJson { get; set; } = "{}";
        public string ExportFormat { get; set; } = "pdf";
        public string DateRangeType { get; set; } = "Last30Days";
        public DateTime? CustomFromDate { get; set; }
        public DateTime? CustomToDate { get; set; }
        public bool IsFavorite { get; set; }
    }

    /// <summary>
    /// Request sử dụng template
    /// </summary>
    public class UseTemplateRequest
    {
        public int TemplateId { get; set; }
        public DateTime? OverrideFromDate { get; set; }
        public DateTime? OverrideToDate { get; set; }
    }

    /// <summary>
    /// Date Range Preset DTO
    /// </summary>
    public class DateRangePresetDto
    {
        public string Name { get; set; } = string.Empty;
        public string PresetType { get; set; } = string.Empty;
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string Description { get; set; } = string.Empty;
    }

    /// <summary>
    /// Quick Filter Preset
    /// </summary>
    public class QuickFilterPreset
    {
        public string Name { get; set; } = string.Empty;
        public string Icon { get; set; } = "📊";
        public string ReportType { get; set; } = string.Empty;
        public string DateRange { get; set; } = string.Empty;
        public string Format { get; set; } = "pdf";
        public Dictionary<string, object>? Filters { get; set; }
    }

    /// <summary>
    /// DTO cho Scheduled Report
    /// </summary>
    public class ScheduledReportDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int? TemplateId { get; set; }
        public string? TemplateName { get; set; }
        public string ReportType { get; set; } = string.Empty;
        public string Frequency { get; set; } = "Daily";
        public string EmailRecipients { get; set; } = string.Empty;
        public string ExportFormat { get; set; } = "pdf";
        public bool IsActive { get; set; }
        public DateTime? NextRunAt { get; set; }
        public DateTime? LastRunAt { get; set; }
        public string? LastRunStatus { get; set; }
        public int SuccessCount { get; set; }
        public int FailureCount { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    /// <summary>
    /// Request tạo scheduled report
    /// </summary>
    public class CreateScheduledReportRequest
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int? TemplateId { get; set; }
        public string ReportType { get; set; } = string.Empty;
        public string FiltersJson { get; set; } = "{}";
        public string Frequency { get; set; } = "Daily";
        public string EmailRecipients { get; set; } = string.Empty;
        public string ExportFormat { get; set; } = "pdf";
        public bool IsActive { get; set; } = true;
    }

    /// <summary>
    /// DTO cho Report History
    /// </summary>
    public class ReportHistoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ReportType { get; set; } = string.Empty;
        public string Format { get; set; } = string.Empty;
        public string? FilePath { get; set; }
        public long? FileSize { get; set; }
        public string FileSizeDisplay => FileSize.HasValue 
            ? FileSize.Value < 1024 * 1024 
                ? $"{FileSize.Value / 1024}KB" 
                : $"{FileSize.Value / (1024 * 1024)}MB"
            : "N/A";
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? ErrorMessage { get; set; }
        public int? GenerationTimeMs { get; set; }
        public bool EmailSent { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CreatedByUserName { get; set; } = string.Empty;
    }

    /// <summary>
    /// Request so sánh 2 báo cáo
    /// </summary>
    public class CompareReportsRequest
    {
        public DateTime Period1FromDate { get; set; }
        public DateTime Period1ToDate { get; set; }
        public DateTime Period2FromDate { get; set; }
        public DateTime Period2ToDate { get; set; }
        public string ReportType { get; set; } = "Summary";
    }

    /// <summary>
    /// DTO kết quả so sánh
    /// </summary>
    public class CompareReportsResult
    {
        public string Period1Label { get; set; } = string.Empty;
        public string Period2Label { get; set; } = string.Empty;
        
        public ReportSummaryDto Period1Data { get; set; } = new();
        public ReportSummaryDto Period2Data { get; set; } = new();
        
        // Metrics comparison
        public ComparisonMetric TotalReceivedComparison { get; set; } = new();
        public ComparisonMetric TotalHandedOverComparison { get; set; } = new();
        public ComparisonMetric RevenueComparison { get; set; } = new();
        public ComparisonMetric UsagePercentageComparison { get; set; } = new();
    }

    /// <summary>
    /// Metric so sánh
    /// </summary>
    public class ComparisonMetric
    {
        public decimal Period1Value { get; set; }
        public decimal Period2Value { get; set; }
        public decimal Difference => Period2Value - Period1Value;
        public decimal PercentageChange => Period1Value != 0 
            ? Math.Round((Difference / Period1Value) * 100, 1) 
            : 0;
        public string Trend => Difference > 0 ? "up" : Difference < 0 ? "down" : "stable";
    }

    /// <summary>
    /// Email export request
    /// </summary>
    public class EmailReportRequest
    {
        public string ReportType { get; set; } = string.Empty;
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string ExportFormat { get; set; } = "pdf";
        public List<string> Recipients { get; set; } = new();
        public string? Subject { get; set; }
        public string? Message { get; set; }
    }
}
