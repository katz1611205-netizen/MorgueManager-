using System;
using System.Collections.Generic;

namespace MorgueManager.Core.DTOs
{
    public class DashboardKpiDto
    {
        // ========== KPI Cards (Hiện tại) =========
        public int TotalCorpsesInMorgue { get; set; } // Đang lưu giữ (Chưa bàn giao)
        public int AvailableSlots { get; set; }       // Ngăn trống
        public int OccupiedSlots { get; set; }        // Ngăn đang có người
        public int MaintenanceSlots { get; set; }        // Ngăn bảo trì
        public decimal CurrentStoragePrice { get; set; }  // Giá lưu giữ hiện tại

        // ========== KPI Cards (Mới) =========
        public int OverdueCount { get; set; }           // Số lượng lưu quá hạn (>30 ngày)
        public int TodayReceptions { get; set; }        // Tiếp nhận hôm nay
        public int WeeklyHandovers { get; set; }        // Bàn giao trong tuần
        public decimal MonthlyRevenue { get; set; }     // Doanh thu tháng (ước tính)
        public int PendingHandover { get; set; }        // Chờ bàn giao

        // ========== Chart Data =========
        public List<string> Labels { get; set; } = new List<string>(); // Ngày (20/10, 21/10...)
        public List<int> Values { get; set; } = new List<int>();       // Số lượng tiếp nhận
        public List<int> ExportValues { get; set; } = new List<int>();

        // ========== Thông báo =========
        public List<NotificationDto> RecentNotifications { get; set; } = new List<NotificationDto>();

        // ========== Zone Statistics =========
        public List<ZoneStatDto> ZoneStats { get; set; } = new List<ZoneStatDto>();

        // ========== Activity Log =========
        public List<ActivityLogDto> RecentActivities { get; set; } = new List<ActivityLogDto>();
    }

    /// <summary>
    /// Thống kê theo khu vực (Zone)
    /// </summary>
    public class ZoneStatDto
    {
        public string ZoneName { get; set; } = string.Empty;
        public int Occupied { get; set; }
        public int Total { get; set; }
        public int HandedOver { get; set; }  // Số đã bàn giao trong zone (7 ngày qua)
        public double Percentage => Total > 0 ? Math.Round((double)Occupied / Total * 100, 1) : 0;
        public string Color { get; set; } = "#4F46E5"; // Indigo mặc định
    }

    /// <summary>
    /// Log hoạt động gần đây
    /// </summary>
    public class ActivityLogDto
    {
        public int Id { get; set; }
        public DateTime Timestamp { get; set; }
        public string ActionType { get; set; } = string.Empty;
        public string ActionTypeDisplay { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string EntityType { get; set; } = string.Empty;
        public int? EntityId { get; set; }
        public string Location { get; set; } = string.Empty;
        public string PerformedBy { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public DateTime ActionTime { get; set; }
        public string ActionTimeDisplay => ActionTime != default ? ActionTime.ToString("HH:mm dd/MM/yyyy") : Timestamp.ToString("HH:mm dd/MM/yyyy");
        public string Icon { get; set; } = "📋";
        public string Color { get; set; } = "#818CF8";
    }

    /// <summary>
    /// Request lọc lịch sử hoạt động
    /// </summary>
    public class ActivityLogFilterRequest
    {
        public string? Keyword { get; set; }
        public string? ActionType { get; set; }
        public string? EntityType { get; set; }
        public int? EntityId { get; set; }
        public int? UserId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 50;
    }

    /// <summary>
    /// Request ghi log hoạt động
    /// </summary>
    public class CreateActivityLogRequest
    {
        public string ActionType { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string EntityType { get; set; } = string.Empty;
        public int? EntityId { get; set; }
        public string? OldValues { get; set; }
        public string? NewValues { get; set; }
    }
}
