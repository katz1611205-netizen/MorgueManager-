using MorgueManager.Core.Common;
using MorgueManager.Core.DTOs;
using MorgueManager.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MorgueManager.Core.Interfaces
{
    /// <summary>
    /// Service interface for shift template management
    /// </summary>
    public interface IShiftTemplateService
    {
        // Template CRUD
        Task<ServiceResult<ShiftTemplateDto>> CreateTemplateAsync(CreateShiftTemplateRequest request, int createdBy);
        Task<ServiceResult<ShiftTemplateDto>> UpdateTemplateAsync(UpdateShiftTemplateRequest request, int modifiedBy);
        Task<ServiceResult<bool>> DeleteTemplateAsync(int templateId);
        Task<ServiceResult<ShiftTemplateDto>> GetTemplateByIdAsync(int templateId);
        Task<ServiceResult<List<ShiftTemplateDto>>> GetAllTemplatesAsync(bool activeOnly = true);
        
        // Template Application
        Task<ServiceResult<ApplyTemplateResult>> ApplyTemplateAsync(ApplyTemplateRequest request, int createdBy);
        Task<ServiceResult<ApplyTemplateResult>> PreviewTemplateApplicationAsync(ApplyTemplateRequest request);
        
        // Template Validation
        Task<ServiceResult<bool>> ValidateTemplateAsync(int templateId);
        Task<ServiceResult<List<string>>> GetTemplateConflictsAsync(int templateId, System.DateTime startDate, System.DateTime endDate);
    }
}
