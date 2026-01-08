using System;
using System.Collections.Generic;

namespace MorgueManager.Core.DTOs
{
    /// <summary>
    /// DTO for creating shift template
    /// </summary>
    public class CreateShiftTemplateRequest
    {
        public string TemplateName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int Type { get; set; }
        public List<ShiftTemplateItemDto> Items { get; set; } = new();
    }

    /// <summary>
    /// DTO for updating shift template
    /// </summary>
    public class UpdateShiftTemplateRequest
    {
        public int TemplateId { get; set; }
        public string TemplateName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; }
        public List<ShiftTemplateItemDto> Items { get; set; } = new();
    }

    /// <summary>
    /// DTO for shift template display
    /// </summary>
    public class ShiftTemplateDto
    {
        public int TemplateId { get; set; }
        public string TemplateName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int Type { get; set; }
        public string TypeName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public int ItemCount { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedByName { get; set; } = string.Empty;
        public List<ShiftTemplateItemDto> Items { get; set; } = new();
    }

    /// <summary>
    /// DTO for template item
    /// </summary>
    public class ShiftTemplateItemDto
    {
        public int ItemId { get; set; }
        public int TemplateId { get; set; }
        public int DayOfWeek { get; set; }
        public string DayName { get; set; } = string.Empty;
        public int ShiftId { get; set; }
        public string ShiftName { get; set; } = string.Empty;
        public string ShiftIcon { get; set; } = string.Empty;
        public int UserId { get; set; }
        public string UserFullName { get; set; } = string.Empty;
        public int? SubstituteUserId { get; set; }
        public string? SubstituteUserName { get; set; }
        public string? Notes { get; set; }
        public int DisplayOrder { get; set; }
    }

    /// <summary>
    /// Request to apply template to date range
    /// </summary>
    public class ApplyTemplateRequest
    {
        public int TemplateId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool OverwriteExisting { get; set; } = false;
        public bool SkipConflicts { get; set; } = true;
    }

    /// <summary>
    /// Result of template application
    /// </summary>
    public class ApplyTemplateResult
    {
        public int SchedulesCreated { get; set; }
        public int SchedulesSkipped { get; set; }
        public int ConflictsFound { get; set; }
        public List<string> Errors { get; set; } = new();
        public List<ScheduleDto> CreatedSchedules { get; set; } = new();
    }
}
