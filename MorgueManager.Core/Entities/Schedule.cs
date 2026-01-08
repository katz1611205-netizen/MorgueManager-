using System;
using System.Collections.Generic;

namespace MorgueManager.Core.Entities
{
    /// <summary>
    /// Represents a schedule assignment for an employee
    /// </summary>
    public class Schedule
    {
        public int ScheduleId { get; set; }
        
        /// <summary>
        /// Employee assigned to this shift
        /// </summary>
        public int UserId { get; set; }
        
        /// <summary>
        /// Shift type (morning, afternoon, night)
        /// </summary>
        public int ShiftId { get; set; }
        
        /// <summary>
        /// Date of the shift
        /// </summary>
        public DateTime Date { get; set; }
        
        /// <summary>
        /// Status: Scheduled, Confirmed, Completed, Cancelled, NoShow
        /// </summary>
        public ScheduleStatus Status { get; set; } = ScheduleStatus.Scheduled;
        
        /// <summary>
        /// Substitute employee (if original employee cannot attend)
        /// </summary>
        public int? SubstituteUserId { get; set; }
        
        /// <summary>
        /// Reason for substitution
        /// </summary>
        public string? SubstituteReason { get; set; }
        
        /// <summary>
        /// Check-in time (actual)
        /// </summary>
        public DateTime? CheckInTime { get; set; }
        
        /// <summary>
        /// Check-out time (actual)
        /// </summary>
        public DateTime? CheckOutTime { get; set; }
        
        /// <summary>
        /// Total activities performed during shift
        /// </summary>
        public int TotalActivities { get; set; } = 0;
        
        /// <summary>
        /// Notes or remarks for this schedule
        /// </summary>
        public string? Notes { get; set; }
        
        /// <summary>
        /// Issues reported during shift
        /// </summary>
        public int IssuesReported { get; set; } = 0;
        
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }
        
        // Navigation properties
        public virtual AppUser User { get; set; } = null!;
        public virtual AppUser? SubstituteUser { get; set; }
        public virtual Shift Shift { get; set; } = null!;
        public virtual ICollection<ShiftActivity> ShiftActivities { get; set; } = new List<ShiftActivity>();
    }
    
    public enum ScheduleStatus
    {
        Scheduled = 0,    // Đã lên lịch
        Confirmed = 1,    // Đã xác nhận
        InProgress = 2,   // Đang trực
        Completed = 3,    // Hoàn thành
        Cancelled = 4,    // Đã hủy
        NoShow = 5        // Không đến
    }
}
