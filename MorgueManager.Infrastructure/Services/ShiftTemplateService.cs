using Microsoft.EntityFrameworkCore;
using MorgueManager.Core.Common;
using MorgueManager.Core.DTOs;
using MorgueManager.Core.Entities;
using MorgueManager.Core.Interfaces;
using MorgueManager.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MorgueManager.Infrastructure.Services
{
    /// <summary>
    /// Service implementation for shift template management
    /// Note: This is a simplified in-memory implementation since database migration is not yet applied
    /// </summary>
    public class ShiftTemplateService : IShiftTemplateService
    {
        private readonly MorgueDbContext _context;
        private readonly IShiftService _shiftService;
        
        // In-memory storage until database is ready
        private static List<ShiftTemplateDto> _templates = new();
        private static int _nextId = 1;

        public ShiftTemplateService(MorgueDbContext context, IShiftService shiftService)
        {
            _context = context;
            _shiftService = shiftService;
            
            InitializeSampleTemplates();
        }

        private void InitializeSampleTemplates()
        {
            if (!_templates.Any())
            {
                // Sample template: 3-shift rotation
                _templates.Add(new ShiftTemplateDto
                {
                    TemplateId = _nextId++,
                    TemplateName = "Luân phiên 3 ca chuẩn",
                    Description = "Mẫu luân phiên 3 ca sáng-chiều-đêm cho 6 nhân viên",
                    Type = 0,
                    TypeName = "Hàng tuần",
                    IsActive = true,
                    ItemCount = 21,
                    CreatedDate = DateTime.Now,
                    CreatedByName = "System",
                    Items = new List<ShiftTemplateItemDto>()
                });
            }
        }

        public async Task<ServiceResult<ShiftTemplateDto>> CreateTemplateAsync(CreateShiftTemplateRequest request, int createdBy)
        {
            try
            {
                var template = new ShiftTemplateDto
                {
                    TemplateId = _nextId++,
                    TemplateName = request.TemplateName,
                    Description = request.Description,
                    Type = request.Type,
                    TypeName = GetTypeName(request.Type),
                    IsActive = true,
                    ItemCount = request.Items.Count,
                    CreatedDate = DateTime.Now,
                    CreatedByName = "Current User",
                    Items = request.Items
                };

                _templates.Add(template);

                return await Task.FromResult(ServiceResult<ShiftTemplateDto>.Ok(template, "Tạo mẫu thành công"));
            }
            catch (Exception ex)
            {
                return ServiceResult<ShiftTemplateDto>.Fail($"Lỗi tạo mẫu: {ex.Message}");
            }
        }

        public async Task<ServiceResult<ShiftTemplateDto>> UpdateTemplateAsync(UpdateShiftTemplateRequest request, int modifiedBy)
        {
            try
            {
                var template = _templates.FirstOrDefault(t => t.TemplateId == request.TemplateId);
                if (template == null)
                    return ServiceResult<ShiftTemplateDto>.Fail("Không tìm thấy mẫu");

                template.TemplateName = request.TemplateName;
                template.Description = request.Description;
                template.IsActive = request.IsActive;
                template.Items = request.Items;
                template.ItemCount = request.Items.Count;

                return await Task.FromResult(ServiceResult<ShiftTemplateDto>.Ok(template, "Cập nhật mẫu thành công"));
            }
            catch (Exception ex)
            {
                return ServiceResult<ShiftTemplateDto>.Fail($"Lỗi cập nhật: {ex.Message}");
            }
        }

        public async Task<ServiceResult<bool>> DeleteTemplateAsync(int templateId)
        {
            try
            {
                var template = _templates.FirstOrDefault(t => t.TemplateId == templateId);
                if (template == null)
                    return ServiceResult<bool>.Fail("Không tìm thấy mẫu");

                _templates.Remove(template);
                return await Task.FromResult(ServiceResult<bool>.Ok(true, "Xóa mẫu thành công"));
            }
            catch (Exception ex)
            {
                return ServiceResult<bool>.Fail($"Lỗi xóa: {ex.Message}");
            }
        }

        public async Task<ServiceResult<ShiftTemplateDto>> GetTemplateByIdAsync(int templateId)
        {
            try
            {
                var template = _templates.FirstOrDefault(t => t.TemplateId == templateId);
                if (template == null)
                    return ServiceResult<ShiftTemplateDto>.Fail("Không tìm thấy mẫu");

                return await Task.FromResult(ServiceResult<ShiftTemplateDto>.Ok(template));
            }
            catch (Exception ex)
            {
                return ServiceResult<ShiftTemplateDto>.Fail($"Lỗi: {ex.Message}");
            }
        }

        public async Task<ServiceResult<List<ShiftTemplateDto>>> GetAllTemplatesAsync(bool activeOnly = true)
        {
            try
            {
                var query = _templates.AsEnumerable();
                if (activeOnly)
                    query = query.Where(t => t.IsActive);

                var result = query.OrderByDescending(t => t.CreatedDate).ToList();
                return await Task.FromResult(ServiceResult<List<ShiftTemplateDto>>.Ok(result));
            }
            catch (Exception ex)
            {
                return ServiceResult<List<ShiftTemplateDto>>.Fail($"Lỗi: {ex.Message}");
            }
        }

        public async Task<ServiceResult<ApplyTemplateResult>> ApplyTemplateAsync(ApplyTemplateRequest request, int createdBy)
        {
            try
            {
                var template = _templates.FirstOrDefault(t => t.TemplateId == request.TemplateId);
                if (template == null)
                    return ServiceResult<ApplyTemplateResult>.Fail("Không tìm thấy mẫu");

                var result = new ApplyTemplateResult();
                var currentDate = request.StartDate;

                while (currentDate <= request.EndDate)
                {
                    var dayOfWeek = (int)currentDate.DayOfWeek;
                    var itemsForDay = template.Items.Where(i => i.DayOfWeek == dayOfWeek).ToList();

                    foreach (var item in itemsForDay)
                    {
                        // Check for conflicts
                        var conflict = await _shiftService.HasConflictingScheduleAsync(item.UserId, currentDate, item.ShiftId);
                        
                        if (conflict.Success && conflict.Data == true)
                        {
                            result.ConflictsFound++;
                            if (request.SkipConflicts)
                            {
                                result.SchedulesSkipped++;
                                continue;
                            }
                            if (!request.OverwriteExisting)
                            {
                                result.Errors.Add($"Xung đột: {item.UserFullName} đã có ca {item.ShiftName} ngày {currentDate:dd/MM/yyyy}");
                                result.SchedulesSkipped++;
                                continue;
                            }
                        }

                        // Create schedule
                        var createRequest = new CreateScheduleRequest
                        {
                            UserId = item.UserId,
                            ShiftId = item.ShiftId,
                            Date = currentDate,
                            SubstituteUserId = item.SubstituteUserId,
                            Notes = item.Notes
                        };

                        var scheduleResult = await _shiftService.CreateScheduleAsync(createRequest, createdBy);
                        if (scheduleResult.Success && scheduleResult.Data != null)
                        {
                            result.SchedulesCreated++;
                            result.CreatedSchedules.Add(scheduleResult.Data);
                        }
                        else
                        {
                            result.Errors.Add($"Lỗi tạo lịch: {scheduleResult.Message}");
                            result.SchedulesSkipped++;
                        }
                    }

                    currentDate = currentDate.AddDays(1);
                }

                return ServiceResult<ApplyTemplateResult>.Ok(result, $"Áp dụng mẫu: {result.SchedulesCreated} lịch tạo, {result.SchedulesSkipped} bỏ qua");
            }
            catch (Exception ex)
            {
                return ServiceResult<ApplyTemplateResult>.Fail($"Lỗi: {ex.Message}");
            }
        }

        public async Task<ServiceResult<ApplyTemplateResult>> PreviewTemplateApplicationAsync(ApplyTemplateRequest request)
        {
            try
            {
                var template = _templates.FirstOrDefault(t => t.TemplateId == request.TemplateId);
                if (template == null)
                    return ServiceResult<ApplyTemplateResult>.Fail("Không tìm thấy mẫu");

                var result = new ApplyTemplateResult();
                var currentDate = request.StartDate;

                while (currentDate <= request.EndDate)
                {
                    var dayOfWeek = (int)currentDate.DayOfWeek;
                    var itemsForDay = template.Items.Where(i => i.DayOfWeek == dayOfWeek).ToList();

                    foreach (var item in itemsForDay)
                    {
                        var conflict = await _shiftService.HasConflictingScheduleAsync(item.UserId, currentDate, item.ShiftId);
                        
                        if (conflict.Success && conflict.Data == true)
                        {
                            result.ConflictsFound++;
                            result.SchedulesSkipped++;
                        }
                        else
                        {
                            result.SchedulesCreated++;
                        }
                    }

                    currentDate = currentDate.AddDays(1);
                }

                return await Task.FromResult(ServiceResult<ApplyTemplateResult>.Ok(result, "Preview thành công"));
            }
            catch (Exception ex)
            {
                return ServiceResult<ApplyTemplateResult>.Fail($"Lỗi: {ex.Message}");
            }
        }

        public async Task<ServiceResult<bool>> ValidateTemplateAsync(int templateId)
        {
            try
            {
                var template = _templates.FirstOrDefault(t => t.TemplateId == templateId);
                if (template == null)
                    return ServiceResult<bool>.Fail("Không tìm thấy mẫu");

                if (!template.Items.Any())
                    return ServiceResult<bool>.Fail("Mẫu không có ca trực nào");

                return await Task.FromResult(ServiceResult<bool>.Ok(true, "Mẫu hợp lệ"));
            }
            catch (Exception ex)
            {
                return ServiceResult<bool>.Fail($"Lỗi: {ex.Message}");
            }
        }

        public async Task<ServiceResult<List<string>>> GetTemplateConflictsAsync(int templateId, DateTime startDate, DateTime endDate)
        {
            try
            {
                var conflicts = new List<string>();
                var preview = await PreviewTemplateApplicationAsync(new ApplyTemplateRequest
                {
                    TemplateId = templateId,
                    StartDate = startDate,
                    EndDate = endDate,
                    SkipConflicts = true
                });

                if (preview.Success && preview.Data != null)
                {
                    if (preview.Data.ConflictsFound > 0)
                        conflicts.Add($"Phát hiện {preview.Data.ConflictsFound} xung đột lịch trực");
                }

                return ServiceResult<List<string>>.Ok(conflicts);
            }
            catch (Exception ex)
            {
                return ServiceResult<List<string>>.Fail($"Lỗi: {ex.Message}");
            }
        }

        private string GetTypeName(int type)
        {
            return type switch
            {
                0 => "Hàng tuần",
                1 => "Hai tuần",
                2 => "Hàng tháng",
                3 => "Tùy chỉnh",
                _ => "Không xác định"
            };
        }
    }
}
