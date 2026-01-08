using System;
using System.Collections.Generic;

namespace MorgueManager.Core.DTOs
{
    /// <summary>
    /// DTO cho báo cáo t?ng h?p
    /// </summary>
    public class ReportSummaryDto
    {
        // Thông tin th?i gian
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string ReportPeriod => $"{FromDate:dd/MM/yyyy} - {ToDate:dd/MM/yyyy}";

        // Th?ng kê thi th?
        public int TotalReceived { get; set; }
        public int TotalHandedOver { get; set; }
        public int TotalInStorage { get; set; }
        public int TotalOverdue { get; set; }

        // Th?ng kê kho l?nh
        public int TotalStorageSlots { get; set; }
        public int AvailableSlots { get; set; }
        public int OccupiedSlots { get; set; }
        public int MaintenanceSlots { get; set; }
        public int PendingCleaningSlots { get; set; }
        public double UsagePercentage => TotalStorageSlots > 0 
            ? Math.Round((double)OccupiedSlots / TotalStorageSlots * 100, 1) : 0;

        // Th?ng kê tài chính
        public decimal TotalRevenue { get; set; }
        public decimal AverageDailyRevenue { get; set; }
        public decimal PricePerDay { get; set; }
        public int TotalStorageDays { get; set; }

        // Th?ng kê b?o trì
        public int TotalMaintenanceCount { get; set; }
        public int CompletedMaintenanceCount { get; set; }

        // Chi ti?t theo ngày
        public List<DailyStatDto> DailyStats { get; set; } = new();

        // Chi ti?t theo zone
        public List<ZoneReportDto> ZoneStats { get; set; } = new();

        // Top nguyên nhân t? vong
        public List<CauseOfDeathStatDto> TopCausesOfDeath { get; set; } = new();
    }

    /// <summary>
    /// Th?ng kê theo ngày
    /// </summary>
    public class DailyStatDto
    {
        public DateTime Date { get; set; }
        public string DateDisplay => Date.ToString("dd/MM/yyyy");
        public int ReceivedCount { get; set; }
        public int HandedOverCount { get; set; }
        public decimal Revenue { get; set; }
    }

    /// <summary>
    /// Th?ng kê theo khu v?c
    /// </summary>
    public class ZoneReportDto
    {
        public string ZoneName { get; set; } = string.Empty;
        public int TotalSlots { get; set; }
        public int OccupiedSlots { get; set; }
        public int AvailableSlots { get; set; }
        public int MaintenanceSlots { get; set; }
        public double UsagePercentage => TotalSlots > 0 
            ? Math.Round((double)OccupiedSlots / TotalSlots * 100, 1) : 0;
    }

    /// <summary>
    /// Th?ng kê nguyên nhân t? vong
    /// </summary>
    public class CauseOfDeathStatDto
    {
        public string CauseOfDeath { get; set; } = string.Empty;
        public int Count { get; set; }
        public double Percentage { get; set; }
    }

