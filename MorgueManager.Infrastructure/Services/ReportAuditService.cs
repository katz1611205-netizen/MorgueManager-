using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MorgueManager.Core.Entities;
using MorgueManager.Core.Interfaces.Services;
using MorgueManager.Infrastructure.Data;

namespace MorgueManager.Infrastructure.Services;

/// <summary>
/// Implementation của Report Audit Service
/// </summary>
public class ReportAuditService : IReportAuditService
{
    private readonly MorgueDbContext _context;
    private readonly ILogger<ReportAuditService> _logger;

    public ReportAuditService(
        MorgueDbContext context,
        ILogger<ReportAuditService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task LogReportViewAsync(
        string username, 
        string reportType, 
        DateTime fromDate, 
        DateTime toDate, 
        string? ipAddress = null)
    {
        try
        {
            var log = new ReportAuditLog
            {
                Username = username,
                Action = "ViewReport",
                ReportType = reportType,
                FromDate = fromDate,
                ToDate = toDate,
                IpAddress = ipAddress,
                Status = "Success",
                CreatedAt = DateTime.Now
            };

            _context.Set<ReportAuditLog>().Add(log);
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error logging report view for user {Username}", username);
        }
    }

    public async Task LogReportExportAsync(
        string username,
        string reportType,
        string exportFormat,
        DateTime fromDate,
        DateTime toDate,
        bool success,
        long? fileSizeBytes = null,
        int? durationMs = null,
        string? errorMessage = null,
        string? ipAddress = null)
    {
        try
        {
            var log = new ReportAuditLog
            {
                Username = username,
                Action = $"Export{exportFormat}",
                ReportType = reportType,
                ExportFormat = exportFormat,
                FromDate = fromDate,
                ToDate = toDate,
                Status = success ? "Success" : "Failed",
                ErrorMessage = errorMessage,
                FileSizeBytes = fileSizeBytes,
                DurationMs = durationMs,
                IpAddress = ipAddress,
                IsSensitive = true, // Export là hành động nhạy cảm
                CreatedAt = DateTime.Now
            };

            _context.Set<ReportAuditLog>().Add(log);
            await _context.SaveChangesAsync();

            if (success)
            {
                _logger.LogInformation(
                    "User {Username} exported {ReportType} as {Format}, Size: {Size} bytes, Duration: {Duration}ms",
                    username, reportType, exportFormat, fileSizeBytes, durationMs);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error logging report export for user {Username}", username);
        }
    }

    public async Task LogReportEmailAsync(
        string username,
        string reportType,
        string recipients,
        bool success,
        string? errorMessage = null,
        string? ipAddress = null)
    {
        try
        {
            var log = new ReportAuditLog
            {
                Username = username,
                Action = "SendEmail",
                ReportType = reportType,
                Status = success ? "Success" : "Failed",
                ErrorMessage = errorMessage,
                IpAddress = ipAddress,
                AdditionalData = $"{{\"recipients\":\"{recipients}\"}}",
                IsSensitive = true,
                CreatedAt = DateTime.Now
            };

            _context.Set<ReportAuditLog>().Add(log);
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error logging email send for user {Username}", username);
        }
    }

    public async Task LogScheduleActionAsync(
        string username,
        string action,
        int? scheduleId,
        string? scheduleName,
        bool success,
        string? errorMessage = null,
        string? ipAddress = null)
    {
        try
        {
            var log = new ReportAuditLog
            {
                Username = username,
                Action = $"Schedule_{action}",
                Status = success ? "Success" : "Failed",
                ErrorMessage = errorMessage,
                IpAddress = ipAddress,
                AdditionalData = $"{{\"scheduleId\":{scheduleId},\"scheduleName\":\"{scheduleName}\"}}",
                IsSensitive = true,
                CreatedAt = DateTime.Now
            };

            _context.Set<ReportAuditLog>().Add(log);
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error logging schedule action for user {Username}", username);
        }
    }

    public async Task LogSensitiveActionAsync(
        string username,
        string action,
        string details,
        string? ipAddress = null)
    {
        try
        {
            var log = new ReportAuditLog
            {
                Username = username,
                Action = action,
                Status = "Success",
                IpAddress = ipAddress,
                AdditionalData = details,
                IsSensitive = true,
                CreatedAt = DateTime.Now
            };

            _context.Set<ReportAuditLog>().Add(log);
            await _context.SaveChangesAsync();

            _logger.LogWarning("Sensitive action logged: {Action} by {Username}", action, username);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error logging sensitive action for user {Username}", username);
        }
    }

    public async Task<List<ReportAuditLog>> GetAuditLogsAsync(
        DateTime? fromDate = null,
        DateTime? toDate = null,
        string? username = null,
        string? action = null,
        string? status = null,
        int pageNumber = 1,
        int pageSize = 50)
    {
        var query = _context.Set<ReportAuditLog>().AsQueryable();

        if (fromDate.HasValue)
            query = query.Where(l => l.CreatedAt >= fromDate.Value);

        if (toDate.HasValue)
            query = query.Where(l => l.CreatedAt <= toDate.Value);

        if (!string.IsNullOrEmpty(username))
            query = query.Where(l => l.Username.Contains(username));

        if (!string.IsNullOrEmpty(action))
            query = query.Where(l => l.Action.Contains(action));

        if (!string.IsNullOrEmpty(status))
            query = query.Where(l => l.Status == status);

        return await query
            .OrderByDescending(l => l.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<AuditLogStatisticsDto> GetAuditStatisticsAsync(DateTime fromDate, DateTime toDate)
    {
        var logs = await _context.Set<ReportAuditLog>()
            .Where(l => l.CreatedAt >= fromDate && l.CreatedAt <= toDate)
            .ToListAsync();

        var stats = new AuditLogStatisticsDto
        {
            TotalActions = logs.Count,
            SuccessfulActions = logs.Count(l => l.Status == "Success"),
            FailedActions = logs.Count(l => l.Status == "Failed"),
            TotalExports = logs.Count(l => l.Action.StartsWith("Export")),
            PdfExports = logs.Count(l => l.ExportFormat == "PDF"),
            ExcelExports = logs.Count(l => l.ExportFormat == "Excel"),
            EmailsSent = logs.Count(l => l.Action == "SendEmail" && l.Status == "Success"),
            ActionsByType = logs.GroupBy(l => l.Action)
                .ToDictionary(g => g.Key, g => g.Count()),
            ActionsByUser = logs.GroupBy(l => l.Username)
                .ToDictionary(g => g.Key, g => g.Count()),
            MostActiveUsers = logs.GroupBy(l => l.Username)
                .OrderByDescending(g => g.Count())
                .Take(10)
                .Select(g => g.Key)
                .ToList(),
            AverageExportDurationMs = logs
                .Where(l => l.DurationMs.HasValue)
                .Average(l => l.DurationMs) ?? 0
        };

        return stats;
    }

    public async Task<int> CleanupOldLogsAsync(int retentionDays = 90)
    {
        var cutoffDate = DateTime.Now.AddDays(-retentionDays);

        var oldLogs = await _context.Set<ReportAuditLog>()
            .Where(l => l.CreatedAt < cutoffDate && !l.IsSensitive)
            .ToListAsync();

        if (oldLogs.Any())
        {
            _context.Set<ReportAuditLog>().RemoveRange(oldLogs);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Cleaned up {Count} old audit logs", oldLogs.Count);
        }

        return oldLogs.Count;
    }
}
