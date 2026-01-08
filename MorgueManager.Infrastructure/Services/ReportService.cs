using Microsoft.EntityFrameworkCore;
using MorgueManager.Core.Common;
using MorgueManager.Core.DTOs;
using MorgueManager.Core.Enums;
using MorgueManager.Core.Interfaces.Services;
using MorgueManager.Infrastructure.Data;
using MorgueManager.Infrastructure.Services.Export;

namespace MorgueManager.Infrastructure.Services;

/// <summary>
/// Implementation của Report Service - Đồng bộ với Dashboard và StorageMap
/// </summary>
public class ReportService : IReportService
{
    private readonly MorgueDbContext _context;
    private readonly PdfReportGenerator _pdfGenerator;
    private readonly ExcelReportGenerator _excelGenerator;

    public ReportService(MorgueDbContext context)
    {
        _context = context;
        _pdfGenerator = new PdfReportGenerator();
        _excelGenerator = new ExcelReportGenerator();
    }

    #region Core Data Query Methods (Shared Logic)

    /// <summary>
    /// Lấy cấu hình hệ thống - dùng chung cho tất cả methods
    /// </summary>
    private async Task<(decimal pricePerDay, int warningDays, int criticalDays)> GetSystemConfigAsync()
    {
        var priceConfig = await _context.SystemConfigs.FirstOrDefaultAsync(c => c.Key == "PricePerDay");
        var warningConfig = await _context.SystemConfigs.FirstOrDefaultAsync(c => c.Key == "WarningThreshold");
        var criticalConfig = await _context.SystemConfigs.FirstOrDefaultAsync(c => c.Key == "CriticalThreshold");

        var pricePerDay = decimal.TryParse(priceConfig?.Value, out var p) ? p : 500000m;
        var warningDays = int.TryParse(warningConfig?.Value, out var w) ? w : 30;
        var criticalDays = int.TryParse(criticalConfig?.Value, out var c) ? c : 45;

        return (pricePerDay, warningDays, criticalDays);
    }

    /// <summary>
    /// Lấy thống kê kho lạnh REALTIME - Logic giống StorageService.GetStorageStatsAsync()
    /// </summary>
    private async Task<(int total, int available, int occupied, int maintenance, int pendingCleaning)> GetStorageStatsRealtimeAsync()
    {
        var storageStats = await _context.Storages
            .GroupBy(s => s.State)
            .Select(g => new { State = g.Key, Count = g.Count() })
            .ToListAsync();

        var total = storageStats.Sum(x => x.Count);
        var available = storageStats.FirstOrDefault(x => x.State == StorageState.Available)?.Count ?? 0;
        var occupied = storageStats.FirstOrDefault(x => x.State == StorageState.Occupied)?.Count ?? 0;
        var maintenance = storageStats.FirstOrDefault(x => x.State == StorageState.Maintenance)?.Count ?? 0;
        var pendingCleaning = storageStats.FirstOrDefault(x => x.State == StorageState.PendingCleaning)?.Count ?? 0;

        return (total, available, occupied, maintenance, pendingCleaning);
    }

    /// <summary>
    /// Đếm thi thể theo trạng thái - Logic giống DashboardService
    /// </summary>
    private async Task<(int inStorage, int overdue, int todayReceptions, int weeklyHandovers, int pendingHandover)> 
        GetCorpseStatsRealtimeAsync(int warningDays)
    {
        var now = DateTime.Now;
        var today = DateTime.Today;
        var weekStart = today.AddDays(-(int)today.DayOfWeek);

        // Đang lưu trữ (chưa bàn giao) - Giống Dashboard.TotalCorpsesInMorgue
        var inStorage = await _context.Corpses
            .CountAsync(c => c.Status != CorpseStatus.HandedOver);

        // Quá hạn - Giống Dashboard.OverdueCount
        var overdue = await _context.Corpses
            .CountAsync(c => c.Status != CorpseStatus.HandedOver
                          && c.ReceptionTime.AddDays(warningDays) <= now);

        // Tiếp nhận hôm nay - Giống Dashboard.TodayReceptions
        var todayReceptions = await _context.Corpses
            .CountAsync(c => c.ReceptionTime.Date == today);

        // Bàn giao trong tuần - Giống Dashboard.WeeklyHandovers
        var weeklyHandovers = await _context.Corpses
            .CountAsync(c => c.HandoverTime != null && c.HandoverTime.Value.Date >= weekStart);

        // Chờ bàn giao - Giống Dashboard.PendingHandover
        var pendingHandover = await _context.Corpses
            .CountAsync(c => c.Status == CorpseStatus.InStorage);

        return (inStorage, overdue, todayReceptions, weeklyHandovers, pendingHandover);
    }

