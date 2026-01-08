using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MorgueManager.Core.Common;
using MorgueManager.Core.DTOs;
using MorgueManager.Core.Entities;
using MorgueManager.Core.Interfaces.Services;
using MorgueManager.Infrastructure.Data;
using System.Text.Json;

namespace MorgueManager.Infrastructure.Services;

/// <summary>
/// Report Template Management Service Implementation - Phase 6
/// </summary>
public class ReportTemplateManagementService : IReportTemplateManagementService
{
    private readonly MorgueDbContext _context;
    private readonly IReportService _reportService;
    private readonly ICacheService _cacheService;
    private readonly ILogger<ReportTemplateManagementService> _logger;

    public ReportTemplateManagementService(
        MorgueDbContext context,
        IReportService reportService,
        ICacheService cacheService,
        ILogger<ReportTemplateManagementService> logger)
    {
        _context = context;
        _reportService = reportService;
        _cacheService = cacheService;
        _logger = logger;
    }

    #region TEMPLATE CRUD

    public async Task<ServiceResult<List<ReportTemplateDto>>> GetAllTemplatesAsync(int userId)
    {
        try
        {
            var cacheKey = $"Templates_{userId}";
            var cached = _cacheService.Get<List<ReportTemplateDto>>(cacheKey);
            if (cached != null)
                return ServiceResult<List<ReportTemplateDto>>.Ok(cached);

            var templates = await _context.Set<ReportTemplate>()
                .Where(t => t.CreatedByUserId == userId)
                .OrderByDescending(t => t.IsFavorite)
                .ThenByDescending(t => t.UsageCount)
                .ThenByDescending(t => t.CreatedAt)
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
                    CreatedByUserName = t.CreatedByUser != null ? t.CreatedByUser.FullName : "Unknown"
                })
                .ToListAsync();

            _cacheService.Set(cacheKey, templates, TimeSpan.FromMinutes(10));

