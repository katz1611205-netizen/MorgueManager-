using Hangfire;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MorgueManager.Core.Common;
using MorgueManager.Core.DTOs;
using MorgueManager.Core.Entities;
using MorgueManager.Core.Interfaces.Services;
using MorgueManager.Infrastructure.Data;

namespace MorgueManager.Infrastructure.Services;

/// <summary>
/// Scheduled Report Service Implementation - Phase 5
/// </summary>
public class ScheduledReportService : IScheduledReportService
{
    private readonly MorgueDbContext _context;
    private readonly IReportService _reportService;
    private readonly IEmailService _emailService;
    private readonly ICacheService _cacheService;
    private readonly IBackgroundJobClient _backgroundJobClient;
    private readonly ILogger<ScheduledReportService> _logger;

    public ScheduledReportService(
        MorgueDbContext context,
        IReportService reportService,
        IEmailService emailService,
        ICacheService cacheService,
        IBackgroundJobClient backgroundJobClient,
        ILogger<ScheduledReportService> logger)
    {
        _context = context;
        _reportService = reportService;
        _emailService = emailService;
        _cacheService = cacheService;
        _backgroundJobClient = backgroundJobClient;
        _logger = logger;
    }

    #region CRUD Operations

    public async Task<ServiceResult<List<ScheduledReportDto>>> GetAllScheduledReportsAsync(int userId)
    {
        try
        {
            var cacheKey = $"ScheduledReports_{userId}";
            var cached = _cacheService.Get<List<ScheduledReportDto>>(cacheKey);
            if (cached != null)
                return ServiceResult<List<ScheduledReportDto>>.Ok(cached);

            var schedules = await _context.Set<ScheduledReport>()
                .Where(s => s.CreatedByUserId == userId)
                .OrderByDescending(s => s.IsActive)
                .ThenBy(s => s.NextRunAt)
                .Select(s => new ScheduledReportDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    Description = s.Description,
                    TemplateId = s.TemplateId,
                    TemplateName = s.Template != null ? s.Template.Name : null,
                    ReportType = s.ReportType,
                    Frequency = s.Frequency,
                    EmailRecipients = s.EmailRecipients,
                    ExportFormat = s.ExportFormat,
                    IsActive = s.IsActive,
                    NextRunAt = s.NextRunAt,
                    LastRunAt = s.LastRunAt,
                    LastRunStatus = s.LastRunStatus,
                    SuccessCount = s.SuccessCount,
                    FailureCount = s.FailureCount,
                    CreatedAt = s.CreatedAt
                })
                .ToListAsync();

            _cacheService.Set(cacheKey, schedules, TimeSpan.FromMinutes(5));

            return ServiceResult<List<ScheduledReportDto>>.Ok(schedules);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting scheduled reports for user {UserId}", userId);
            return ServiceResult<List<ScheduledReportDto>>.Fail($"Lỗi: {ex.Message}");
        }
    }

    public async Task<ServiceResult<ScheduledReportDto>> GetScheduledReportByIdAsync(int id)
    {
        try
        {
            var schedule = await _context.Set<ScheduledReport>()
                .Where(s => s.Id == id)
                .Select(s => new ScheduledReportDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    Description = s.Description,
                    TemplateId = s.TemplateId,
                    TemplateName = s.Template != null ? s.Template.Name : null,
                    ReportType = s.ReportType,
                    Frequency = s.Frequency,
                    EmailRecipients = s.EmailRecipients,
                    ExportFormat = s.ExportFormat,
                    IsActive = s.IsActive,
                    NextRunAt = s.NextRunAt,
                    LastRunAt = s.LastRunAt,
                    LastRunStatus = s.LastRunStatus,
                    SuccessCount = s.SuccessCount,
                    FailureCount = s.FailureCount,
                    CreatedAt = s.CreatedAt
                })
                .FirstOrDefaultAsync();

            if (schedule == null)
                return ServiceResult<ScheduledReportDto>.Fail("Scheduled report không tồn tại");

            return ServiceResult<ScheduledReportDto>.Ok(schedule);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting scheduled report {Id}", id);
            return ServiceResult<ScheduledReportDto>.Fail($"Lỗi: {ex.Message}");
        }
    }

    public async Task<ServiceResult<ScheduledReportDto>> CreateScheduledReportAsync(
        CreateScheduledReportRequest request,
        int userId)
    {
        try
        {
            var schedule = new ScheduledReport
            {
                Name = request.Name,
                Description = request.Description,
                TemplateId = request.TemplateId,
                ReportType = request.ReportType,
                FiltersJson = request.FiltersJson,
                Frequency = request.Frequency,
                CronExpression = GetCronExpression(request.Frequency),
                EmailRecipients = request.EmailRecipients,
                ExportFormat = request.ExportFormat,
                IsActive = request.IsActive,
                CreatedByUserId = userId,
                SuccessCount = 0,
                FailureCount = 0,
                CreatedAt = DateTime.Now
            };

            // Calculate next run time
            schedule.NextRunAt = CalculateNextRunTime(request.Frequency);

            _context.Set<ScheduledReport>().Add(schedule);
            await _context.SaveChangesAsync();

            // Schedule Hangfire job if active
            if (schedule.IsActive && schedule.NextRunAt.HasValue)
            {
                ScheduleHangfireJob(schedule.Id, schedule.NextRunAt.Value);
            }

            // Clear cache
            _cacheService.Remove($"ScheduledReports_{userId}");

            var result = new ScheduledReportDto
            {
                Id = schedule.Id,
                Name = schedule.Name,
                Description = schedule.Description,
                ReportType = schedule.ReportType,
                Frequency = schedule.Frequency,
                EmailRecipients = schedule.EmailRecipients,
                ExportFormat = schedule.ExportFormat,
                IsActive = schedule.IsActive,
                NextRunAt = schedule.NextRunAt,
                CreatedAt = schedule.CreatedAt
            };

            _logger.LogInformation("Scheduled report created: {Name} by user {UserId}", schedule.Name, userId);

            return ServiceResult<ScheduledReportDto>.Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating scheduled report");
            return ServiceResult<ScheduledReportDto>.Fail($"Lỗi: {ex.Message}");
        }
    }

    public async Task<ServiceResult<ScheduledReportDto>> UpdateScheduledReportAsync(
        UpdateScheduledReportRequest request,
        int userId)
    {
        try
        {
            var schedule = await _context.Set<ScheduledReport>()
                .FirstOrDefaultAsync(s => s.Id == request.Id && s.CreatedByUserId == userId);

            if (schedule == null)
                return ServiceResult<ScheduledReportDto>.Fail("Scheduled report không tồn tại hoặc không có quyền chỉnh sửa");

            schedule.Name = request.Name;
            schedule.Description = request.Description;
            schedule.Frequency = request.Frequency;
            schedule.CronExpression = GetCronExpression(request.Frequency);
            schedule.EmailRecipients = request.EmailRecipients;
            schedule.ExportFormat = request.ExportFormat;
            schedule.IsActive = request.IsActive;
            schedule.UpdatedAt = DateTime.Now;

            // Recalculate next run time if frequency changed
            schedule.NextRunAt = CalculateNextRunTime(request.Frequency, schedule.LastRunAt);

            await _context.SaveChangesAsync();

            // Reschedule Hangfire job
            if (schedule.IsActive && schedule.NextRunAt.HasValue)
            {
                ScheduleHangfireJob(schedule.Id, schedule.NextRunAt.Value);
            }

            // Clear cache
            _cacheService.Remove($"ScheduledReports_{userId}");

            var result = new ScheduledReportDto
            {
                Id = schedule.Id,
                Name = schedule.Name,
                Description = schedule.Description,
                ReportType = schedule.ReportType,
                Frequency = schedule.Frequency,
                EmailRecipients = schedule.EmailRecipients,
                ExportFormat = schedule.ExportFormat,
                IsActive = schedule.IsActive,
                NextRunAt = schedule.NextRunAt,
                CreatedAt = schedule.CreatedAt
            };

            return ServiceResult<ScheduledReportDto>.Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating scheduled report {Id}", request.Id);
            return ServiceResult<ScheduledReportDto>.Fail($"Lỗi: {ex.Message}");
        }
    }

    public async Task<ServiceResult<bool>> DeleteScheduledReportAsync(int id, int userId)
    {
        try
        {
            var schedule = await _context.Set<ScheduledReport>()
                .FirstOrDefaultAsync(s => s.Id == id && s.CreatedByUserId == userId);

            if (schedule == null)
                return ServiceResult<bool>.Fail("Scheduled report không tồn tại hoặc không có quyền xóa");

            _context.Set<ScheduledReport>().Remove(schedule);
            await _context.SaveChangesAsync();

            // Clear cache
            _cacheService.Remove($"ScheduledReports_{userId}");

            _logger.LogInformation("Scheduled report deleted: {Id} by user {UserId}", id, userId);

            return ServiceResult<bool>.Ok(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting scheduled report {Id}", id);
            return ServiceResult<bool>.Fail($"Lỗi: {ex.Message}");
        }
    }

    public async Task<ServiceResult<bool>> ToggleScheduledReportAsync(int id, int userId)
    {
        try
        {
            var schedule = await _context.Set<ScheduledReport>()
                .FirstOrDefaultAsync(s => s.Id == id && s.CreatedByUserId == userId);

            if (schedule == null)
                return ServiceResult<bool>.Fail("Scheduled report không tồn tại");

            schedule.IsActive = !schedule.IsActive;
            schedule.UpdatedAt = DateTime.Now;

            if (schedule.IsActive)
            {
                // Recalculate next run and schedule job
                schedule.NextRunAt = CalculateNextRunTime(schedule.Frequency, schedule.LastRunAt);
                if (schedule.NextRunAt.HasValue)
                {
                    ScheduleHangfireJob(schedule.Id, schedule.NextRunAt.Value);
                }
            }

            await _context.SaveChangesAsync();

            // Clear cache
            _cacheService.Remove($"ScheduledReports_{userId}");

            return ServiceResult<bool>.Ok(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error toggling scheduled report {Id}", id);
            return ServiceResult<bool>.Fail($"Lỗi: {ex.Message}");
        }
    }

    #endregion

    #region Execution

    public async Task<ServiceResult<bool>> RunScheduledReportNowAsync(int id)
    {
        try
        {
            // Enqueue immediate execution
            _backgroundJobClient.Enqueue(() => ExecuteScheduledReportAsync(id));

            return ServiceResult<bool>.Ok(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error running scheduled report {Id} now", id);
            return ServiceResult<bool>.Fail($"Lỗi: {ex.Message}");
        }
    }

    public async Task ExecuteScheduledReportAsync(int scheduledReportId)
    {
        var startTime = DateTime.Now;
        ScheduledReport? schedule = null;

        try
        {
            schedule = await _context.Set<ScheduledReport>().FindAsync(scheduledReportId);
            if (schedule == null)
            {
                _logger.LogWarning("Scheduled report {Id} not found", scheduledReportId);
                return;
            }

            _logger.LogInformation("Executing scheduled report: {Name} (ID: {Id})", schedule.Name, schedule.Id);

            // Calculate date range
            var (fromDate, toDate) = CalculateDateRangeForReport(schedule.Frequency);

            // Generate report
            ServiceResult<byte[]> reportResult;

            switch (schedule.ReportType.ToLower())
            {
                case "summary":
                    reportResult = schedule.ExportFormat == "pdf"
                        ? await _reportService.ExportSummaryToPdfAsync(fromDate, toDate)
                        : await _reportService.ExportSummaryToExcelAsync(fromDate, toDate);
                    break;

                case "storage":
                    reportResult = schedule.ExportFormat == "pdf"
                        ? await _reportService.ExportStorageToPdfAsync(fromDate, toDate)
                        : await _reportService.ExportStorageToExcelAsync(fromDate, toDate);
                    break;

                case "financial":
                    reportResult = schedule.ExportFormat == "pdf"
                        ? await _reportService.ExportFinancialToPdfAsync(fromDate, toDate)
                        : await _reportService.ExportFinancialToExcelAsync(fromDate, toDate);
                    break;

                case "overdue":
                    reportResult = schedule.ExportFormat == "pdf"
                        ? await _reportService.ExportOverdueToPdfAsync()
                        : await _reportService.ExportOverdueToExcelAsync();
                    break;

                default:
                    throw new InvalidOperationException($"Unsupported report type: {schedule.ReportType}");
            }

            if (!reportResult.Success || reportResult.Data == null)
            {
                throw new Exception(reportResult.Message);
            }

            // Send email
            var recipients = schedule.EmailRecipients.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(r => r.Trim())
                .ToList();

            var emailResult = await _emailService.SendScheduledReportEmailAsync(
                schedule.ReportType,
                fromDate,
                toDate,
                schedule.ExportFormat,
                recipients);

            if (!emailResult.Success)
            {
                throw new Exception($"Email sending failed: {emailResult.Message}");
            }

            // Update success
            schedule.LastRunAt = DateTime.Now;
            schedule.LastRunStatus = "Success";
            schedule.LastRunError = null;
            schedule.SuccessCount++;
            schedule.NextRunAt = CalculateNextRunTime(schedule.Frequency, schedule.LastRunAt);

            // Log to history
            await LogReportHistoryAsync(schedule, reportResult.Data.Length, "Success", (int)(DateTime.Now - startTime).TotalMilliseconds);

            _logger.LogInformation("Scheduled report executed successfully: {Name}", schedule.Name);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing scheduled report {Id}", scheduledReportId);

            if (schedule != null)
            {
                schedule.LastRunAt = DateTime.Now;
                schedule.LastRunStatus = "Failed";
                schedule.LastRunError = ex.Message;
                schedule.FailureCount++;
                schedule.NextRunAt = CalculateNextRunTime(schedule.Frequency, schedule.LastRunAt);

                await LogReportHistoryAsync(schedule, 0, "Failed", (int)(DateTime.Now - startTime).TotalMilliseconds, ex.Message);
            }
        }
        finally
        {
            if (schedule != null)
            {
                await _context.SaveChangesAsync();

                // Clear cache
                _cacheService.Remove($"ScheduledReports_{schedule.CreatedByUserId}");

                // Schedule next run if active
                if (schedule.IsActive && schedule.NextRunAt.HasValue)
                {
                    ScheduleHangfireJob(schedule.Id, schedule.NextRunAt.Value);
                }
            }
        }
    }

    public DateTime? CalculateNextRunTime(string frequency, DateTime? lastRunAt = null)
    {
        var baseTime = lastRunAt ?? DateTime.Now;

        return frequency.ToLower() switch
        {
            "daily" => baseTime.Date.AddDays(1).AddHours(1), // 1 AM next day
            "weekly" => GetNextMonday(baseTime).AddHours(1), // Monday 1 AM
            "monthly" => new DateTime(baseTime.Year, baseTime.Month, 1).AddMonths(1).AddHours(1), // 1st of next month 1 AM
            _ => null
        };
    }

    #endregion

    #region History

    public async Task<ServiceResult<MorgueManager.Core.DTOs.PagedResult<ReportHistoryDto>>> GetExecutionHistoryAsync(
        int scheduledReportId,
        int pageNumber = 1,
        int pageSize = 20)
    {
        try
        {
            var query = _context.Set<ReportHistory>()
                .Where(h => h.ScheduledReportId == scheduledReportId)
                .OrderByDescending(h => h.CreatedAt);

            var totalCount = await query.CountAsync();
            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(h => new ReportHistoryDto
                {
                    Id = h.Id,
                    Name = h.Name,
                    ReportType = h.ReportType,
                    Format = h.Format,
                    FilePath = h.FilePath,
                    FileSize = h.FileSize,
                    FromDate = h.FromDate,
                    ToDate = h.ToDate,
                    Status = h.Status,
                    ErrorMessage = h.ErrorMessage,
                    GenerationTimeMs = h.GenerationTimeMs,
                    EmailSent = h.EmailSent,
                    CreatedAt = h.CreatedAt
                })
                .ToListAsync();

            var result = new MorgueManager.Core.DTOs.PagedResult<ReportHistoryDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };

            return ServiceResult<MorgueManager.Core.DTOs.PagedResult<ReportHistoryDto>>.Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting execution history for scheduled report {Id}", scheduledReportId);
            return ServiceResult<PagedResult<ReportHistoryDto>>.Fail($"Lỗi: {ex.Message}");
        }
    }

    #endregion

    #region Helper Methods

    private string GetCronExpression(string frequency)
    {
        return frequency.ToLower() switch
        {
            "daily" => "0 1 * * *",      // Daily at 1 AM
            "weekly" => "0 1 * * 1",     // Monday at 1 AM
            "monthly" => "0 1 1 * *",    // 1st of month at 1 AM
            _ => "0 1 * * *"             // Default: Daily
        };
    }

    private (DateTime FromDate, DateTime ToDate) CalculateDateRangeForReport(string frequency)
    {
        var today = DateTime.Today;

        return frequency.ToLower() switch
        {
            "daily" => (today.AddDays(-1), today.AddDays(-1)),    // Yesterday
            "weekly" => (today.AddDays(-7), today.AddDays(-1)),   // Last 7 days
            "monthly" => (new DateTime(today.Year, today.Month, 1).AddMonths(-1), new DateTime(today.Year, today.Month, 1).AddDays(-1)), // Last month
            _ => (today.AddDays(-1), today)
        };
    }

    private DateTime GetNextMonday(DateTime from)
    {
        var daysUntilMonday = ((int)DayOfWeek.Monday - (int)from.DayOfWeek + 7) % 7;
        if (daysUntilMonday == 0) daysUntilMonday = 7; // If today is Monday, next Monday
        return from.Date.AddDays(daysUntilMonday);
    }

    private void ScheduleHangfireJob(int scheduledReportId, DateTime runAt)
    {
        _backgroundJobClient.Schedule(
            () => ExecuteScheduledReportAsync(scheduledReportId),
            runAt);

        _logger.LogInformation("Hangfire job scheduled for report {Id} at {RunAt}", scheduledReportId, runAt);
    }

    private async Task LogReportHistoryAsync(
        ScheduledReport schedule,
        long fileSize,
        string status,
        int generationTimeMs,
        string? errorMessage = null)
    {
        var history = new ReportHistory
        {
            Name = $"{schedule.Name} - Auto",
            ReportType = schedule.ReportType,
            Format = schedule.ExportFormat,
            FileSize = fileSize,
            Status = status,
            ErrorMessage = errorMessage,
            GenerationTimeMs = generationTimeMs,
            CreatedByUserId = schedule.CreatedByUserId,
            ScheduledReportId = schedule.Id,
            EmailSent = status == "Success",
            EmailRecipients = schedule.EmailRecipients,
            CreatedAt = DateTime.Now,
            ExpiresAt = DateTime.Now.AddDays(30)
        };

        _context.Set<ReportHistory>().Add(history);
        await _context.SaveChangesAsync();
    }

    #endregion
}
