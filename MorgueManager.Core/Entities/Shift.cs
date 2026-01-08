using System;
using System.Collections.Generic;

namespace MorgueManager.Core.Entities
{
    /// <summary>
    /// Represents a work shift (Ca trực)
    /// </summary>
    public class Shift
    {
        public int ShiftId { get; set; }
        
        /// <summary>
        /// Shift name: Sáng, Chiều, Đêm, Khuya
        /// </summary>
        public string ShiftName { get; set; } = string.Empty;
        
        /// <summary>
        /// Start time of the shift (e.g., 06:00, 12:00, 18:00)
        /// </summary>
        public TimeSpan StartTime { get; set; }
        
        /// <summary>
        /// End time of the shift (e.g., 12:00, 18:00, 00:00)
        /// </summary>
        public TimeSpan EndTime { get; set; }
        
        /// <summary>
        /// Duration in hours (typically 6 hours)
        /// </summary>
        public int DurationHours { get; set; }
        
        /// <summary>
        /// Color code for UI display (e.g., #FF6B6B for morning)
        /// </summary>
        public string ColorCode { get; set; } = "#4F46E5";
        
        /// <summary>
        /// Icon emoji for display
        /// </summary>
        public string Icon { get; set; } = "🕐";
        
        /// <summary>
        /// Whether this shift is active
        /// </summary>
        public bool IsActive { get; set; } = true;
        
        /// <summary>
        /// Display order
        /// </summary>
        public int DisplayOrder { get; set; }
        
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? ModifiedDate { get; set; }
        
        // Navigation properties
        public virtual ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();
    }
}
