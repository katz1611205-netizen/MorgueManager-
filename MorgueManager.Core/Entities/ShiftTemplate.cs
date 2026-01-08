using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MorgueManager.Core.Entities
{
    /// <summary>
    /// Entity for reusable shift schedule templates
    /// </summary>
    public class ShiftTemplate
    {
        [Key]
        public int TemplateId { get; set; }
        
        [Required]
        [MaxLength(200)]
        public string TemplateName { get; set; } = string.Empty;
        
        [MaxLength(500)]
        public string? Description { get; set; }
        
        public TemplateType Type { get; set; }
        public bool IsActive { get; set; } = true;
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public int? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        
        // Navigation
        public ICollection<ShiftTemplateItem> Items { get; set; } = new List<ShiftTemplateItem>();
    }

    /// <summary>
    /// Individual shift assignment within a template
    /// </summary>
    public class ShiftTemplateItem
    {
        [Key]
        public int ItemId { get; set; }
        
        public int TemplateId { get; set; }
        public int DayOfWeek { get; set; } // 0=Sunday, 1=Monday, etc.
        public int ShiftId { get; set; }
        public int UserId { get; set; }
        public int? SubstituteUserId { get; set; }
        
        [MaxLength(500)]
        public string? Notes { get; set; }
        
        public int DisplayOrder { get; set; }
        
        // Navigation
        public ShiftTemplate Template { get; set; } = null!;
        public Shift Shift { get; set; } = null!;
    }

    /// <summary>
    /// Type of shift template
    /// </summary>
    public enum TemplateType
    {
        Weekly = 0,      // Repeating weekly pattern
        BiWeekly = 1,    // Two-week rotation
        Monthly = 2,     // Monthly pattern
        Custom = 3       // Custom pattern
    }
}
