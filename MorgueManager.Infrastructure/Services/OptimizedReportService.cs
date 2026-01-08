using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using MorgueManager.Core.Common;
using MorgueManager.Core.DTOs;
using MorgueManager.Core.Interfaces.Services;
using MorgueManager.Infrastructure.Data;

namespace MorgueManager.Infrastructure.Services;

/// <summary>
/// Optimized Report Service với Caching & Performance monitoring
/// </summary>
public class OptimizedReportService
{
    private readonly MorgueDbContext _context;
    private readonly IMemoryCache _cache;
    private readonly IPerformanceMonitorService _perfMonitor;
    private readonly ILogger<OptimizedReportService> _logger;

    // Cache keys
    private const string CACHE_KEY_SUMMARY = "report_summary_{0}_{1}";
    private const string CACHE_KEY_PRICE = "system_config_price";
    private const string CACHE_KEY_WARNING_DAYS = "system_config_warning_days";

    // Cache durations
    private static readonly TimeSpan CacheDuration_Report = TimeSpan.FromMinutes(5);
    private static readonly TimeSpan CacheDuration_Config = TimeSpan.FromHours(1);

    public OptimizedReportService(
        MorgueDbContext context,
        IMemoryCache cache,
        IPerformanceMonitorService perfMonitor,
        ILogger<OptimizedReportService> logger)
    {
        _context = context;
        _cache = cache;
        _perfMonitor = perfMonitor;
        _logger = logger;
    }

    /// <summary>
    /// Get Summary Report với caching
    /// </summary>
    public async Task<ServiceResult<ReportSummaryDto>> GetSummaryReportOptimizedAsync(
        DateTime? fromDate, 
        DateTime? toDate)
    {
        using var measure = _perfMonitor.BeginMeasure("GetSummaryReport");

        try
        {
            var from = fromDate ?? DateTime.Now.AddMonths(-1);
            var to = toDate ?? DateTime.Now;

            // Check cache first
            var cacheKey = string.Format(CACHE_KEY_SUMMARY, from.ToString("yyyyMMdd"), to.ToString("yyyyMMdd"));
            
            if (_cache.TryGetValue<ReportSummaryDto>(cacheKey, out var cachedResult))
            {
                _logger.LogInformation("Report retrieved from cache: {CacheKey}", cacheKey);
                return ServiceResult<ReportSummaryDto>.Ok(cachedResult!);
            }

            // Get from database with optimized queries
            var result = await GenerateSummaryReportOptimizedAsync(from, to);

            // Cache the result
            _cache.Set(cacheKey, result, CacheDuration_Report);

            return ServiceResult<ReportSummaryDto>.Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating summary report");
            return ServiceResult<ReportSummaryDto>.Fail($"Lỗi: {ex.Message}");
        }
    }

    /// <summary>
    /// Generate report với query optimization
    /// </summary>
    private async Task<ReportSummaryDto> GenerateSummaryReportOptimizedAsync(
        DateTime from, 
        DateTime to)
    {
        // Parallel execution của các queries độc lập
        var priceTask = GetPricePerDayAsync();
        var warningTask = GetWarningThresholdAsync();
        var corpsesTask = GetCorpsesDataOptimizedAsync(from, to);
        var storageTask = GetStorageDataOptimizedAsync();
        var maintenanceTask = GetMaintenanceDataAsync(from, to);

        await Task.WhenAll(priceTask, warningTask, corpsesTask, storageTask, maintenanceTask);

        var pricePerDay = await priceTask;
        var warningDays = await warningTask;
        var corpses = await corpsesTask;
        var storageList = await storageTask;
        var maintenanceData = await maintenanceTask;

        // Calculate statistics
        var totalReceived = corpses.Count;
        var totalHandedOver = corpses.Count(c => c.IsHandedOver);
        var totalInStorage = corpses.Count(c => !c.IsHandedOver);

        var totalOverdue = corpses.Count(c => 
            !c.IsHandedOver && 
            (DateTime.Now - c.ReceptionTime).TotalDays > warningDays);

        // Daily stats (optimized grouping)
        var dailyStats = corpses
            .GroupBy(c => c.ReceptionTime.Date)
            .Select(g => new DailyStatDto
            {
                Date = g.Key,
                ReceivedCount = g.Count(),
                HandedOverCount = g.Count(c => c.IsHandedOver),
                Revenue = g.Where(c => !c.IsHandedOver)
                    .Sum(c => (int)(DateTime.Now - c.ReceptionTime).TotalDays) * pricePerDay
            })
            .OrderBy(d => d.Date)
            .ToList();

        // Zone stats from storage data
        var zoneStats = storageList
            .GroupBy(s => s.Zone)
            .Select(g => new ZoneReportDto
            {
                ZoneName = g.Key,
                TotalSlots = g.Count(),
                OccupiedSlots = g.Count(s => s.IsOccupied),
                AvailableSlots = g.Count(s => !s.IsOccupied && !s.IsInMaintenance),
                MaintenanceSlots = g.Count(s => s.IsInMaintenance)
            })
            .ToList();

        // Top causes (optimized)
        var topCauses = corpses
            .Where(c => !string.IsNullOrEmpty(c.CauseOfDeath))
            .GroupBy(c => c.CauseOfDeath)
            .Select(g => new CauseOfDeathStatDto
            {
                CauseOfDeath = g.Key ?? "Unknown",
                Count = g.Count(),
                Percentage = totalReceived > 0 ? Math.Round((double)g.Count() / totalReceived * 100, 1) : 0
            })
            .OrderByDescending(c => c.Count)
            .Take(10)
            .ToList();

        var totalStorageSlots = storageList.Count;
        var occupiedSlots = storageList.Count(s => s.IsOccupied);
        var availableSlots = storageList.Count(s => !s.IsOccupied && !s.IsInMaintenance);

        var totalStorageDays = corpses
            .Where(c => !c.IsHandedOver)
            .Sum(c => (int)(DateTime.Now - c.ReceptionTime).TotalDays);

        var totalRevenue = totalStorageDays * pricePerDay;
        var days = (int)(to - from).TotalDays + 1;
        var averageDailyRevenue = days > 0 ? totalRevenue / days : 0;

        return new ReportSummaryDto
        {
            FromDate = from,
            ToDate = to,
            TotalReceived = totalReceived,
            TotalHandedOver = totalHandedOver,
            TotalInStorage = totalInStorage,
            TotalOverdue = totalOverdue,
            TotalStorageSlots = totalStorageSlots,
            AvailableSlots = availableSlots,
            OccupiedSlots = occupiedSlots,
            TotalRevenue = totalRevenue,
            AverageDailyRevenue = averageDailyRevenue,
            PricePerDay = pricePerDay,
            TotalStorageDays = totalStorageDays,
            DailyStats = dailyStats,
            ZoneStats = zoneStats,
            TopCausesOfDeath = topCauses
        };
    }

