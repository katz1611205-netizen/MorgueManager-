using MorgueManager.Core.Common;
using MorgueManager.Core.DTOs;

namespace MorgueManager.Core.Interfaces.Services;

/// <summary>
/// Report Template Service - Phase 6
/// </summary>
public interface IReportTemplateManagementService
{
    // ========== TEMPLATE CRUD ==========
    
    /// <summary>
    /// Lấy tất cả templates của user
    /// </summary>
    Task<ServiceResult<List<ReportTemplateDto>>> GetAllTemplatesAsync(int userId);

    /// <summary>
    /// Lấy favorite templates
    /// </summary>
    Task<ServiceResult<List<ReportTemplateDto>>> GetFavoriteTemplatesAsync(int userId);

    /// <summary>
    /// Lấy template theo ID
    /// </summary>
    Task<ServiceResult<ReportTemplateDto>> GetTemplateByIdAsync(int id);

    /// <summary>
    /// Tạo template mới
    /// </summary>
    Task<ServiceResult<ReportTemplateDto>> CreateTemplateAsync(CreateReportTemplateRequest request, int userId);

    /// <summary>
    /// Update template
    /// </summary>
    Task<ServiceResult<ReportTemplateDto>> UpdateTemplateAsync(UpdateReportTemplateRequest request, int userId);

    /// <summary>
    /// Xóa template
    /// </summary>
    Task<ServiceResult<bool>> DeleteTemplateAsync(int id, int userId);

    /// <summary>
    /// Toggle favorite
    /// </summary>
    Task<ServiceResult<bool>> ToggleFavoriteAsync(int id, int userId);

    /// <summary>
    /// Duplicate template
    /// </summary>
    Task<ServiceResult<ReportTemplateDto>> DuplicateTemplateAsync(int id, int userId);

    // ========== TEMPLATE USAGE ==========

    /// <summary>
    /// Sử dụng template để generate report (tăng usage count)
    /// </summary>
    Task<ServiceResult<bool>> UseTemplateAsync(int id);

    /// <summary>
    /// Apply template và generate report
    /// </summary>
    Task<ServiceResult<byte[]>> GenerateReportFromTemplateAsync(UseTemplateRequest request);

    // ========== DATE RANGE PRESETS ==========

    /// <summary>
    /// Lấy danh sách date range presets
    /// </summary>
    Task<ServiceResult<List<DateRangePresetDto>>> GetDateRangePresetsAsync();

    /// <summary>
    /// Tính toán date range từ preset type
    /// </summary>
    Task<ServiceResult<(DateTime From, DateTime To)>> CalculateDateRangeAsync(string presetType);

    // ========== QUICK FILTERS ==========

    /// <summary>
    /// Lấy danh sách quick filter presets
    /// </summary>
    Task<ServiceResult<List<QuickFilterPreset>>> GetQuickFiltersAsync();

    /// <summary>
    /// Import template from JSON
    /// </summary>
    Task<ServiceResult<ReportTemplateDto>> ImportTemplateAsync(string jsonConfig, int userId);

    /// <summary>
    /// Export template to JSON
    /// </summary>
    Task<ServiceResult<string>> ExportTemplateAsync(int id);
}
