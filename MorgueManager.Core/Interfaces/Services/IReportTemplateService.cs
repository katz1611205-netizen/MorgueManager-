using MorgueManager.Core.Common;
using MorgueManager.Core.DTOs;

namespace MorgueManager.Core.Interfaces.Services
{
    public interface IReportTemplateService
    {
        // Templates
        Task<ServiceResult<List<ReportTemplateDto>>> GetAllTemplatesAsync(int userId);
        Task<ServiceResult<List<ReportTemplateDto>>> GetFavoriteTemplatesAsync(int userId);
        Task<ServiceResult<ReportTemplateDto>> GetTemplateByIdAsync(int id);
        Task<ServiceResult<ReportTemplateDto>> CreateTemplateAsync(CreateReportTemplateRequest request, int userId);
        Task<ServiceResult<ReportTemplateDto>> UpdateTemplateAsync(int id, CreateReportTemplateRequest request);
        Task<ServiceResult<bool>> DeleteTemplateAsync(int id);
        Task<ServiceResult<bool>> ToggleFavoriteAsync(int id);
        Task<ServiceResult<bool>> UseTemplateAsync(int id);
        
        // Scheduled Reports
        Task<ServiceResult<List<ScheduledReportDto>>> GetAllScheduledReportsAsync(int userId);
        Task<ServiceResult<ScheduledReportDto>> GetScheduledReportByIdAsync(int id);
        Task<ServiceResult<ScheduledReportDto>> CreateScheduledReportAsync(CreateScheduledReportRequest request, int userId);
        Task<ServiceResult<ScheduledReportDto>> UpdateScheduledReportAsync(int id, CreateScheduledReportRequest request);
        Task<ServiceResult<bool>> DeleteScheduledReportAsync(int id);
        Task<ServiceResult<bool>> ToggleScheduledReportAsync(int id);
        Task<ServiceResult<bool>> RunScheduledReportNowAsync(int id);
        
        // History
        Task<ServiceResult<PagedResult<ReportHistoryDto>>> GetReportHistoryAsync(int userId, PagedRequest request);
        Task<ServiceResult<ReportHistoryDto>> GetReportHistoryByIdAsync(int id);
        Task<ServiceResult<bool>> DeleteReportHistoryAsync(int id);
        Task<ServiceResult<bool>> ResendReportEmailAsync(int id);
        
        // Comparison
        Task<ServiceResult<CompareReportsResult>> CompareReportsAsync(CompareReportsRequest request);
        
        // Email
        Task<ServiceResult<bool>> EmailReportAsync(EmailReportRequest request, int userId);
    }
}
