using MorgueManager.Core.Enums;
using System;

namespace MorgueManager.Core.DTOs
{
    public class StorageMapDto
    {
        public int Id { get; set; }
        public string LocationCode { get; set; } = string.Empty; // A-01
        public StorageState State { get; set; }
        public string Zone { get; set; } = string.Empty; // Khu A/B

        // Thông tin người đang nằm (nếu có)
        public int? CorpseId { get; set; }
        public string? OccupantName { get; set; }
        public string? Gender { get; set; }
        public string? ReceptionDate { get; set; }
        public DateTime? ReceptionTime { get; set; }
        public string? ImagePath { get; set; } // Hình ảnh thi thể

        // Thông tin thời gian lưu trữ
        public int DaysInStorage { get; set; }
        public int WarningThreshold { get; set; } = 30;
        
        // Countdown timer - số ngày còn lại trước khi quá hạn
        public int DaysRemaining => Math.Max(0, WarningThreshold - DaysInStorage);
        public bool IsOverdue => DaysInStorage > WarningThreshold;
        public bool IsWarning => !IsOverdue && DaysRemaining <= 5; // Cảnh báo trước 5 ngày

        // Thông tin bổ sung
        public string? CauseOfDeath { get; set; }
        public decimal? CurrentCost { get; set; }
        
        // Alert level cho UI
        public string AlertLevel => IsOverdue ? "Critical" : (IsWarning ? "Warning" : "Normal");
        public string CountdownText => IsOverdue 
            ? $"Quá hạn {DaysInStorage - WarningThreshold} ngày!" 
            : $"Còn {DaysRemaining} ngày";
    }

    /// <summary>
    /// Thống kê tổng quan kho lạnh
    /// </summary>
    public class StorageStatsDto
    {
        public int TotalSlots { get; set; }
        public int AvailableSlots { get; set; }
        public int OccupiedSlots { get; set; }
        public int MaintenanceSlots { get; set; }
        public int PendingCleaningSlots { get; set; }
        public int OverdueSlots { get; set; }

        // Theo Zone
        public int ZoneATotal { get; set; }
        public int ZoneAOccupied { get; set; }
        public int ZoneBTotal { get; set; }
        public int ZoneBOccupied { get; set; }

        // Tỷ lệ sử dụng
        public double UsagePercentage => TotalSlots > 0 ? Math.Round((double)OccupiedSlots / TotalSlots * 100, 1) : 0;
        public double ZoneAPercentage => ZoneATotal > 0 ? Math.Round((double)ZoneAOccupied / ZoneATotal * 100, 1) : 0;
        public double ZoneBPercentage => ZoneBTotal > 0 ? Math.Round((double)ZoneBOccupied / ZoneBTotal * 100, 1) : 0;
    }
}