    /// <summary>
    /// Request cho xu?t báo cáo
    /// </summary>
    public class ReportFilterRequest
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string? ReportType { get; set; } // Statistics, Financial, Storage, Maintenance
        public string? ExportFormat { get; set; } // PDF, Excel
        public bool IncludeCharts { get; set; } = true;
    }

    /// <summary>
    /// DTO cho báo cáo tài chính chi ti?t
    /// </summary>
    public class FinancialReportDto
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        
        // T?ng quan
        public decimal TotalRevenue { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal UnpaidAmount { get; set; }
        public int TotalCases { get; set; }
        public decimal AverageCostPerCase { get; set; }

        // Chi ti?t t?ng h? s?
        public List<FinancialDetailDto> Details { get; set; } = new();
    }

    /// <summary>
    /// Chi ti?t tài chính t?ng h? s?
    /// </summary>
    public class FinancialDetailDto
    {
        public int CorpseId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string StorageLocation { get; set; } = string.Empty;
        public DateTime ReceptionTime { get; set; }
        public DateTime? HandoverTime { get; set; }
        public int DaysInStorage { get; set; }
        public decimal PricePerDay { get; set; }
        public decimal TotalCost { get; set; }
        public string Status { get; set; } = string.Empty;
    }

    /// <summary>
    /// DTO cho báo cáo b?o trì
    /// </summary>
    public class MaintenanceReportDto
    {
        public int LogId { get; set; }
        public string StorageCode { get; set; } = string.Empty;
        public string Zone { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string Reason { get; set; } = string.Empty;
        public string PerformedBy { get; set; } = string.Empty;
        public string Note { get; set; } = string.Empty;
        public string Status => EndDate.HasValue ? "Hoàn t?t" : "?ang th?c hi?n";
        public int DurationDays => EndDate.HasValue 
            ? (int)(EndDate.Value - StartDate).TotalDays 
            : (int)(DateTime.Now - StartDate).TotalDays;
    }

    /// <summary>
    /// DTO cho báo cáo kho lạnh
    /// </summary>
    public class StorageReportDto
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }

        // Tổng quan
        public int TotalSlots { get; set; }
        public int AvailableSlots { get; set; }
        public int OccupiedSlots { get; set; }
        public int MaintenanceSlots { get; set; }
        public int PendingCleaningSlots { get; set; }
        public double UsagePercentage => TotalSlots > 0 
            ? Math.Round((double)OccupiedSlots / TotalSlots * 100, 1) : 0;

        // Chi tiết theo zone
        public List<ZoneStorageDetailDto> ZoneDetails { get; set; } = new();

        // Cảnh báo gần đầy (>80%)
        public List<StorageWarningDto> Warnings { get; set; } = new();

        // Lịch sử sử dụng
        public List<StorageUsageHistoryDto> UsageHistory { get; set; } = new();
    }

    /// <summary>
    /// Chi tiết kho theo zone
    /// </summary>
    public class ZoneStorageDetailDto
    {
        public string Zone { get; set; } = string.Empty;
        public int TotalSlots { get; set; }
        public int AvailableSlots { get; set; }
        public int OccupiedSlots { get; set; }
        public int MaintenanceSlots { get; set; }
        public int PendingCleaningSlots { get; set; }
        public double UsagePercentage => TotalSlots > 0 
            ? Math.Round((double)OccupiedSlots / TotalSlots * 100, 1) : 0;

        // Danh sách các ngăn
        public List<StorageSlotDetailDto> Slots { get; set; } = new();
    }

    /// <summary>
    /// Chi tiết từng ngăn
    /// </summary>
    public class StorageSlotDetailDto
    {
        public int StorageId { get; set; }
        public string LocationCode { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public int? CorpseId { get; set; }
        public string? CorpseName { get; set; }
        public DateTime? OccupiedSince { get; set; }
        public int? DaysOccupied { get; set; }
    }

    /// <summary>
    /// Cảnh báo kho gần đầy
    /// </summary>
    public class StorageWarningDto
    {
        public string Zone { get; set; } = string.Empty;
        public double UsagePercentage { get; set; }
        public string WarningLevel { get; set; } = string.Empty; // High (>90%), Medium (>80%)
        public string Message { get; set; } = string.Empty;
    }

    /// <summary>
    /// Lịch sử sử dụng kho
    /// </summary>
    public class StorageUsageHistoryDto
    {
        public DateTime Date { get; set; }
        public int OccupiedCount { get; set; }
        public int AvailableCount { get; set; }
        public double UsagePercentage { get; set; }
    }

    /// <summary>
    /// DTO cho báo cáo quá hạn
    /// </summary>
    public class OverdueReportDto
    {
        public DateTime ReportDate { get; set; } = DateTime.Now;
        public int WarningThresholdDays { get; set; } = 15;
        public int CriticalThresholdDays { get; set; } = 30;

        // Thống kê
        public int TotalOverdueCount { get; set; }
        public int CriticalCount { get; set; } // > 30 ngày
        public int WarningCount { get; set; }  // 15-30 ngày

        // Danh sách chi tiết
        public List<OverdueCorpseDto> OverdueCorpses { get; set; } = new();
    }

    /// <summary>
    /// Thông tin thi thể quá hạn
    /// </summary>
    public class OverdueCorpseDto
    {
        public int CorpseId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string IdentityNumber { get; set; } = string.Empty;
        public string StorageLocation { get; set; } = string.Empty;
        public DateTime ReceptionTime { get; set; }
        public int DaysInStorage { get; set; }
        public string SeverityLevel { get; set; } = string.Empty; // Critical, Warning
        public string SeverityColor => SeverityLevel == "Critical" ? "#dc3545" : "#ffc107";

        // Thông tin liên hệ
        public string? FamilyContactName { get; set; }
        public string? FamilyContactPhone { get; set; }
        public string? ResponsiblePerson { get; set; }

        // Gợi ý hành động
        public List<string> SuggestedActions { get; set; } = new();
        public string? Notes { get; set; }
    }
}
