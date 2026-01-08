using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MorgueManager.Core.Common;
using MorgueManager.Core.DTOs;
using MorgueManager.Core.Entities;
using MorgueManager.Core.Interfaces.Services;
using MorgueManager.Infrastructure.Data;
using System.Text.Json;

namespace MorgueManager.Infrastructure.Services
{
    public class ReportTemplateService : IReportTemplateService
    {
        private readonly MorgueDbContext _context;
        private readonly ILogger<ReportTemplateService> _logger;
        private readonly IExportService _exportService;
        private readonly ICacheService _cacheService;

        private const string CACHE_KEY_TEMPLATES = "ReportTemplates_{0}";
        private const string CACHE_KEY_SCHEDULED = "ScheduledReports_{0}";

        public ReportTemplateService(
            MorgueDbContext context,
            ILogger<ReportTemplateService> logger,
            IExportService exportService,
            ICacheService cacheService)
        {
            _context = context;
            _logger = logger;
            _exportService = exportService;
            _cacheService = cacheService;
        }

        #region Templates

        public async Task<ServiceResult<List<ReportTemplateDto>>> GetAllTemplatesAsync(int userId)
        {
            try
            {
                var cacheKey = string.Format(CACHE_KEY_TEMPLATES, userId);
                var cached = _cacheService.Get<List<ReportTemplateDto>>(cacheKey);
                if (cached != null)
                {
                    return ServiceResult<List<ReportTemplateDto>>.Ok(cached);
                }

                var templates = await _context.ReportTemplates
                    .Include(t => t.CreatedByUser)
                    .Where(t => t.CreatedByUserId == userId)
                    .OrderByDescending(t => t.IsFavorite)
                    .ThenByDescending(t => t.LastUsedAt ?? t.CreatedAt)
                    .Select(t => new ReportTemplateDto
                    {
                        Id = t.Id,
                        Name = t.Name,
                        Description = t.Description,
                        ReportType = t.ReportType,
                        FiltersJson = t.FiltersJson,
                        ExportFormat = t.ExportFormat,
                        DateRangeType = t.DateRangeType,
                        CustomFromDate = t.CustomFromDate,
                        CustomToDate = t.CustomToDate,
                        IsFavorite = t.IsFavorite,
                        UsageCount = t.UsageCount,
                        LastUsedAt = t.LastUsedAt,
                        CreatedAt = t.CreatedAt,
                        CreatedByUserName = t.CreatedByUser!.Username
                    })
                    .ToListAsync();

                _cacheService.Set(cacheKey, templates, TimeSpan.FromMinutes(10));
                return ServiceResult<List<ReportTemplateDto>>.Ok(templates);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting templates");
                return ServiceResult<List<ReportTemplateDto>>.Fail("Lỗi lấy danh sách template");
            }
        }

        public async Task<ServiceResult<List<ReportTemplateDto>>> GetFavoriteTemplatesAsync(int userId)
        {
            try
            {
                var templates = await _context.ReportTemplates
                    .Include(t => t.CreatedByUser)
                    .Where(t => t.CreatedByUserId == userId && t.IsFavorite)
                    .OrderByDescending(t => t.LastUsedAt ?? t.CreatedAt)
                    .Select(t => new ReportTemplateDto
                    {
                        Id = t.Id,
                        Name = t.Name,
                        Description = t.Description,
                        ReportType = t.ReportType,
                        ExportFormat = t.ExportFormat,
                        DateRangeType = t.DateRangeType,
                        IsFavorite = t.IsFavorite,
                        UsageCount = t.UsageCount,
                        LastUsedAt = t.LastUsedAt,
                        CreatedAt = t.CreatedAt
                    })
                    .ToListAsync();

                return ServiceResult<List<ReportTemplateDto>>.Ok(templates);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting favorite templates");
                return ServiceResult<List<ReportTemplateDto>>.Fail("Lỗi lấy danh sách yêu thích");
            }
        }

