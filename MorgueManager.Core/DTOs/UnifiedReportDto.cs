using System;
using System.Collections.Generic;

namespace MorgueManager.Core.DTOs;

/// <summary>
/// DTO thống nhất cho báo cáo - Đồng bộ với Dashboard và StorageMap
/// </summary>
public class UnifiedReportDto
{
    // ========== THÔNG TIN THỜI GIAN ==========
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public DateTime GeneratedAt { get; set; } = DateTime.Now;
    public string ReportPeriod => $"{FromDate:dd/MM/yyyy} - {ToDate:dd/MM/yyyy}";
    public int TotalDaysInPeriod => (int)(ToDate - FromDate).TotalDays + 1;

    // ========== THỐNG KÊ THI THỂ (Đồng bộ với Dashboard) ==========
    /// <summary>
    /// Tổng số thi thể đang lưu trữ (chưa bàn giao) - Khớp với Dashboard.TotalCorpsesInMorgue
    /// </summary>
    public int TotalInStorage { get; set; }

    /// <summary>
    /// Số tiếp nhận trong khoảng thời gian
    /// </summary>
    public int TotalReceived { get; set; }

    /// <summary>
    /// Số bàn giao trong khoảng thời gian
    /// </summary>
    public int TotalHandedOver { get; set; }

    /// <summary>
    /// Số quá hạn (>WarningThreshold ngày) - Khớp với Dashboard.OverdueCount
    /// </summary>
    public int TotalOverdue { get; set; }

    /// <summary>
    /// Tiếp nhận hôm nay - Khớp với Dashboard.TodayReceptions
    /// </summary>
    public int TodayReceptions { get; set; }

    /// <summary>
    /// Bàn giao trong tuần - Khớp với Dashboard.WeeklyHandovers  
    /// </summary>
    public int WeeklyHandovers { get; set; }

    /// <summary>
    /// Chờ bàn giao - Khớp với Dashboard.PendingHandover
    /// </summary>
    public int PendingHandover { get; set; }

    // ========== THỐNG KÊ KHO LẠNH (Đồng bộ với StorageMap) ==========
    /// <summary>
    /// Tổng số ngăn - Khớp với StorageStats.TotalSlots
    /// </summary>
    public int TotalStorageSlots { get; set; }

    /// <summary>
    /// Ngăn trống - Khớp với Dashboard.AvailableSlots và StorageStats.AvailableSlots
    /// </summary>
    public int AvailableSlots { get; set; }

    /// <summary>
    /// Ngăn đang dùng - Khớp với Dashboard.OccupiedSlots và StorageStats.OccupiedSlots
    /// </summary>
    public int OccupiedSlots { get; set; }

    /// <summary>
    /// Ngăn bảo trì - Khớp với Dashboard.MaintenanceSlots và StorageStats.MaintenanceSlots
    /// </summary>
    public int MaintenanceSlots { get; set; }

    /// <summary>
    /// Ngăn chờ vệ sinh
    /// </summary>
    public int PendingCleaningSlots { get; set; }

    /// <summary>
    /// Tỷ lệ sử dụng kho (%) - Khớp với StorageStats.UsagePercentage
    /// </summary>
    public double UsagePercentage => TotalStorageSlots > 0
        ? Math.Round((double)OccupiedSlots / TotalStorageSlots * 100, 1) : 0;

    // ========== THỐNG KÊ TÀI CHÍNH ==========
    /// <summary>
    /// Giá lưu trữ/ngày từ SystemConfig
    /// </summary>
    public decimal PricePerDay { get; set; }

    /// <summary>
    /// Tổng doanh thu trong khoảng thời gian
    /// </summary>
    public decimal TotalRevenue { get; set; }

    /// <summary>
    /// Doanh thu tháng - Khớp với Dashboard.MonthlyRevenue
    /// </summary>
    public decimal MonthlyRevenue { get; set; }

    /// <summary>
    /// Doanh thu trung bình/ngày
    /// </summary>
    public decimal AverageDailyRevenue => TotalDaysInPeriod > 0
        ? Math.Round(TotalRevenue / TotalDaysInPeriod, 0) : 0;

    /// <summary>
    /// Tổng số ngày lưu trữ (tất cả thi thể cộng lại)
    /// </summary>
    public int TotalStorageDays { get; set; }

    // ========== THỐNG KÊ BẢO TRÌ ==========
    public int TotalMaintenanceCount { get; set; }
    public int CompletedMaintenanceCount { get; set; }

    // ========== NGƯỠNG CẢNH BÁO ==========
    /// <summary>
    /// Ngưỡng cảnh báo (ngày) từ SystemConfig
    /// </summary>
    public int WarningThresholdDays { get; set; } = 30;

    /// <summary>
    /// Ngưỡng nghiêm trọng (ngày)
    /// </summary>
    public int CriticalThresholdDays { get; set; } = 45;

    // ========== DỮ LIỆU CHI TIẾT ==========
    /// <summary>
    /// Thống kê theo ngày - Khớp với Dashboard chart data
    /// </summary>
    public List<DailyStatDto> DailyStats { get; set; } = [];

    /// <summary>
    /// Thống kê theo Zone - Khớp với Dashboard.ZoneStats và StorageMap zones
    /// </summary>
    public List<ZoneReportDto> ZoneStats { get; set; } = [];

    /// <summary>
    /// Top nguyên nhân tử vong
    /// </summary>
    public List<CauseOfDeathStatDto> TopCausesOfDeath { get; set; } = [];

    /// <summary>
    /// Cảnh báo kho
    /// </summary>
    public List<StorageWarningDto> StorageWarnings { get; set; } = [];
}

/// <summary>
/// DTO so sánh dữ liệu giữa các module để kiểm tra đồng bộ
/// </summary>
public class DataSyncCheckDto
{
    public DateTime CheckedAt { get; set; } = DateTime.Now;
    public bool IsSynced { get; set; }
    public List<string> Discrepancies { get; set; } = [];

    // Dashboard values
    public int Dashboard_TotalInStorage { get; set; }
    public int Dashboard_AvailableSlots { get; set; }
    public int Dashboard_OccupiedSlots { get; set; }
    public int Dashboard_OverdueCount { get; set; }
    public int Dashboard_TodayReceptions { get; set; }
    public int Dashboard_WeeklyHandovers { get; set; }

    // StorageMap values
    public int Storage_TotalSlots { get; set; }
    public int Storage_AvailableSlots { get; set; }
    public int Storage_OccupiedSlots { get; set; }
    public int Storage_OverdueSlots { get; set; }

    // Report values
    public int Report_TotalInStorage { get; set; }
    public int Report_AvailableSlots { get; set; }
    public int Report_OccupiedSlots { get; set; }
    public int Report_TotalOverdue { get; set; }
}
