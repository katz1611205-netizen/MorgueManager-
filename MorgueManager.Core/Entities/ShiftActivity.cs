using System;

namespace MorgueManager.Core.Entities
{
    /// <summary>
    /// Represents an activity performed during a shift
    /// </summary>
    public class ShiftActivity
    {
        public int ActivityId { get; set; }
        
        /// <summary>
        /// Reference to the schedule
        /// </summary>
        public int ScheduleId { get; set; }
        
        /// <summary>
        /// Type of activity performed
        /// </summary>
        public ActivityType ActivityType { get; set; }
        
        /// <summary>
        /// Timestamp when activity occurred
        /// </summary>
        public DateTime Timestamp { get; set; } = DateTime.Now;
        
        /// <summary>
        /// Detailed description of the activity
        /// </summary>
        public string Details { get; set; } = string.Empty;
        
        /// <summary>
        /// Reference to corpse if activity is corpse-related
        /// </summary>
        public int? CorpseId { get; set; }
        
        /// <summary>
        /// Reference to storage location if applicable
        /// </summary>
        public string? LocationCode { get; set; }
        
        /// <summary>
        /// Duration of activity in minutes
        /// </summary>
        public int? DurationMinutes { get; set; }
        
        /// <summary>
        /// Additional notes
        /// </summary>
        public string? Notes { get; set; }
        
        /// <summary>
        /// Whether this is a critical/urgent activity
        /// </summary>
        public bool IsCritical { get; set; } = false;
        
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        
        // Navigation properties
        public virtual Schedule Schedule { get; set; } = null!;
        public virtual Corpse? Corpse { get; set; }
    }
    
    public enum ActivityType
    {
        CheckIn = 0,           // Check-in ca trực
        CheckOut = 1,          // Check-out ca trực
        ReceiveCorpse = 2,     // Tiếp nhận thi thể
        HandoverCorpse = 3,    // Bàn giao thi thể
        TransferStorage = 4,   // Chuyển ngăn
        CleanStorage = 5,      // Vệ sinh ngăn
        Maintenance = 6,       // Bảo trì
        ReportIssue = 7,       // Báo cáo sự cố
        UpdateRecord = 8,      // Cập nhật hồ sơ
        GenerateReport = 9,    // Tạo báo cáo
        EmergencyCall = 10,    // Xử lý khẩn cấp
        Other = 99             // Khác
    }
}