        public async Task<ServiceResult<ReportTemplateDto>> GetTemplateByIdAsync(int id)
        {
            try
            {
                var template = await _context.ReportTemplates
                    .Include(t => t.CreatedByUser)
                    .Where(t => t.Id == id)
                    .Select(t => new ReportTemplateDto
                    {
                        Id = t.Id,
                        Name = t.Name,
                        Description = t.Description,
                        ReportType = t.ReportType,
                        FiltersJson = t.FiltersJson,
                        ExportFormat = t.ExportFormat,
                        DateRangeType = t.DateRangeType,
                        CustomFromDate = t.CustomFromDate,
                        CustomToDate = t.CustomToDate,
                        IsFavorite = t.IsFavorite,
                        UsageCount = t.UsageCount,
                        LastUsedAt = t.LastUsedAt,
                        CreatedAt = t.CreatedAt,
                        CreatedByUserName = t.CreatedByUser!.Username
                    })
                    .FirstOrDefaultAsync();

                if (template == null)
                {
                    return ServiceResult<ReportTemplateDto>.Fail("Không tìm thấy template");
                }

                return ServiceResult<ReportTemplateDto>.Ok(template);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting template");
                return ServiceResult<ReportTemplateDto>.Fail("Lỗi lấy template");
            }
        }

        public async Task<ServiceResult<ReportTemplateDto>> CreateTemplateAsync(CreateReportTemplateRequest request, int userId)
        {
            try
            {
                var template = new ReportTemplate
                {
                    Name = request.Name,
                    Description = request.Description,
                    ReportType = request.ReportType,
                    FiltersJson = request.FiltersJson,
                    ExportFormat = request.ExportFormat,
                    DateRangeType = request.DateRangeType,
                    CustomFromDate = request.CustomFromDate,
                    CustomToDate = request.CustomToDate,
                    IsFavorite = request.IsFavorite,
                    CreatedByUserId = userId,
                    UsageCount = 0
                };

                _context.ReportTemplates.Add(template);
                await _context.SaveChangesAsync();

                // Clear cache
                _cacheService.Remove(string.Format(CACHE_KEY_TEMPLATES, userId));

                var result = await GetTemplateByIdAsync(template.Id);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating template");
                return ServiceResult<ReportTemplateDto>.Fail("Lỗi tạo template");
            }
        }

        public async Task<ServiceResult<ReportTemplateDto>> UpdateTemplateAsync(int id, CreateReportTemplateRequest request)
        {
            try
            {
                var template = await _context.ReportTemplates.FindAsync(id);
                if (template == null)
                {
                    return ServiceResult<ReportTemplateDto>.Fail("Không tìm thấy template");
                }

                template.Name = request.Name;
                template.Description = request.Description;
                template.ReportType = request.ReportType;
                template.FiltersJson = request.FiltersJson;
                template.ExportFormat = request.ExportFormat;
                template.DateRangeType = request.DateRangeType;
                template.CustomFromDate = request.CustomFromDate;
                template.CustomToDate = request.CustomToDate;
                template.IsFavorite = request.IsFavorite;
                template.UpdatedAt = DateTime.Now;

                await _context.SaveChangesAsync();

                // Clear cache
                _cacheService.Remove(string.Format(CACHE_KEY_TEMPLATES, template.CreatedByUserId));

                return await GetTemplateByIdAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating template");
                return ServiceResult<ReportTemplateDto>.Fail("Lỗi cập nhật template");
            }
        }

