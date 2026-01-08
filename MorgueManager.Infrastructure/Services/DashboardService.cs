using Microsoft.EntityFrameworkCore;
using MorgueManager.Core.Common;
using MorgueManager.Core.DTOs;
using MorgueManager.Core.Enums;
using MorgueManager.Core.Interfaces.Services;
using MorgueManager.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MorgueManager.Infrastructure.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly MorgueDbContext _context;

        public DashboardService(MorgueDbContext context)
        {
            _context = context;
        }

        public async Task<ServiceResult<DashboardKpiDto>> GetDashboardDataAsync()
        {
            var data = new DashboardKpiDto();

            try
            {
                // ========== 1. Số liệu ngăn lạnh ==========
                var storageStats = await _context.Storages
                    .GroupBy(s => s.State)
                    .Select(g => new { State = g.Key, Count = g.Count() })
                    .ToListAsync();

                data.AvailableSlots = storageStats.FirstOrDefault(x => x.State == StorageState.Available)?.Count ?? 0;
                data.OccupiedSlots = storageStats.FirstOrDefault(x => x.State == StorageState.Occupied)?.Count ?? 0;
                data.MaintenanceSlots = storageStats.FirstOrDefault(x => x.State == StorageState.Maintenance)?.Count ?? 0;

                // ========== 2. Tổng số đang lưu ==========
                data.TotalCorpsesInMorgue = await _context.Corpses
                    .CountAsync(c => c.Status != CorpseStatus.HandedOver);

                // ========== 3. Giá lưu trữ ==========
                var priceConfig = await _context.SystemConfigs.FirstOrDefaultAsync(x => x.Key == "PricePerDay");
                data.CurrentStoragePrice = priceConfig != null && decimal.TryParse(priceConfig.Value, out decimal price) 
                    ? price : 500000;

                // ========== 4. Lấy ngưỡng cảnh báo ==========
                var thresholdConfig = await _context.SystemConfigs.FirstOrDefaultAsync(x => x.Key == "WarningThreshold");
                int warningDays = thresholdConfig != null && int.TryParse(thresholdConfig.Value, out int t) ? t : 30;

                // ========== 5. KPI MỚI ==========
                
                // Số lượng lưu quá hạn
                data.OverdueCount = await _context.Corpses
                    .CountAsync(c => c.Status != CorpseStatus.HandedOver 
                                  && c.ReceptionTime.AddDays(warningDays) <= DateTime.Now);

                // Tiếp nhận hôm nay
                var today = DateTime.Today;
                data.TodayReceptions = await _context.Corpses
                    .CountAsync(c => c.ReceptionTime.Date == today);

                // Bàn giao trong tuần
                var weekStart = today.AddDays(-(int)today.DayOfWeek);
                data.WeeklyHandovers = await _context.Corpses
                    .CountAsync(c => c.HandoverTime != null && c.HandoverTime.Value.Date >= weekStart);

                // Chờ bàn giao (đang lưu trữ)
                data.PendingHandover = await _context.Corpses
                    .CountAsync(c => c.Status == CorpseStatus.InStorage);

                // Doanh thu tháng (ước tính = số ngày lưu * giá/ngày)
                var monthStart = new DateTime(today.Year, today.Month, 1);
                var corpseThisMonth = await _context.Corpses
                    .Where(c => c.ReceptionTime >= monthStart || (c.Status != CorpseStatus.HandedOver))
                    .Select(c => new { c.ReceptionTime, c.HandoverTime })
                    .ToListAsync();

                decimal totalRevenue = 0;
                foreach (var c in corpseThisMonth)
                {
                    var startDate = c.ReceptionTime > monthStart ? c.ReceptionTime : monthStart;
                    var endDate = c.HandoverTime ?? DateTime.Now;
                    var days = Math.Max(1, (endDate - startDate).Days);
                    totalRevenue += days * data.CurrentStoragePrice;
                }
                data.MonthlyRevenue = totalRevenue;

                // ========== 6. Biểu đồ 7 ngày ==========
                var sevenDaysAgo = DateTime.Today.AddDays(-6);

                var importData = await _context.Corpses
                    .Where(c => c.ReceptionTime >= sevenDaysAgo)
                    .GroupBy(c => c.ReceptionTime.Date)
                    .Select(g => new { Date = g.Key, Count = g.Count() })
                    .ToListAsync();

                var exportData = await _context.Corpses
                    .Where(c => c.HandoverTime != null && c.HandoverTime >= sevenDaysAgo)
                    .GroupBy(c => c.HandoverTime!.Value.Date)
                    .Select(g => new { Date = g.Key, Count = g.Count() })
                    .ToListAsync();

                for (int i = 0; i < 7; i++)
                {
                    var date = sevenDaysAgo.AddDays(i);
                    data.Labels.Add(date.ToString("dd/MM"));
                    data.Values.Add(importData.FirstOrDefault(x => x.Date == date)?.Count ?? 0);
                    data.ExportValues.Add(exportData.FirstOrDefault(x => x.Date == date)?.Count ?? 0);
                }

                // ========== 7. Zone Statistics ==========
                data.ZoneStats = await GetZoneStatsAsync();

                // ========== 8. Activity Log ==========
                data.RecentActivities = await GetRecentActivitiesAsync();

                // ========== 9. Thông báo ==========
                data.RecentNotifications = await GetRecentNotificationsAsync();

                return ServiceResult<DashboardKpiDto>.Ok(data);
            }
            catch (Exception ex)
            {
                return ServiceResult<DashboardKpiDto>.Fail($"Lỗi Dashboard: {ex.Message}");
            }
        }

        /// <summary>
        /// Thống kê theo Zone (khu vực)
        /// </summary>
        private async Task<List<ZoneStatDto>> GetZoneStatsAsync()
        {
            var stats = new List<ZoneStatDto>();
            // Đổi màu Khu B từ #10B981 (xanh lá - trùng màu Bàn giao) sang #EC4899 (hồng)
            var colors = new[] { "#4F46E5", "#EC4899", "#F59E0B", "#EF4444", "#8B5CF6" };

            try
            {
                var sevenDaysAgo = DateTime.Today.AddDays(-6);

                // Lấy dữ liệu storage theo zone
                var zoneData = await _context.Storages
                    .GroupBy(s => s.Zone)
                    .Select(g => new
                    {
                        Zone = g.Key,
                        Total = g.Count(),
                        Occupied = g.Count(s => s.State == StorageState.Occupied)
                    })
                    .OrderBy(x => x.Zone)
                    .ToListAsync();

                // Lấy số đã bàn giao theo zone trong 7 ngày qua
                var handedOverByZone = await _context.Corpses
                    .Where(c => c.HandoverTime != null 
                             && c.HandoverTime >= sevenDaysAgo 
                             && c.Storage != null)
                    .GroupBy(c => c.Storage!.Zone)
                    .Select(g => new
                    {
                        Zone = g.Key,
                        Count = g.Count()
                    })
                    .ToListAsync();

                int colorIndex = 0;
                foreach (var zone in zoneData)
                {
                    var handedOver = handedOverByZone.FirstOrDefault(x => x.Zone == zone.Zone)?.Count ?? 0;
                    
                    stats.Add(new ZoneStatDto
                    {
                        ZoneName = $"Khu {zone.Zone}",
                        Total = zone.Total,
                        Occupied = zone.Occupied,
                        HandedOver = handedOver,
                        Color = colors[colorIndex % colors.Length]
                    });
                    colorIndex++;
                }
            }
            catch { }

            return stats;
        }

        /// <summary>
        /// Log hoạt động gần đây
        /// </summary>
        private async Task<List<ActivityLogDto>> GetRecentActivitiesAsync()
        {
            var activities = new List<ActivityLogDto>();

            try
            {
                // Tiếp nhận gần đây
                var receptions = await _context.Corpses
                    .OrderByDescending(c => c.ReceptionTime)
                    .Take(5)
                    .Select(c => new
                    {
                        Time = c.ReceptionTime,
                        c.FullName,
                        Storage = c.Storage != null ? c.Storage.LocationCode : "N/A"
                    })
                    .ToListAsync();

                foreach (var r in receptions)
                {
                    activities.Add(new ActivityLogDto
                    {
                        Timestamp = r.Time,
                        ActionType = "Reception",
                        Description = $"Tiếp nhận: {r.FullName}",
                        Location = r.Storage,
                        Icon = "📥",
                        Color = "#818CF8"
                    });
                }

                // Bàn giao gần đây
                var handovers = await _context.Corpses
                    .Where(c => c.HandoverTime != null)
                    .OrderByDescending(c => c.HandoverTime)
                    .Take(3)
                    .Select(c => new
                    {
                        Time = c.HandoverTime!.Value,
                        c.FullName
                    })
                    .ToListAsync();

                foreach (var h in handovers)
                {
                    activities.Add(new ActivityLogDto
                    {
                        Timestamp = h.Time,
                        ActionType = "Handover",
                        Description = $"Bàn giao: {h.FullName}",
                        Location = "-",
                        Icon = "📤",
                        Color = "#10B981"
                    });
                }

                // Bảo trì gần đây
                var maintenances = await _context.MaintenanceLogs
                    .OrderByDescending(m => m.StartDate)
                    .Take(2)
                    .Select(m => new
                    {
                        Time = m.StartDate,
                        m.Reason,
                        Storage = m.Storage.LocationCode
                    })
                    .ToListAsync();

                foreach (var m in maintenances)
                {
                    activities.Add(new ActivityLogDto
                    {
                        Timestamp = m.Time,
                        ActionType = "Maintenance",
                        Description = m.Reason,
                        Location = m.Storage,
                        Icon = "🔧",
                        Color = "#F59E0B"
                    });
                }

                return activities
                    .OrderByDescending(a => a.Timestamp)
                    .Take(10)
                    .ToList();
            }
            catch
            {
                return activities;
            }
        }

        /// <summary>
        /// Lấy danh sách thông báo từ database
        /// </summary>
        private async Task<List<NotificationDto>> GetRecentNotificationsAsync()
        {
            var notifications = new List<NotificationDto>();
            var warningDays = 30;

            try
            {
                var thresholdConfig = await _context.SystemConfigs
                    .FirstOrDefaultAsync(x => x.Key == "WarningThreshold");
                if (thresholdConfig != null && int.TryParse(thresholdConfig.Value, out int threshold))
                    warningDays = threshold;

                // Cảnh báo quá hạn
                var overdueCorpses = await _context.Corpses
                    .Where(c => c.Status != CorpseStatus.HandedOver
                             && c.ReceptionTime.AddDays(warningDays) <= DateTime.Now)
                    .OrderByDescending(c => c.ReceptionTime)
                    .Take(3)
                    .Select(c => new
                    {
                        c.FullName,
                        c.ReceptionTime,
                        StorageCode = c.Storage != null ? c.Storage.LocationCode : "N/A",
                        DaysStored = (DateTime.Now - c.ReceptionTime).Days
                    })
                    .ToListAsync();

                foreach (var corpse in overdueCorpses)
                {
                    notifications.Add(new NotificationDto
                    {
                        Type = "Warning",
                        Title = "Cảnh báo quá hạn",
                        Content = $"{corpse.FullName} - Ngăn {corpse.StorageCode} đã lưu {corpse.DaysStored} ngày",
                        CreatedAt = DateTime.Now,
                        Icon = "⚠️"
                    });
                }

                // Tiếp nhận gần đây
                var recentReceptions = await _context.Corpses
                    .Where(c => c.ReceptionTime >= DateTime.Now.AddHours(-24))
                    .OrderByDescending(c => c.ReceptionTime)
                    .Take(3)
                    .Select(c => new
                    {
                        c.FullName,
                        c.ReceptionTime,
                        StorageCode = c.Storage != null ? c.Storage.LocationCode : "Chưa phân"
                    })
                    .ToListAsync();

                foreach (var reception in recentReceptions)
                {
                    notifications.Add(new NotificationDto
                    {
                        Type = "Info",
                        Title = "Tiếp nhận mới",
                        Content = $"Đã tiếp nhận: {reception.FullName} → {reception.StorageCode}",
                        CreatedAt = reception.ReceptionTime,
                        Icon = "📥"
                    });
                }

                // Bàn giao gần đây
                var recentHandovers = await _context.Corpses
                    .Where(c => c.HandoverTime != null && c.HandoverTime >= DateTime.Now.AddHours(-24))
                    .OrderByDescending(c => c.HandoverTime)
                    .Take(2)
                    .Select(c => new { c.FullName, HandoverTime = c.HandoverTime!.Value })
                    .ToListAsync();

                foreach (var handover in recentHandovers)
                {
                    notifications.Add(new NotificationDto
                    {
                        Type = "Success",
                        Title = "Bàn giao thành công",
                        Content = $"Đã bàn giao: {handover.FullName}",
                        CreatedAt = handover.HandoverTime,
                        Icon = "✅"
                    });
                }

                // Ngăn bảo trì
                var maintenanceStorages = await _context.Storages
                    .Where(s => s.State == StorageState.Maintenance)
                    .Take(2)
                    .Select(s => s.LocationCode)
                    .ToListAsync();

                if (maintenanceStorages.Any())
                {
                    notifications.Add(new NotificationDto
                    {
                        Type = "Warning",
                        Title = "Bảo trì hệ thống",
                        Content = $"Ngăn đang bảo trì: {string.Join(", ", maintenanceStorages)}",
                        CreatedAt = DateTime.Now.AddMinutes(-30),
                        Icon = "🔧"
                    });
                }

                if (!notifications.Any())
                {
                    notifications.Add(new NotificationDto
                    {
                        Type = "Info",
                        Title = "Hệ thống",
                        Content = "Hệ thống hoạt động bình thường",
                        CreatedAt = DateTime.Now,
                        Icon = "💚"
                    });
                }

                return notifications.OrderByDescending(n => n.CreatedAt).Take(10).ToList();
            }
            catch
            {
                return new List<NotificationDto>
                {
                    new NotificationDto { Type = "Info", Title = "Hệ thống", Content = "Đang tải...", CreatedAt = DateTime.Now, Icon = "📋" }
                };
            }
        }
    }
}