    /// <summary>
    /// Tính doanh thu tháng - Logic giống DashboardService.MonthlyRevenue
    /// </summary>
    private async Task<decimal> CalculateMonthlyRevenueAsync(decimal pricePerDay)
    {
        var today = DateTime.Today;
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
            totalRevenue += days * pricePerDay;
        }

        return totalRevenue;
    }

    /// <summary>
    /// Thống kê theo Zone - FIX: Load data trước, transform sau (client-side)
    /// </summary>
    private async Task<List<ZoneReportDto>> GetZoneStatsAsync()
    {
        // Load raw data từ database trước
        var storages = await _context.Storages
            .Select(s => new { s.Zone, s.State })
            .ToListAsync();

        // Group và transform ở client-side
        var zoneData = storages
            .GroupBy(s => s.Zone)
            .Select(g => new ZoneReportDto
            {
                ZoneName = g.Key.ToString(),
                TotalSlots = g.Count(),
                OccupiedSlots = g.Count(s => s.State == StorageState.Occupied),
                AvailableSlots = g.Count(s => s.State == StorageState.Available),
                MaintenanceSlots = g.Count(s => s.State == StorageState.Maintenance)
            })
            .OrderBy(z => z.ZoneName)
            .ToList();

        return zoneData;
    }

    #endregion

    #region Unified Report (Đồng bộ)

    public async Task<ServiceResult<UnifiedReportDto>> GetUnifiedReportAsync(DateTime? fromDate, DateTime? toDate)
    {
        try
        {
            var from = fromDate ?? DateTime.Now.AddMonths(-1);
            var to = toDate ?? DateTime.Now;

            if (from > to)
                return ServiceResult<UnifiedReportDto>.Fail("Ngày bắt đầu phải nhỏ hơn ngày kết thúc");

            // Lấy config
            var (pricePerDay, warningDays, criticalDays) = await GetSystemConfigAsync();

            // Lấy thống kê realtime - ĐỒNG BỘ VỚI DASHBOARD VÀ STORAGE
            var (totalSlots, availableSlots, occupiedSlots, maintenanceSlots, pendingCleaningSlots) =
                await GetStorageStatsRealtimeAsync();

            var (inStorage, overdue, todayReceptions, weeklyHandovers, pendingHandover) =
                await GetCorpseStatsRealtimeAsync(warningDays);

            var monthlyRevenue = await CalculateMonthlyRevenueAsync(pricePerDay);

            // Thống kê trong khoảng thời gian
            var corpses = await _context.Corpses
                .Include(c => c.Storage)
                .Where(c =>
                    (c.ReceptionTime >= from && c.ReceptionTime <= to) ||
                    (c.HandoverTime.HasValue && c.HandoverTime.Value >= from && c.HandoverTime.Value <= to) ||
                    (c.ReceptionTime <= to && (!c.HandoverTime.HasValue || c.HandoverTime.Value >= from)))
                .ToListAsync();

            var totalReceived = corpses.Count(c => c.ReceptionTime >= from && c.ReceptionTime <= to);
            var totalHandedOver = corpses.Count(c => c.HandoverTime.HasValue &&
                c.HandoverTime.Value >= from && c.HandoverTime.Value <= to);

            // Tính tổng doanh thu và số ngày lưu trong khoảng thời gian
            var totalStorageDays = 0;
            decimal totalRevenue = 0;

            foreach (var c in corpses.Where(c => c.Status != CorpseStatus.HandedOver || 
                (c.HandoverTime.HasValue && c.HandoverTime.Value >= from)))
            {
                var startDate = c.ReceptionTime > from ? c.ReceptionTime : from;
                var endDate = c.HandoverTime.HasValue && c.HandoverTime.Value <= to
                    ? c.HandoverTime.Value
                    : (to < DateTime.Now ? to : DateTime.Now);
                var days = Math.Max(1, (int)(endDate - startDate).TotalDays);
                totalStorageDays += days;
                totalRevenue += days * pricePerDay;
            }

            // Daily stats
            var dailyStats = new List<DailyStatDto>();
            for (var date = from.Date; date <= to.Date; date = date.AddDays(1))
            {
                var receivedOnDate = corpses.Count(c => c.ReceptionTime.Date == date);
                var handedOverOnDate = corpses.Count(c =>
                    c.HandoverTime.HasValue && c.HandoverTime.Value.Date == date);

                var inStorageOnDate = corpses
                    .Where(c => c.ReceptionTime.Date <= date &&
                               (!c.HandoverTime.HasValue || c.HandoverTime.Value.Date >= date))
                    .ToList();

                dailyStats.Add(new DailyStatDto
                {
                    Date = date,
                    ReceivedCount = receivedOnDate,
                    HandedOverCount = handedOverOnDate,
                    Revenue = inStorageOnDate.Count * pricePerDay
                });
            }

            // Zone stats
            var zoneStats = await GetZoneStatsAsync();

            // Top causes of death
            var topCauses = corpses
                .Where(c => !string.IsNullOrEmpty(c.CauseOfDeath))
                .GroupBy(c => c.CauseOfDeath)
                .Select(g => new CauseOfDeathStatDto
                {
                    CauseOfDeath = g.Key ?? "Không xác định",
                    Count = g.Count(),
                    Percentage = totalReceived > 0 ? Math.Round((double)g.Count() / totalReceived * 100, 1) : 0
                })
                .OrderByDescending(c => c.Count)
                .Take(10)
                .ToList();

            // Storage warnings
            var warnings = new List<StorageWarningDto>();
            foreach (var zone in zoneStats)
            {
                if (zone.UsagePercentage > 90)
                {
                    warnings.Add(new StorageWarningDto
                    {
                        Zone = zone.ZoneName,
                        UsagePercentage = zone.UsagePercentage,
                        WarningLevel = "High",
                        Message = $"Khu {zone.ZoneName} đã đầy {zone.UsagePercentage}% - Cần chú ý!"
                    });
                }
                else if (zone.UsagePercentage > 80)
                {
                    warnings.Add(new StorageWarningDto
                    {
                        Zone = zone.ZoneName,
                        UsagePercentage = zone.UsagePercentage,
                        WarningLevel = "Medium",
                        Message = $"Khu {zone.ZoneName} đã sử dụng {zone.UsagePercentage}%"
                    });
                }
            }

            // Maintenance stats
            var maintenanceLogs = await _context.MaintenanceLogs
                .Where(m => m.StartDate >= from && m.StartDate <= to)
                .ToListAsync();

            var result = new UnifiedReportDto
            {
                FromDate = from,
                ToDate = to,
                GeneratedAt = DateTime.Now,

                // Realtime stats - ĐỒNG BỘ
                TotalInStorage = inStorage,
                TotalOverdue = overdue,
                TodayReceptions = todayReceptions,
                WeeklyHandovers = weeklyHandovers,
                PendingHandover = pendingHandover,

                // Period stats
                TotalReceived = totalReceived,
                TotalHandedOver = totalHandedOver,

                // Storage stats - ĐỒNG BỘ
                TotalStorageSlots = totalSlots,
                AvailableSlots = availableSlots,
                OccupiedSlots = occupiedSlots,
                MaintenanceSlots = maintenanceSlots,
                PendingCleaningSlots = pendingCleaningSlots,

                // Financial
                PricePerDay = pricePerDay,
                TotalRevenue = totalRevenue,
                MonthlyRevenue = monthlyRevenue,
                TotalStorageDays = totalStorageDays,

                // Config
                WarningThresholdDays = warningDays,
                CriticalThresholdDays = criticalDays,

                // Maintenance
                TotalMaintenanceCount = maintenanceLogs.Count,
                CompletedMaintenanceCount = maintenanceLogs.Count(m => m.EndDate.HasValue),

                // Details
                DailyStats = dailyStats,
                ZoneStats = zoneStats,
                TopCausesOfDeath = topCauses,
                StorageWarnings = warnings
            };

            return ServiceResult<UnifiedReportDto>.Ok(result);
        }
        catch (Exception ex)
        {
            return ServiceResult<UnifiedReportDto>.Fail($"Lỗi tạo báo cáo thống nhất: {ex.Message}");
        }
    }

    #endregion

    #region Data Sync Check

    public async Task<ServiceResult<DataSyncCheckDto>> CheckDataSyncAsync()
    {
        try
        {
            var (pricePerDay, warningDays, criticalDays) = await GetSystemConfigAsync();

            // Get realtime data
            var (totalSlots, availableSlots, occupiedSlots, maintenanceSlots, _) =
                await GetStorageStatsRealtimeAsync();

            var (inStorage, overdue, todayReceptions, weeklyHandovers, pendingHandover) =
                await GetCorpseStatsRealtimeAsync(warningDays);

            // Count overdue slots from storage perspective
            var overdueSlots = await _context.Corpses
                .CountAsync(c => c.Status != CorpseStatus.HandedOver
                              && c.StorageId.HasValue
                              && c.ReceptionTime.AddDays(warningDays) <= DateTime.Now);

            var check = new DataSyncCheckDto
            {
                CheckedAt = DateTime.Now,

                // Dashboard values (what Dashboard should show)
                Dashboard_TotalInStorage = inStorage,
                Dashboard_AvailableSlots = availableSlots,
                Dashboard_OccupiedSlots = occupiedSlots,
                Dashboard_OverdueCount = overdue,
                Dashboard_TodayReceptions = todayReceptions,
                Dashboard_WeeklyHandovers = weeklyHandovers,

                // Storage values (what StorageMap should show)
                Storage_TotalSlots = totalSlots,
                Storage_AvailableSlots = availableSlots,
                Storage_OccupiedSlots = occupiedSlots,
                Storage_OverdueSlots = overdueSlots,

                // Report values (what Report should show)
                Report_TotalInStorage = inStorage,
                Report_AvailableSlots = availableSlots,
                Report_OccupiedSlots = occupiedSlots,
                Report_TotalOverdue = overdue
            };

            // Check discrepancies
            check.Discrepancies = [];

            if (check.Dashboard_TotalInStorage != check.Report_TotalInStorage)
                check.Discrepancies.Add($"TotalInStorage: Dashboard={check.Dashboard_TotalInStorage}, Report={check.Report_TotalInStorage}");

            if (check.Dashboard_AvailableSlots != check.Storage_AvailableSlots)
                check.Discrepancies.Add($"AvailableSlots: Dashboard={check.Dashboard_AvailableSlots}, Storage={check.Storage_AvailableSlots}");

            if (check.Dashboard_OccupiedSlots != check.Storage_OccupiedSlots)
                check.Discrepancies.Add($"OccupiedSlots: Dashboard={check.Dashboard_OccupiedSlots}, Storage={check.Storage_OccupiedSlots}");

            check.IsSynced = check.Discrepancies.Count == 0;

            return ServiceResult<DataSyncCheckDto>.Ok(check);
        }
        catch (Exception ex)
        {
            return ServiceResult<DataSyncCheckDto>.Fail($"Lỗi kiểm tra đồng bộ: {ex.Message}");
        }
    }

    #endregion

    #region Summary Report

    public async Task<ServiceResult<ReportSummaryDto>> GetSummaryReportAsync(DateTime? fromDate, DateTime? toDate)
    {
        try
        {
            // Lấy UnifiedReport để đảm bảo đồng bộ
            var unifiedResult = await GetUnifiedReportAsync(fromDate, toDate);
            if (!unifiedResult.Success || unifiedResult.Data == null)
                return ServiceResult<ReportSummaryDto>.Fail(unifiedResult.Message);

            var unified = unifiedResult.Data;

            var result = new ReportSummaryDto
            {
                FromDate = unified.FromDate,
                ToDate = unified.ToDate,
                TotalReceived = unified.TotalReceived,
                TotalHandedOver = unified.TotalHandedOver,
                TotalInStorage = unified.TotalInStorage,
                TotalOverdue = unified.TotalOverdue,
                TotalStorageSlots = unified.TotalStorageSlots,
                AvailableSlots = unified.AvailableSlots,
                OccupiedSlots = unified.OccupiedSlots,
                MaintenanceSlots = unified.MaintenanceSlots,
                PendingCleaningSlots = unified.PendingCleaningSlots,
                TotalRevenue = unified.TotalRevenue,
                AverageDailyRevenue = unified.AverageDailyRevenue,
                PricePerDay = unified.PricePerDay,
                TotalStorageDays = unified.TotalStorageDays,
                TotalMaintenanceCount = unified.TotalMaintenanceCount,
                CompletedMaintenanceCount = unified.CompletedMaintenanceCount,
                DailyStats = unified.DailyStats,
                ZoneStats = unified.ZoneStats,
                TopCausesOfDeath = unified.TopCausesOfDeath
            };

            return ServiceResult<ReportSummaryDto>.Ok(result);
        }
        catch (Exception ex)
        {
            return ServiceResult<ReportSummaryDto>.Fail($"Lỗi tạo báo cáo tổng hợp: {ex.Message}");
        }
    }

    #endregion

    #region Storage Report

    public async Task<ServiceResult<StorageReportDto>> GetStorageReportAsync(DateTime? fromDate, DateTime? toDate)
    {
        try
        {
            var from = fromDate ?? DateTime.Now.AddMonths(-1);
            var to = toDate ?? DateTime.Now;

            if (from > to)
                return ServiceResult<StorageReportDto>.Fail("Ngày bắt đầu phải nhỏ hơn ngày kết thúc");

            // Lấy realtime stats - ĐỒNG BỘ
            var (totalSlots, availableSlots, occupiedSlots, maintenanceSlots, pendingCleaningSlots) =
                await GetStorageStatsRealtimeAsync();

            // ✅ FIX: Get corpse data - GroupBy để handle duplicates, lấy corpse mới nhất
            var corpseData = await _context.Corpses
                .Where(c => c.StorageId.HasValue && c.Status != CorpseStatus.HandedOver)
                .Select(c => new 
                { 
                    c.StorageId, 
                    c.Id, 
                    c.FullName, 
                    c.ReceptionTime 
                })
                .ToListAsync();

            // Group by StorageId và lấy corpse có ReceptionTime mới nhất
            var corpseDict = corpseData
                .GroupBy(c => c.StorageId!.Value)
                .ToDictionary(
                    g => g.Key, 
                    g => g.OrderByDescending(c => c.ReceptionTime).First()
                );

            var storages = await _context.Storages
                .Select(s => new 
                { 
                    s.Id, 
                    s.Zone, 
                    s.LocationCode, 
                    s.State 
                })
                .ToListAsync();

            // Zone details - Client-side grouping
            var zoneDetails = storages
                .GroupBy(s => s.Zone)
                .Select(g => new ZoneStorageDetailDto
                {
                    Zone = g.Key.ToString(),
                    TotalSlots = g.Count(),
                    AvailableSlots = g.Count(s => s.State == StorageState.Available),
                    OccupiedSlots = g.Count(s => s.State == StorageState.Occupied),
                    MaintenanceSlots = g.Count(s => s.State == StorageState.Maintenance),
                    PendingCleaningSlots = g.Count(s => s.State == StorageState.PendingCleaning),
                    Slots = g.Select(s =>
                    {
                        var hasCorpse = corpseDict.TryGetValue(s.Id, out var corpse);
                        return new StorageSlotDetailDto
                        {
                            StorageId = s.Id,
                            LocationCode = s.LocationCode,
                            State = s.State.ToString(),
                            CorpseId = hasCorpse ? corpse!.Id : null,
                            CorpseName = hasCorpse ? corpse!.FullName : null,
                            OccupiedSince = hasCorpse ? corpse!.ReceptionTime : null,
                            DaysOccupied = hasCorpse ? (int)(DateTime.Now - corpse!.ReceptionTime).TotalDays : null
                        };
                    })
                    .OrderBy(s => s.LocationCode)
                    .ToList()
                })
                .OrderBy(z => z.Zone)
                .ToList();

            // Warnings
            var warnings = new List<StorageWarningDto>();
            foreach (var zone in zoneDetails)
            {
                if (zone.UsagePercentage > 90)
                {
                    warnings.Add(new StorageWarningDto
                    {
                        Zone = zone.Zone,
                        UsagePercentage = zone.UsagePercentage,
                        WarningLevel = "High",
                        Message = $"Khu {zone.Zone} đã đầy {zone.UsagePercentage}% - Cần chú ý!"
                    });
                }
                else if (zone.UsagePercentage > 80)
                {
                    warnings.Add(new StorageWarningDto
                    {
                        Zone = zone.Zone,
                        UsagePercentage = zone.UsagePercentage,
                        WarningLevel = "Medium",
                        Message = $"Khu {zone.Zone} đã sử dụng {zone.UsagePercentage}%"
                    });
                }
            }

            // ✅ FIX: Load ALL corpse history data ONCE
            var allCorpseHistory = await _context.Corpses
                .Where(c => c.StorageId.HasValue && 
                           c.ReceptionTime.Date <= to.Date &&
                           (c.HandoverTime == null || c.HandoverTime.Value.Date >= from.Date))
                .Select(c => new 
                { 
                    c.ReceptionTime,
                    c.HandoverTime
                })
                .ToListAsync();

            // Usage history - Calculate client-side
            var usageHistory = new List<StorageUsageHistoryDto>();
            var totalDays = (int)(to.Date - from.Date).TotalDays + 1;
            
            // ✅ Limit to max 90 days to prevent performance issues
            if (totalDays > 90)
            {
                // Aggregate by week instead of day for long periods
                for (var weekStart = from.Date; weekStart <= to.Date; weekStart = weekStart.AddDays(7))
                {
                    var weekEnd = weekStart.AddDays(6);
                    if (weekEnd > to.Date) weekEnd = to.Date;

                    var midWeek = weekStart.AddDays(3); // Use middle of week for count
                    var dayOccupied = allCorpseHistory.Count(c => 
                        c.ReceptionTime.Date <= midWeek &&
                        (c.HandoverTime == null || c.HandoverTime.Value.Date > midWeek));

                    usageHistory.Add(new StorageUsageHistoryDto
                    {
                        Date = weekStart,
                        OccupiedCount = dayOccupied,
                        AvailableCount = totalSlots - dayOccupied,
                        UsagePercentage = totalSlots > 0 ? Math.Round((double)dayOccupied / totalSlots * 100, 1) : 0
                    });
                }
            }
            else
            {
                // Daily for periods <= 90 days
                for (var date = from.Date; date <= to.Date; date = date.AddDays(1))
                {
                    var dayOccupied = allCorpseHistory.Count(c => 
                        c.ReceptionTime.Date <= date &&
                        (c.HandoverTime == null || c.HandoverTime.Value.Date > date));

                    usageHistory.Add(new StorageUsageHistoryDto
                    {
                        Date = date,
                        OccupiedCount = dayOccupied,
                        AvailableCount = totalSlots - dayOccupied,
                        UsagePercentage = totalSlots > 0 ? Math.Round((double)dayOccupied / totalSlots * 100, 1) : 0
                    });
                }
            }

            var result = new StorageReportDto
            {
                FromDate = from,
                ToDate = to,
                TotalSlots = totalSlots,
                AvailableSlots = availableSlots,
                OccupiedSlots = occupiedSlots,
                MaintenanceSlots = maintenanceSlots,
                PendingCleaningSlots = pendingCleaningSlots,
                ZoneDetails = zoneDetails,
                Warnings = warnings,
                UsageHistory = usageHistory
            };

            return ServiceResult<StorageReportDto>.Ok(result);
        }
        catch (Exception ex)
        {
            return ServiceResult<StorageReportDto>.Fail($"Lỗi tạo báo cáo kho lạnh: {ex.Message}");
        }
    }

    #endregion

    #region Financial Report

    public async Task<ServiceResult<FinancialReportDto>> GetFinancialReportAsync(DateTime? fromDate, DateTime? toDate)
    {
        try
        {
            var from = fromDate ?? DateTime.Now.AddMonths(-1);
            var to = toDate ?? DateTime.Now;

            var (pricePerDay, _, _) = await GetSystemConfigAsync();

            // Lấy tất cả thi thể liên quan đến khoảng thời gian
            var corpses = await _context.Corpses
                .Include(c => c.Storage)
                .Where(c =>
                    (c.ReceptionTime >= from && c.ReceptionTime <= to) ||
                    (c.HandoverTime.HasValue && c.HandoverTime.Value >= from && c.HandoverTime.Value <= to) ||
                    (c.ReceptionTime <= to && (!c.HandoverTime.HasValue || c.HandoverTime.Value >= from)))
                .ToListAsync();

            var details = corpses.Select(c =>
            {
                var startDate = c.ReceptionTime > from ? c.ReceptionTime : from;
                var endDate = c.HandoverTime.HasValue && c.HandoverTime.Value <= to
                    ? c.HandoverTime.Value
                    : (to < DateTime.Now ? to : DateTime.Now);

                var daysInStorage = Math.Max(1, (int)(endDate - startDate).TotalDays);
                var totalCost = daysInStorage * pricePerDay;

                return new FinancialDetailDto
                {
                    CorpseId = c.Id,
                    FullName = c.FullName,
                    StorageLocation = c.Storage?.LocationCode ?? "N/A",
                    ReceptionTime = c.ReceptionTime,
                    HandoverTime = c.HandoverTime,
                    DaysInStorage = daysInStorage,
                    PricePerDay = pricePerDay,
                    TotalCost = totalCost,
                    Status = c.Status.ToString()
                };
            }).ToList();

            var totalRevenue = details.Sum(d => d.TotalCost);
            var paidAmount = details.Where(d => d.Status == "HandedOver").Sum(d => d.TotalCost);
            var unpaidAmount = totalRevenue - paidAmount;

            var result = new FinancialReportDto
            {
                FromDate = from,
                ToDate = to,
                TotalRevenue = totalRevenue,
                PaidAmount = paidAmount,
                UnpaidAmount = unpaidAmount,
                TotalCases = corpses.Count,
                AverageCostPerCase = corpses.Count > 0 ? totalRevenue / corpses.Count : 0,
                Details = details
            };

            return ServiceResult<FinancialReportDto>.Ok(result);
        }
        catch (Exception ex)
        {
            return ServiceResult<FinancialReportDto>.Fail($"Lỗi tạo báo cáo tài chính: {ex.Message}");
        }
    }

    #endregion

    #region Overdue Report

    public async Task<ServiceResult<OverdueReportDto>> GetOverdueReportAsync(int warningThresholdDays = 15)
    {
        try
        {
            var (_, _, criticalThresholdDays) = await GetSystemConfigAsync();
            var now = DateTime.Now;

            var overdueCorpses = await _context.Corpses
                .Include(c => c.Storage)
                .Where(c => c.Status != CorpseStatus.HandedOver)
                .ToListAsync();

            var overdueList = overdueCorpses
                .Select(c =>
                {
                    var daysInStorage = (int)(now - c.ReceptionTime).TotalDays;
                    var isCritical = daysInStorage > criticalThresholdDays;
                    var isWarning = daysInStorage > warningThresholdDays && !isCritical;

                    if (!isCritical && !isWarning)
                        return null;

                    var suggestedActions = new List<string>();
                    if (isCritical)
                    {
                        suggestedActions.Add("Liên hệ gia đình khẩn cấp");
                        suggestedActions.Add("Thông báo cơ quan chức năng");
                        suggestedActions.Add("Xem xét phương án xử lý");
                    }
                    else
                    {
                        suggestedActions.Add("Nhắc nhở gia đình");
                        suggestedActions.Add("Chuẩn bị giấy tờ bàn giao");
                    }

                    return new OverdueCorpseDto
                    {
                        CorpseId = c.Id,
                        FullName = c.FullName,
                        IdentityNumber = c.IdentityNumber ?? "N/A",
                        StorageLocation = c.Storage?.LocationCode ?? "N/A",
                        ReceptionTime = c.ReceptionTime,
                        DaysInStorage = daysInStorage,
                        SeverityLevel = isCritical ? "Critical" : "Warning",
                        FamilyContactName = c.RelativeName,
                        FamilyContactPhone = c.RelativePhone,
                        SuggestedActions = suggestedActions
                    };
                })
                .Where(c => c != null)
                .Cast<OverdueCorpseDto>()
                .OrderByDescending(c => c.DaysInStorage)
                .ToList();

            var result = new OverdueReportDto
            {
                ReportDate = now,
                WarningThresholdDays = warningThresholdDays,
                CriticalThresholdDays = criticalThresholdDays,
                TotalOverdueCount = overdueList.Count,
                CriticalCount = overdueList.Count(c => c.SeverityLevel == "Critical"),
                WarningCount = overdueList.Count(c => c.SeverityLevel == "Warning"),
                OverdueCorpses = overdueList
            };

            return ServiceResult<OverdueReportDto>.Ok(result);
        }
        catch (Exception ex)
        {
            return ServiceResult<OverdueReportDto>.Fail($"Lỗi tạo báo cáo quá hạn: {ex.Message}");
        }
    }

    #endregion

    #region Export Methods

    public async Task<ServiceResult<byte[]>> ExportSummaryToPdfAsync(DateTime? fromDate, DateTime? toDate)
    {
        var dataResult = await GetSummaryReportAsync(fromDate, toDate);
        if (!dataResult.Success || dataResult.Data == null)
            return ServiceResult<byte[]>.Fail(dataResult.Message);

        try
        {
            var pdfBytes = _pdfGenerator.GenerateSummaryReportPdf(dataResult.Data);
            return ServiceResult<byte[]>.Ok(pdfBytes);
        }
        catch (Exception ex)
        {
            return ServiceResult<byte[]>.Fail($"Lỗi tạo PDF: {ex.Message}");
        }
    }

    public async Task<ServiceResult<byte[]>> ExportSummaryToExcelAsync(DateTime? fromDate, DateTime? toDate)
    {
        var dataResult = await GetSummaryReportAsync(fromDate, toDate);
        if (!dataResult.Success || dataResult.Data == null)
            return ServiceResult<byte[]>.Fail(dataResult.Message);

        try
        {
            var excelBytes = _excelGenerator.GenerateSummaryReportExcel(dataResult.Data);
            return ServiceResult<byte[]>.Ok(excelBytes);
        }
        catch (Exception ex)
        {
            return ServiceResult<byte[]>.Fail($"Lỗi tạo Excel: {ex.Message}");
        }
    }

    public async Task<ServiceResult<byte[]>> ExportStorageToPdfAsync(DateTime? fromDate, DateTime? toDate)
    {
        var dataResult = await GetStorageReportAsync(fromDate, toDate);
        if (!dataResult.Success || dataResult.Data == null)
            return ServiceResult<byte[]>.Fail(dataResult.Message);

        try
        {
            var pdfBytes = _pdfGenerator.GenerateStorageReportPdf(dataResult.Data);
            return ServiceResult<byte[]>.Ok(pdfBytes);
        }
        catch (Exception ex)
        {
            return ServiceResult<byte[]>.Fail($"Lỗi tạo PDF: {ex.Message}");
        }
    }

    public async Task<ServiceResult<byte[]>> ExportStorageToExcelAsync(DateTime? fromDate, DateTime? toDate)
    {
        var dataResult = await GetStorageReportAsync(fromDate, toDate);
        if (!dataResult.Success || dataResult.Data == null)
            return ServiceResult<byte[]>.Fail(dataResult.Message);

        try
        {
            var excelBytes = _excelGenerator.GenerateStorageReportExcel(dataResult.Data);
            return ServiceResult<byte[]>.Ok(excelBytes);
        }
        catch (Exception ex)
        {
            return ServiceResult<byte[]>.Fail($"Lỗi tạo Excel: {ex.Message}");
        }
    }

    public async Task<ServiceResult<byte[]>> ExportFinancialToPdfAsync(DateTime? fromDate, DateTime? toDate)
    {
        var dataResult = await GetFinancialReportAsync(fromDate, toDate);
        if (!dataResult.Success || dataResult.Data == null)
            return ServiceResult<byte[]>.Fail(dataResult.Message);

        try
        {
            var pdfBytes = _pdfGenerator.GenerateFinancialReportPdf(dataResult.Data);
            return ServiceResult<byte[]>.Ok(pdfBytes);
        }
        catch (Exception ex)
        {
            return ServiceResult<byte[]>.Fail($"Lỗi tạo PDF: {ex.Message}");
        }
    }

    public async Task<ServiceResult<byte[]>> ExportFinancialToExcelAsync(DateTime? fromDate, DateTime? toDate)
    {
        var dataResult = await GetFinancialReportAsync(fromDate, toDate);
        if (!dataResult.Success || dataResult.Data == null)
            return ServiceResult<byte[]>.Fail(dataResult.Message);

        try
        {
            var excelBytes = _excelGenerator.GenerateFinancialReportExcel(dataResult.Data);
            return ServiceResult<byte[]>.Ok(excelBytes);
        }
        catch (Exception ex)
        {
            return ServiceResult<byte[]>.Fail($"Lỗi tạo Excel: {ex.Message}");
        }
    }

    public async Task<ServiceResult<byte[]>> ExportOverdueToPdfAsync(int warningThresholdDays = 15)
    {
        var dataResult = await GetOverdueReportAsync(warningThresholdDays);
        if (!dataResult.Success || dataResult.Data == null)
            return ServiceResult<byte[]>.Fail(dataResult.Message);

        try
        {
            var pdfBytes = _pdfGenerator.GenerateOverdueReportPdf(dataResult.Data);
            return ServiceResult<byte[]>.Ok(pdfBytes);
        }
        catch (Exception ex)
        {
            return ServiceResult<byte[]>.Fail($"Lỗi tạo PDF: {ex.Message}");
        }
    }

    public async Task<ServiceResult<byte[]>> ExportOverdueToExcelAsync(int warningThresholdDays = 15)
    {
        var dataResult = await GetOverdueReportAsync(warningThresholdDays);
        if (!dataResult.Success || dataResult.Data == null)
            return ServiceResult<byte[]>.Fail(dataResult.Message);

        try
        {
            var excelBytes = _excelGenerator.GenerateOverdueReportExcel(dataResult.Data);
            return ServiceResult<byte[]>.Ok(excelBytes);
        }
        catch (Exception ex)
        {
            return ServiceResult<byte[]>.Fail($"Lỗi tạo Excel: {ex.Message}");
        }
    }

    #endregion
}