    /// <summary>
    /// Optimized query - chỉ select fields cần thiết
    /// </summary>
    private async Task<List<CorpseDataDto>> GetCorpsesDataOptimizedAsync(DateTime from, DateTime to)
    {
        using var measure = _perfMonitor.BeginMeasure("GetCorpsesData");

        return await _context.Corpses
            .Where(c => c.ReceptionTime >= from && c.ReceptionTime <= to)
            .Select(c => new CorpseDataDto
            {
                Id = c.Id,
                ReceptionTime = c.ReceptionTime,
                IsHandedOver = c.HandoverTime.HasValue,
                CauseOfDeath = c.CauseOfDeath
            })
            .AsNoTracking() // No tracking for read-only queries
            .ToListAsync();
    }

    /// <summary>
    /// Optimized storage query
    /// </summary>
    private async Task<List<StorageDataDto>> GetStorageDataOptimizedAsync()
    {
        using var measure = _perfMonitor.BeginMeasure("GetStorageData");

        return await _context.Storages
            .Select(s => new StorageDataDto
            {
                Id = s.Id,
                Zone = s.Zone.ToString(),
                IsOccupied = s.State == Core.Enums.StorageState.Occupied,
                IsInMaintenance = s.State == Core.Enums.StorageState.Maintenance
            })
            .AsNoTracking()
            .ToListAsync();
    }

    /// <summary>
    /// Get price per day từ cache hoặc database
    /// </summary>
    private async Task<decimal> GetPricePerDayAsync()
    {
        var result = await _cache.GetOrCreateAsync(CACHE_KEY_PRICE, async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = CacheDuration_Config;

            var config = await _context.SystemConfigs
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Key == "PricePerDay");

            if (config?.Value != null && decimal.TryParse(config.Value, out var price))
            {
                return price;
            }

            return 500000m;
        });

        return result;
    }

    /// <summary>
    /// Get warning threshold từ cache hoặc database
    /// </summary>
    private async Task<int> GetWarningThresholdAsync()
    {
        var result = await _cache.GetOrCreateAsync(CACHE_KEY_WARNING_DAYS, async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = CacheDuration_Config;

            var config = await _context.SystemConfigs
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Key == "WarningThreshold");

            if (config?.Value != null && int.TryParse(config.Value, out var days))
            {
                return days;
            }

            return 30;
        });

        return result;
    }

    /// <summary>
    /// Get maintenance data
    /// </summary>
    private async Task<List<MaintenanceDataDto>> GetMaintenanceDataAsync(DateTime from, DateTime to)
    {
        return await _context.MaintenanceLogs
            .Where(m => m.StartDate >= from && m.StartDate <= to)
            .Select(m => new MaintenanceDataDto
            {
                Id = m.Id,
                IsCompleted = m.EndDate.HasValue
            })
            .AsNoTracking()
            .ToListAsync();
    }

    /// <summary>
    /// Clear cache cho một date range
    /// </summary>
    public void InvalidateCache(DateTime? fromDate, DateTime? toDate)
    {
        var from = fromDate ?? DateTime.Now.AddMonths(-1);
        var to = toDate ?? DateTime.Now;

        var cacheKey = string.Format(CACHE_KEY_SUMMARY, from.ToString("yyyyMMdd"), to.ToString("yyyyMMdd"));
        _cache.Remove(cacheKey);

        _logger.LogInformation("Cache invalidated: {CacheKey}", cacheKey);
    }
}

// DTOs for optimized queries
public class CorpseDataDto
{
    public int Id { get; set; }
    public DateTime ReceptionTime { get; set; }
    public bool IsHandedOver { get; set; }
    public string? CauseOfDeath { get; set; }
}

public class StorageDataDto
{
    public int Id { get; set; }
    public string Zone { get; set; } = "";
    public bool IsOccupied { get; set; }
    public bool IsInMaintenance { get; set; }
}

public class MaintenanceDataDto
{
    public int Id { get; set; }
    public bool IsCompleted { get; set; }
}