            return ServiceResult<List<ReportTemplateDto>>.Ok(templates);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting templates for user {UserId}", userId);
            return ServiceResult<List<ReportTemplateDto>>.Fail($"Lỗi: {ex.Message}");
        }
    }

    public async Task<ServiceResult<List<ReportTemplateDto>>> GetFavoriteTemplatesAsync(int userId)
    {
        try
        {
            var templates = await _context.Set<ReportTemplate>()
                .Where(t => t.CreatedByUserId == userId && t.IsFavorite)
                .OrderByDescending(t => t.UsageCount)
                .Select(t => new ReportTemplateDto
                {
                    Id = t.Id,
                    Name = t.Name,
                    Description = t.Description,
                    ReportType = t.ReportType,
                    FiltersJson = t.FiltersJson,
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
            return ServiceResult<List<ReportTemplateDto>>.Fail($"Lỗi: {ex.Message}");
        }
    }

    public async Task<ServiceResult<ReportTemplateDto>> GetTemplateByIdAsync(int id)
    {
        try
        {
            var template = await _context.Set<ReportTemplate>()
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
                    CreatedAt = t.CreatedAt
                })
                .FirstOrDefaultAsync();

            if (template == null)
                return ServiceResult<ReportTemplateDto>.Fail("Template không tồn tại");

            return ServiceResult<ReportTemplateDto>.Ok(template);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting template {TemplateId}", id);
            return ServiceResult<ReportTemplateDto>.Fail($"Lỗi: {ex.Message}");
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
                FiltersJson = request.FiltersJson ?? "{}",
                ExportFormat = request.ExportFormat,
                DateRangeType = request.DateRangeType,
                CustomFromDate = request.CustomFromDate,
                CustomToDate = request.CustomToDate,
                IsFavorite = request.IsFavorite,
                CreatedByUserId = userId,
                UsageCount = 0,
                CreatedAt = DateTime.Now
            };

            _context.Set<ReportTemplate>().Add(template);
            await _context.SaveChangesAsync();

            // Clear cache
            _cacheService.Remove($"Templates_{userId}");

            var result = new ReportTemplateDto
            {
                Id = template.Id,
                Name = template.Name,
                Description = template.Description,
                ReportType = template.ReportType,
                FiltersJson = template.FiltersJson,
                ExportFormat = template.ExportFormat,
                DateRangeType = template.DateRangeType,
                IsFavorite = template.IsFavorite,
                UsageCount = template.UsageCount,
                CreatedAt = template.CreatedAt
            };

            _logger.LogInformation("Template created: {TemplateName} by user {UserId}", template.Name, userId);

            return ServiceResult<ReportTemplateDto>.Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating template");
            return ServiceResult<ReportTemplateDto>.Fail($"Lỗi: {ex.Message}");
        }
    }

    public async Task<ServiceResult<ReportTemplateDto>> UpdateTemplateAsync(UpdateReportTemplateRequest request, int userId)
    {
        try
        {
            var template = await _context.Set<ReportTemplate>()
                .FirstOrDefaultAsync(t => t.Id == request.Id && t.CreatedByUserId == userId);

            if (template == null)
                return ServiceResult<ReportTemplateDto>.Fail("Template không tồn tại hoặc không có quyền chỉnh sửa");

            template.Name = request.Name;
            template.Description = request.Description;
            template.FiltersJson = request.FiltersJson ?? "{}";
            template.ExportFormat = request.ExportFormat;
            template.DateRangeType = request.DateRangeType;
            template.CustomFromDate = request.CustomFromDate;
            template.CustomToDate = request.CustomToDate;
            template.IsFavorite = request.IsFavorite;
            template.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            // Clear cache
            _cacheService.Remove($"Templates_{userId}");

            var result = new ReportTemplateDto
            {
                Id = template.Id,
                Name = template.Name,
                Description = template.Description,
                ReportType = template.ReportType,
                FiltersJson = template.FiltersJson,
                ExportFormat = template.ExportFormat,
                DateRangeType = template.DateRangeType,
                IsFavorite = template.IsFavorite,
                UsageCount = template.UsageCount,
                CreatedAt = template.CreatedAt
            };

            return ServiceResult<ReportTemplateDto>.Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating template {TemplateId}", request.Id);
            return ServiceResult<ReportTemplateDto>.Fail($"Lỗi: {ex.Message}");
        }
    }

    public async Task<ServiceResult<bool>> DeleteTemplateAsync(int id, int userId)
    {
        try
        {
            var template = await _context.Set<ReportTemplate>()
                .FirstOrDefaultAsync(t => t.Id == id && t.CreatedByUserId == userId);

            if (template == null)
                return ServiceResult<bool>.Fail("Template không tồn tại hoặc không có quyền xóa");

            _context.Set<ReportTemplate>().Remove(template);
            await _context.SaveChangesAsync();

            // Clear cache
            _cacheService.Remove($"Templates_{userId}");

            _logger.LogInformation("Template deleted: {TemplateId} by user {UserId}", id, userId);

            return ServiceResult<bool>.Ok(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting template {TemplateId}", id);
            return ServiceResult<bool>.Fail($"Lỗi: {ex.Message}");
        }
    }

    public async Task<ServiceResult<bool>> ToggleFavoriteAsync(int id, int userId)
    {
        try
        {
            var template = await _context.Set<ReportTemplate>()
                .FirstOrDefaultAsync(t => t.Id == id && t.CreatedByUserId == userId);

            if (template == null)
                return ServiceResult<bool>.Fail("Template không tồn tại");

            template.IsFavorite = !template.IsFavorite;
            template.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            // Clear cache
            _cacheService.Remove($"Templates_{userId}");

            return ServiceResult<bool>.Ok(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error toggling favorite {TemplateId}", id);
            return ServiceResult<bool>.Fail($"Lỗi: {ex.Message}");
        }
    }

    public async Task<ServiceResult<ReportTemplateDto>> DuplicateTemplateAsync(int id, int userId)
    {
        try
        {
            var original = await _context.Set<ReportTemplate>()
                .FirstOrDefaultAsync(t => t.Id == id);

            if (original == null)
                return ServiceResult<ReportTemplateDto>.Fail("Template không tồn tại");

            var duplicate = new ReportTemplate
            {
                Name = $"{original.Name} (Copy)",
                Description = original.Description,
                ReportType = original.ReportType,
                FiltersJson = original.FiltersJson,
                ExportFormat = original.ExportFormat,
                DateRangeType = original.DateRangeType,
                CustomFromDate = original.CustomFromDate,
                CustomToDate = original.CustomToDate,
                CreatedByUserId = userId,
                IsFavorite = false,
                UsageCount = 0,
                CreatedAt = DateTime.Now
            };

            _context.Set<ReportTemplate>().Add(duplicate);
            await _context.SaveChangesAsync();

            // Clear cache
            _cacheService.Remove($"Templates_{userId}");

            var result = new ReportTemplateDto
            {
                Id = duplicate.Id,
                Name = duplicate.Name,
                Description = duplicate.Description,
                ReportType = duplicate.ReportType,
                FiltersJson = duplicate.FiltersJson,
                ExportFormat = duplicate.ExportFormat,
                DateRangeType = duplicate.DateRangeType,
                CreatedAt = duplicate.CreatedAt
            };

            return ServiceResult<ReportTemplateDto>.Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error duplicating template {TemplateId}", id);
            return ServiceResult<ReportTemplateDto>.Fail($"Lỗi: {ex.Message}");
        }
    }

    #endregion

    #region TEMPLATE USAGE

    public async Task<ServiceResult<bool>> UseTemplateAsync(int id)
    {
        try
        {
            var template = await _context.Set<ReportTemplate>().FindAsync(id);
            if (template == null)
                return ServiceResult<bool>.Fail("Template không tồn tại");

            template.UsageCount++;
            template.LastUsedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            // Clear cache
            _cacheService.Remove($"Templates_{template.CreatedByUserId}");

            return ServiceResult<bool>.Ok(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error using template {TemplateId}", id);
            return ServiceResult<bool>.Fail($"Lỗi: {ex.Message}");
        }
    }

    public async Task<ServiceResult<byte[]>> GenerateReportFromTemplateAsync(UseTemplateRequest request)
    {
        try
        {
            var template = await _context.Set<ReportTemplate>().FindAsync(request.TemplateId);
            if (template == null)
                return ServiceResult<byte[]>.Fail("Template không tồn tại");

            // Calculate date range
            var (fromDate, toDate) = await CalculateDateRangeFromTemplate(template, request);

            // Generate report based on type
            ServiceResult<byte[]> reportResult;

            switch (template.ReportType.ToLower())
            {
                case "summary":
                    reportResult = template.ExportFormat == "pdf"
                        ? await _reportService.ExportSummaryToPdfAsync(fromDate, toDate)
                        : await _reportService.ExportSummaryToExcelAsync(fromDate, toDate);
                    break;

                case "storage":
                    reportResult = template.ExportFormat == "pdf"
                        ? await _reportService.ExportStorageToPdfAsync(fromDate, toDate)
                        : await _reportService.ExportStorageToExcelAsync(fromDate, toDate);
                    break;

                case "financial":
                    reportResult = template.ExportFormat == "pdf"
                        ? await _reportService.ExportFinancialToPdfAsync(fromDate, toDate)
                        : await _reportService.ExportFinancialToExcelAsync(fromDate, toDate);
                    break;

                case "overdue":
                    reportResult = template.ExportFormat == "pdf"
                        ? await _reportService.ExportOverdueToPdfAsync()
                        : await _reportService.ExportOverdueToExcelAsync();
                    break;

                default:
                    return ServiceResult<byte[]>.Fail($"Loại báo cáo không hợp lệ: {template.ReportType}");
            }

            if (reportResult.Success)
            {
                // Update usage
                await UseTemplateAsync(request.TemplateId);
            }

            return reportResult;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating report from template {TemplateId}", request.TemplateId);
            return ServiceResult<byte[]>.Fail($"Lỗi: {ex.Message}");
        }
    }

    private async Task<(DateTime From, DateTime To)> CalculateDateRangeFromTemplate(
        ReportTemplate template,
        UseTemplateRequest request)
    {
        // Override if provided
        if (request.OverrideFromDate.HasValue && request.OverrideToDate.HasValue)
        {
            return (request.OverrideFromDate.Value, request.OverrideToDate.Value);
        }

        // Custom date range
        if (template.DateRangeType == "Custom" && template.CustomFromDate.HasValue && template.CustomToDate.HasValue)
        {
            return (template.CustomFromDate.Value, template.CustomToDate.Value);
        }

        // Calculate from preset
        var rangeResult = await CalculateDateRangeAsync(template.DateRangeType);
        return rangeResult.Success ? rangeResult.Data : (DateTime.Now.AddMonths(-1), DateTime.Now);
    }

    #endregion

    #region DATE RANGE PRESETS

    public async Task<ServiceResult<List<DateRangePresetDto>>> GetDateRangePresetsAsync()
    {
        try
        {
            var presets = new List<DateRangePresetDto>
            {
                new() { Name = "Hôm nay", PresetType = "Today", FromDate = DateTime.Today, ToDate = DateTime.Today, Description = "Dữ liệu hôm nay" },
                new() { Name = "Hôm qua", PresetType = "Yesterday", FromDate = DateTime.Today.AddDays(-1), ToDate = DateTime.Today.AddDays(-1), Description = "Dữ liệu hôm qua" },
                new() { Name = "7 ngày qua", PresetType = "Last7Days", FromDate = DateTime.Today.AddDays(-7), ToDate = DateTime.Today, Description = "7 ngày gần nhất" },
                new() { Name = "30 ngày qua", PresetType = "Last30Days", FromDate = DateTime.Today.AddDays(-30), ToDate = DateTime.Today, Description = "30 ngày gần nhất" },
                new() { Name = "Tuần này", PresetType = "ThisWeek", FromDate = StartOfWeek(DateTime.Today), ToDate = DateTime.Today, Description = "Từ thứ 2 tuần này" },
                new() { Name = "Tuần trước", PresetType = "LastWeek", FromDate = StartOfWeek(DateTime.Today.AddDays(-7)), ToDate = StartOfWeek(DateTime.Today).AddDays(-1), Description = "Tuần trước" },
                new() { Name = "Tháng này", PresetType = "ThisMonth", FromDate = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1), ToDate = DateTime.Today, Description = "Từ đầu tháng" },
                new() { Name = "Tháng trước", PresetType = "LastMonth", FromDate = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-1), ToDate = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddDays(-1), Description = "Tháng trước" },
                new() { Name = "Quý này", PresetType = "ThisQuarter", FromDate = StartOfQuarter(DateTime.Today), ToDate = DateTime.Today, Description = "Từ đầu quý" },
                new() { Name = "Năm nay", PresetType = "ThisYear", FromDate = new DateTime(DateTime.Today.Year, 1, 1), ToDate = DateTime.Today, Description = "Từ đầu năm" },
            };

            return ServiceResult<List<DateRangePresetDto>>.Ok(presets);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting date range presets");
            return ServiceResult<List<DateRangePresetDto>>.Fail($"Lỗi: {ex.Message}");
        }
    }

    public async Task<ServiceResult<(DateTime From, DateTime To)>> CalculateDateRangeAsync(string presetType)
    {
        try
        {
            var today = DateTime.Today;
            (DateTime from, DateTime to) range = presetType switch
            {
                "Today" => (today, today),
                "Yesterday" => (today.AddDays(-1), today.AddDays(-1)),
                "Last7Days" => (today.AddDays(-7), today),
                "Last30Days" => (today.AddDays(-30), today),
                "ThisWeek" => (StartOfWeek(today), today),
                "LastWeek" => (StartOfWeek(today.AddDays(-7)), StartOfWeek(today).AddDays(-1)),
                "ThisMonth" => (new DateTime(today.Year, today.Month, 1), today),
                "LastMonth" => (new DateTime(today.Year, today.Month, 1).AddMonths(-1), new DateTime(today.Year, today.Month, 1).AddDays(-1)),
                "ThisQuarter" => (StartOfQuarter(today), today),
                "ThisYear" => (new DateTime(today.Year, 1, 1), today),
                _ => (today.AddMonths(-1), today)
            };

            return ServiceResult<(DateTime, DateTime)>.Ok(range);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calculating date range");
            return ServiceResult<(DateTime, DateTime)>.Fail($"Lỗi: {ex.Message}");
        }
    }

    private static DateTime StartOfWeek(DateTime date)
    {
        int diff = (7 + (date.DayOfWeek - DayOfWeek.Monday)) % 7;
        return date.AddDays(-1 * diff).Date;
    }

    private static DateTime StartOfQuarter(DateTime date)
    {
        int quarterNumber = (date.Month - 1) / 3 + 1;
        return new DateTime(date.Year, (quarterNumber - 1) * 3 + 1, 1);
    }

    #endregion

    #region QUICK FILTERS

    public async Task<ServiceResult<List<QuickFilterPreset>>> GetQuickFiltersAsync()
    {
        try
        {
            var presets = new List<QuickFilterPreset>
            {
                new() { Name = "Tổng hợp tháng này", Icon = "📊", ReportType = "Summary", DateRange = "ThisMonth", Format = "pdf" },
                new() { Name = "Tài chính tháng trước", Icon = "💰", ReportType = "Financial", DateRange = "LastMonth", Format = "excel" },
                new() { Name = "Kho lạnh hiện tại", Icon = "🗄️", ReportType = "Storage", DateRange = "Today", Format = "pdf" },
                new() { Name = "Quá hạn khẩn cấp", Icon = "⚠️", ReportType = "Overdue", DateRange = "Today", Format = "pdf" },
                new() { Name = "Báo cáo tuần", Icon = "📅", ReportType = "Summary", DateRange = "ThisWeek", Format = "excel" },
                new() { Name = "Tài chính quý", Icon = "💵", ReportType = "Financial", DateRange = "ThisQuarter", Format = "excel" }
            };

            return ServiceResult<List<QuickFilterPreset>>.Ok(presets);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting quick filters");
            return ServiceResult<List<QuickFilterPreset>>.Fail($"Lỗi: {ex.Message}");
        }
    }

    #endregion

    #region IMPORT/EXPORT

    public async Task<ServiceResult<ReportTemplateDto>> ImportTemplateAsync(string jsonConfig, int userId)
    {
        try
        {
            var templateData = JsonSerializer.Deserialize<CreateReportTemplateRequest>(jsonConfig);
            if (templateData == null)
                return ServiceResult<ReportTemplateDto>.Fail("JSON không hợp lệ");

            return await CreateTemplateAsync(templateData, userId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error importing template");
            return ServiceResult<ReportTemplateDto>.Fail($"Lỗi: {ex.Message}");
        }
    }

    public async Task<ServiceResult<string>> ExportTemplateAsync(int id)
    {
        try
        {
            var template = await _context.Set<ReportTemplate>().FindAsync(id);
            if (template == null)
                return ServiceResult<string>.Fail("Template không tồn tại");

            var exportData = new
            {
                template.Name,
                template.Description,
                template.ReportType,
                template.FiltersJson,
                template.ExportFormat,
                template.DateRangeType,
                template.CustomFromDate,
                template.CustomToDate
            };

            var json = JsonSerializer.Serialize(exportData, new JsonSerializerOptions { WriteIndented = true });
            return ServiceResult<string>.Ok(json);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error exporting template {TemplateId}", id);
            return ServiceResult<string>.Fail($"Lỗi: {ex.Message}");
        }
    }

    #endregion
}