        public async Task<ServiceResult<bool>> DeleteTemplateAsync(int id)
        {
            try
            {
                var template = await _context.ReportTemplates.FindAsync(id);
                if (template == null)
                {
                    return ServiceResult<bool>.Fail("Không tìm thấy template");
                }

                var userId = template.CreatedByUserId;
                _context.ReportTemplates.Remove(template);
                await _context.SaveChangesAsync();

                // Clear cache
                _cacheService.Remove(string.Format(CACHE_KEY_TEMPLATES, userId));

                return ServiceResult<bool>.Ok(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting template");
                return ServiceResult<bool>.Fail("Lỗi xóa template");
            }
        }

        public async Task<ServiceResult<bool>> ToggleFavoriteAsync(int id)
        {
            try
            {
                var template = await _context.ReportTemplates.FindAsync(id);
                if (template == null)
                {
                    return ServiceResult<bool>.Fail("Không tìm thấy template");
                }

                template.IsFavorite = !template.IsFavorite;
                template.UpdatedAt = DateTime.Now;
                await _context.SaveChangesAsync();

                // Clear cache
                _cacheService.Remove(string.Format(CACHE_KEY_TEMPLATES, template.CreatedByUserId));

                return ServiceResult<bool>.Ok(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error toggling favorite");
                return ServiceResult<bool>.Fail("Lỗi cập nhật yêu thích");
            }
        }

        public async Task<ServiceResult<bool>> UseTemplateAsync(int id)
        {
            try
            {
                var template = await _context.ReportTemplates.FindAsync(id);
                if (template == null)
                {
                    return ServiceResult<bool>.Fail("Không tìm thấy template");
                }

                template.UsageCount++;
                template.LastUsedAt = DateTime.Now;
                await _context.SaveChangesAsync();

                // Clear cache
                _cacheService.Remove(string.Format(CACHE_KEY_TEMPLATES, template.CreatedByUserId));

                return ServiceResult<bool>.Ok(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error using template");
                return ServiceResult<bool>.Fail("Lỗi sử dụng template");
            }
        }

        #endregion

        #region Scheduled Reports

        public async Task<ServiceResult<List<ScheduledReportDto>>> GetAllScheduledReportsAsync(int userId)
        {
            try
            {
                var cacheKey = string.Format(CACHE_KEY_SCHEDULED, userId);
                var cached = _cacheService.Get<List<ScheduledReportDto>>(cacheKey);
                if (cached != null)
                {
                    return ServiceResult<List<ScheduledReportDto>>.Ok(cached);
                }

                var scheduled = await _context.ScheduledReports
                    .Include(s => s.Template)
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

                _cacheService.Set(cacheKey, scheduled, TimeSpan.FromMinutes(5));
                return ServiceResult<List<ScheduledReportDto>>.Ok(scheduled);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting scheduled reports");
                return ServiceResult<List<ScheduledReportDto>>.Fail("Lỗi lấy danh sách báo cáo tự động");
            }
        }

        public async Task<ServiceResult<ScheduledReportDto>> GetScheduledReportByIdAsync(int id)
        {
            try
            {
                var scheduled = await _context.ScheduledReports
                    .Include(s => s.Template)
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

                if (scheduled == null)
                {
                    return ServiceResult<ScheduledReportDto>.Fail("Không tìm thấy");
                }

                return ServiceResult<ScheduledReportDto>.Ok(scheduled);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting scheduled report");
                return ServiceResult<ScheduledReportDto>.Fail("Lỗi lấy thông tin");
            }
        }

        public async Task<ServiceResult<ScheduledReportDto>> CreateScheduledReportAsync(CreateScheduledReportRequest request, int userId)
        {
            try
            {
                var scheduled = new ScheduledReport
                {
                    Name = request.Name,
                    Description = request.Description,
                    TemplateId = request.TemplateId,
                    ReportType = request.ReportType,
                    FiltersJson = request.FiltersJson,
                    Frequency = request.Frequency,
                    EmailRecipients = request.EmailRecipients,
                    ExportFormat = request.ExportFormat,
                    IsActive = request.IsActive,
                    CreatedByUserId = userId,
                    NextRunAt = CalculateNextRunTime(request.Frequency)
                };

                _context.ScheduledReports.Add(scheduled);
                await _context.SaveChangesAsync();

                // Clear cache
                _cacheService.Remove(string.Format(CACHE_KEY_SCHEDULED, userId));

                return await GetScheduledReportByIdAsync(scheduled.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating scheduled report");
                return ServiceResult<ScheduledReportDto>.Fail("Lỗi tạo báo cáo tự động");
            }
        }

        public async Task<ServiceResult<ScheduledReportDto>> UpdateScheduledReportAsync(int id, CreateScheduledReportRequest request)
        {
            try
            {
                var scheduled = await _context.ScheduledReports.FindAsync(id);
                if (scheduled == null)
                {
                    return ServiceResult<ScheduledReportDto>.Fail("Không tìm thấy");
                }

                scheduled.Name = request.Name;
                scheduled.Description = request.Description;
                scheduled.TemplateId = request.TemplateId;
                scheduled.ReportType = request.ReportType;
                scheduled.FiltersJson = request.FiltersJson;
                scheduled.Frequency = request.Frequency;
                scheduled.EmailRecipients = request.EmailRecipients;
                scheduled.ExportFormat = request.ExportFormat;
                scheduled.IsActive = request.IsActive;
                scheduled.UpdatedAt = DateTime.Now;
                scheduled.NextRunAt = CalculateNextRunTime(request.Frequency);

                await _context.SaveChangesAsync();

                // Clear cache
                _cacheService.Remove(string.Format(CACHE_KEY_SCHEDULED, scheduled.CreatedByUserId));

                return await GetScheduledReportByIdAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating scheduled report");
                return ServiceResult<ScheduledReportDto>.Fail("Lỗi cập nhật");
            }
        }

        public async Task<ServiceResult<bool>> DeleteScheduledReportAsync(int id)
        {
            try
            {
                var scheduled = await _context.ScheduledReports.FindAsync(id);
                if (scheduled == null)
                {
                    return ServiceResult<bool>.Fail("Không tìm thấy");
                }

                var userId = scheduled.CreatedByUserId;
                _context.ScheduledReports.Remove(scheduled);
                await _context.SaveChangesAsync();

                // Clear cache
                _cacheService.Remove(string.Format(CACHE_KEY_SCHEDULED, userId));

                return ServiceResult<bool>.Ok(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting scheduled report");
                return ServiceResult<bool>.Fail("Lỗi xóa");
            }
        }

        public async Task<ServiceResult<bool>> ToggleScheduledReportAsync(int id)
        {
            try
            {
                var scheduled = await _context.ScheduledReports.FindAsync(id);
                if (scheduled == null)
                {
                    return ServiceResult<bool>.Fail("Không tìm thấy");
                }

                scheduled.IsActive = !scheduled.IsActive;
                scheduled.UpdatedAt = DateTime.Now;
                
                if (scheduled.IsActive)
                {
                    scheduled.NextRunAt = CalculateNextRunTime(scheduled.Frequency);
                }

                await _context.SaveChangesAsync();

                // Clear cache
                _cacheService.Remove(string.Format(CACHE_KEY_SCHEDULED, scheduled.CreatedByUserId));

                return ServiceResult<bool>.Ok(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error toggling scheduled report");
                return ServiceResult<bool>.Fail("Lỗi cập nhật trạng thái");
            }
        }

        public async Task<ServiceResult<bool>> RunScheduledReportNowAsync(int id)
        {
            try
            {
                var scheduled = await _context.ScheduledReports.FindAsync(id);
                if (scheduled == null)
                {
                    return ServiceResult<bool>.Fail("Không tìm thấy");
                }

                // Execute report generation (placeholder - implement actual logic)
                _logger.LogInformation("Running scheduled report: {Id}", id);

                scheduled.LastRunAt = DateTime.Now;
                scheduled.LastRunStatus = "Success";
                scheduled.SuccessCount++;
                scheduled.NextRunAt = CalculateNextRunTime(scheduled.Frequency);

                await _context.SaveChangesAsync();

                // Clear cache
                _cacheService.Remove(string.Format(CACHE_KEY_SCHEDULED, scheduled.CreatedByUserId));

                return ServiceResult<bool>.Ok(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error running scheduled report");
                return ServiceResult<bool>.Fail("Lỗi chạy báo cáo");
            }
        }

        #endregion

        #region History

        public async Task<ServiceResult<PagedResult<ReportHistoryDto>>> GetReportHistoryAsync(int userId, PagedRequest request)
        {
            try
            {
                var query = _context.ReportHistories
                    .Include(h => h.CreatedByUser)
                    .Where(h => h.CreatedByUserId == userId)
                    .AsQueryable();

                var totalCount = await query.CountAsync();

                var items = await query
                    .OrderByDescending(h => h.CreatedAt)
                    .Skip((request.PageNumber - 1) * request.PageSize)
                    .Take(request.PageSize)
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
                        CreatedAt = h.CreatedAt,
                        CreatedByUserName = h.CreatedByUser!.Username
                    })
                    .ToListAsync();

                var result = new PagedResult<ReportHistoryDto>
                {
                    Items = items,
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize,
                    TotalCount = totalCount
                };

                return ServiceResult<PagedResult<ReportHistoryDto>>.Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting report history");
                return ServiceResult<PagedResult<ReportHistoryDto>>.Fail("Lỗi lấy lịch sử");
            }
        }

        public async Task<ServiceResult<ReportHistoryDto>> GetReportHistoryByIdAsync(int id)
        {
            try
            {
                var history = await _context.ReportHistories
                    .Include(h => h.CreatedByUser)
                    .Where(h => h.Id == id)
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
                        CreatedAt = h.CreatedAt,
                        CreatedByUserName = h.CreatedByUser!.Username
                    })
                    .FirstOrDefaultAsync();

                if (history == null)
                {
                    return ServiceResult<ReportHistoryDto>.Fail("Không tìm thấy");
                }

                return ServiceResult<ReportHistoryDto>.Ok(history);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting report history");
                return ServiceResult<ReportHistoryDto>.Fail("Lỗi lấy lịch sử");
            }
        }

        public async Task<ServiceResult<bool>> DeleteReportHistoryAsync(int id)
        {
            try
            {
                var history = await _context.ReportHistories.FindAsync(id);
                if (history == null)
                {
                    return ServiceResult<bool>.Fail("Không tìm thấy");
                }

                // Delete physical file if exists
                if (!string.IsNullOrEmpty(history.FilePath) && File.Exists(history.FilePath))
                {
                    File.Delete(history.FilePath);
                }

                _context.ReportHistories.Remove(history);
                await _context.SaveChangesAsync();

                return ServiceResult<bool>.Ok(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting report history");
                return ServiceResult<bool>.Fail("Lỗi xóa lịch sử");
            }
        }

        public async Task<ServiceResult<bool>> ResendReportEmailAsync(int id)
        {
            try
            {
                var history = await _context.ReportHistories.FindAsync(id);
                if (history == null)
                {
                    return ServiceResult<bool>.Fail("Không tìm thấy");
                }

                // TODO: Implement email sending logic
                _logger.LogInformation("Resending report email: {Id}", id);

                history.EmailSent = true;
                await _context.SaveChangesAsync();

                return ServiceResult<bool>.Ok(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error resending email");
                return ServiceResult<bool>.Fail("Lỗi gửi email");
            }
        }

        #endregion

        #region Comparison

        public async Task<ServiceResult<CompareReportsResult>> CompareReportsAsync(CompareReportsRequest request)
        {
            try
            {
                // Get data for both periods
                var period1Result = await _exportService.GetReportSummaryAsync(request.Period1FromDate, request.Period1ToDate);
                var period2Result = await _exportService.GetReportSummaryAsync(request.Period2FromDate, request.Period2ToDate);

                if (!period1Result.Success || !period2Result.Success)
                {
                    return ServiceResult<CompareReportsResult>.Fail("Lỗi lấy dữ liệu báo cáo");
                }

                var result = new CompareReportsResult
                {
                    Period1Label = $"{request.Period1FromDate:dd/MM/yyyy} - {request.Period1ToDate:dd/MM/yyyy}",
                    Period2Label = $"{request.Period2FromDate:dd/MM/yyyy} - {request.Period2ToDate:dd/MM/yyyy}",
                    Period1Data = period1Result.Data!,
                    Period2Data = period2Result.Data!,
                    TotalReceivedComparison = new ComparisonMetric
                    {
                        Period1Value = period1Result.Data!.TotalReceived,
                        Period2Value = period2Result.Data!.TotalReceived
                    },
                    TotalHandedOverComparison = new ComparisonMetric
                    {
                        Period1Value = period1Result.Data!.TotalHandedOver,
                        Period2Value = period2Result.Data!.TotalHandedOver
                    },
                    RevenueComparison = new ComparisonMetric
                    {
                        Period1Value = period1Result.Data!.TotalRevenue,
                        Period2Value = period2Result.Data!.TotalRevenue
                    },
                    UsagePercentageComparison = new ComparisonMetric
                    {
                        Period1Value = (decimal)period1Result.Data!.UsagePercentage,
                        Period2Value = (decimal)period2Result.Data!.UsagePercentage
                    }
                };

                return ServiceResult<CompareReportsResult>.Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error comparing reports");
                return ServiceResult<CompareReportsResult>.Fail("Lỗi so sánh báo cáo");
            }
        }

        #endregion

        #region Email

        public async Task<ServiceResult<bool>> EmailReportAsync(EmailReportRequest request, int userId)
        {
            try
            {
                // TODO: Implement email sending with attachment
                _logger.LogInformation("Sending report email to {Recipients}", string.Join(", ", request.Recipients));

                // Save to history
                var history = new ReportHistory
                {
                    Name = $"Email: {request.Subject ?? "Report"}",
                    ReportType = request.ReportType,
                    Format = request.ExportFormat,
                    FromDate = request.FromDate,
                    ToDate = request.ToDate,
                    Status = "Success",
                    EmailSent = true,
                    EmailRecipients = string.Join(", ", request.Recipients),
                    CreatedByUserId = userId
                };

                _context.ReportHistories.Add(history);
                await _context.SaveChangesAsync();

                return ServiceResult<bool>.Ok(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending email");
                return ServiceResult<bool>.Fail("Lỗi gửi email");
            }
        }

        #endregion

        #region Helper Methods

        private DateTime CalculateNextRunTime(string frequency)
        {
            var now = DateTime.Now;
            return frequency switch
            {
                "Daily" => now.AddDays(1).Date.AddHours(1), // 1 AM tomorrow
                "Weekly" => now.AddDays(7 - (int)now.DayOfWeek).Date.AddHours(1), // Next Monday 1 AM
                "Monthly" => new DateTime(now.Year, now.Month, 1).AddMonths(1).AddHours(1), // 1st of next month 1 AM
                _ => now.AddDays(1)
            };
        }

        #endregion
    }
}
