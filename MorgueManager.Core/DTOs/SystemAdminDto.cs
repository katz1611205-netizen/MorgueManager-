using System;
using System.Collections.Generic;

namespace MorgueManager.Core.DTOs
{
    #region System Settings DTOs

    /// <summary>
    /// DTO cấu hình hệ thống tổng hợp
    /// </summary>
    public class SystemSettingsFullDto
    {
        // Thông tin tổ chức
        public string OrganizationName { get; set; } = "Bệnh viện Đa Khoa";
        public string OrganizationAddress { get; set; } = string.Empty;
        public string OrganizationPhone { get; set; } = string.Empty;
        public string OrganizationEmail { get; set; } = string.Empty;
        public string LogoPath { get; set; } = string.Empty;

        // Cấu hình lưu trữ
        public decimal PricePerDay { get; set; } = 500000;
        public int WarningThresholdDays { get; set; } = 30;
        public int CriticalThresholdDays { get; set; } = 45;

        // Cấu hình thông báo
        public bool EnableEmailNotification { get; set; } = false;
        public string SmtpServer { get; set; } = string.Empty;
        public int SmtpPort { get; set; } = 587;
        public string SmtpUsername { get; set; } = string.Empty;
        public string SmtpPassword { get; set; } = string.Empty;

        // Cấu hình sao lưu
        public bool EnableAutoBackup { get; set; } = false;
        public string BackupPath { get; set; } = string.Empty;
        public int BackupRetentionDays { get; set; } = 30;
    }

    /// <summary>
    /// DTO cập nhật cấu hình
    /// </summary>
    public class UpdateSettingRequest
    {
        public string Key { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
    }

    #endregion

    #region Storage Config DTOs

    /// <summary>
    /// DTO thông tin ngăn lạnh đầy đủ cho admin
    /// </summary>
    public class StorageAdminDto
    {
        public int Id { get; set; }
        public string LocationCode { get; set; } = string.Empty;
        public string Zone { get; set; } = string.Empty;
        public string ZoneDisplay { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string StateDisplay { get; set; } = string.Empty;
        public int? DeadlineDays { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? LastUsedDate { get; set; }
        public int TotalUsageCount { get; set; }
        public string CurrentOccupant { get; set; } = string.Empty;
    }

    /// <summary>
    /// DTO tạo ngăn lạnh mới
    /// </summary>
    public class CreateStorageRequest
    {
        public string LocationCode { get; set; } = string.Empty;
        public int Zone { get; set; } // 0 = A, 1 = B
        public int? DeadlineDays { get; set; }
    }

    /// <summary>
    /// DTO cập nhật ngăn lạnh
    /// </summary>
    public class UpdateStorageRequest
    {
        public int Id { get; set; }
        public string LocationCode { get; set; } = string.Empty;
        public int Zone { get; set; }
        public int? DeadlineDays { get; set; }
    }

    /// <summary>
    /// DTO thống kê Zone
    /// </summary>
    public class ZoneStatsDto
    {
        public string Zone { get; set; } = string.Empty;
        public string ZoneName { get; set; } = string.Empty;
        public int TotalSlots { get; set; }
        public int AvailableSlots { get; set; }
        public int OccupiedSlots { get; set; }
        public int MaintenanceSlots { get; set; }
        public double UsagePercent { get; set; }
    }

    #endregion

    #region Activity Log DTOs (Extended - uses existing ActivityLogFilterRequest from DashboardKpiDto.cs)

    /// <summary>
    /// DTO nhật ký hoạt động chi tiết
    /// </summary>
    public class ActivityLogDetailDto
    {
        public int Id { get; set; }
        public string ActionType { get; set; } = string.Empty;
        public string ActionTypeDisplay { get; set; } = string.Empty;
        public string EntityType { get; set; } = string.Empty;
        public int? EntityId { get; set; }
        public string EntityName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public DateTime ActionTime { get; set; }
        public string ActionTimeDisplay { get; set; } = string.Empty;
        public string IpAddress { get; set; } = string.Empty;
        public string OldValues { get; set; } = string.Empty;
        public string NewValues { get; set; } = string.Empty;
    }

    /// <summary>
    /// DTO thống kê nhật ký
    /// </summary>
    public class ActivityLogStatsDto
    {
        public int TotalLogs { get; set; }
        public int TodayLogs { get; set; }
        public int ThisWeekLogs { get; set; }
        public Dictionary<string, int> LogsByActionType { get; set; } = new();
        public Dictionary<string, int> LogsByUser { get; set; } = new();
        public List<ActivityLogDetailDto> RecentLogs { get; set; } = new();
    }

    #endregion

    #region Backup DTOs

    /// <summary>
    /// DTO thông tin bản sao lưu
    /// </summary>
    public class BackupInfoDto
    {
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public long FileSizeBytes { get; set; }
        public string FileSizeDisplay { get; set; } = string.Empty;
        public string BackupType { get; set; } = string.Empty; // Manual, Auto
        public bool IsValid { get; set; }
    }

    /// <summary>
    /// DTO kết quả sao lưu
    /// </summary>
    public class BackupResultDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public long FileSizeBytes { get; set; }
        public TimeSpan Duration { get; set; }
    }

    #endregion

    #region System Dashboard DTOs

    /// <summary>
    /// DTO Dashboard quản trị tổng hợp
    /// </summary>
    public class SystemDashboardDto
    {
        // Thống kê tổng quan
        public int TotalUsers { get; set; }
        public int ActiveUsers { get; set; }
        public int TotalCorpses { get; set; }
        public int CorpsesInStorage { get; set; }
        public int TotalStorages { get; set; }
        public int AvailableStorages { get; set; }

        // Thống kê hoạt động
        public int TodayActions { get; set; }
        public int ThisWeekActions { get; set; }
        public int ThisMonthActions { get; set; }

        // Cảnh báo hệ thống
        public List<SystemAlertDto> Alerts { get; set; } = new();

        // Thống kê theo thời gian
        public List<DailyStatsDto> Last7DaysStats { get; set; } = new();

        // Thông tin hệ thống
        public string DatabaseSize { get; set; } = string.Empty;
        public string LastBackupDate { get; set; } = string.Empty;
        public string SystemVersion { get; set; } = "1.0.0";
        public DateTime ServerTime { get; set; }
    }

    /// <summary>
    /// DTO cảnh báo hệ thống
    /// </summary>
    public class SystemAlertDto
    {
        public string AlertType { get; set; } = string.Empty; // Warning, Error, Info
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string Icon { get; set; } = "⚠️";
    }

    /// <summary>
    /// DTO thống kê theo ngày
    /// </summary>
    public class DailyStatsDto
    {
        public DateTime Date { get; set; }
        public string DateDisplay { get; set; } = string.Empty;
        public int NewCorpses { get; set; }
        public int HandedOver { get; set; }
        public int TotalActions { get; set; }
    }

    #endregion

    #region User Management DTOs (Extended)

    /// <summary>
    /// DTO thông tin đăng nhập
    /// </summary>
    public class UserLoginHistoryDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public DateTime LoginTime { get; set; }
        public string LoginTimeDisplay { get; set; } = string.Empty;
        public string IpAddress { get; set; } = string.Empty;
        public bool IsSuccess { get; set; }
        public string FailReason { get; set; } = string.Empty;
    }

    #endregion
}
