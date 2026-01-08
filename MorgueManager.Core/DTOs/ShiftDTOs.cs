using System;

namespace MorgueManager.Core.DTOs
{
    /// <summary>
    /// DTO for creating a new schedule
    /// </summary>
    public class CreateScheduleRequest
    {
        public int UserId { get; set; }
        public int ShiftId { get; set; }
        public DateTime Date { get; set; }
        public int? SubstituteUserId { get; set; }
        public string? Notes { get; set; }
    }
    
    /// <summary>
    /// DTO for updating schedule status
    /// </summary>
    public class UpdateScheduleRequest
    {
        public int ScheduleId { get; set; }
        public int Status { get; set; }
        public string? Notes { get; set; }
    }
    
    /// <summary>
    /// DTO for check-in/check-out
    /// </summary>
    public class CheckInOutRequest
    {
        public int ScheduleId { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public string? Notes { get; set; }
    }
    
    /// <summary>
    /// DTO for schedule display with full details
    /// </summary>
    public class ScheduleDto
    {
        public int ScheduleId { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string UserFullName { get; set; } = string.Empty;
        public int ShiftId { get; set; }
        public string ShiftName { get; set; } = string.Empty;
        public string ShiftIcon { get; set; } = string.Empty;
        public TimeSpan ShiftStartTime { get; set; }
        public TimeSpan ShiftEndTime { get; set; }
        public DateTime Date { get; set; }
        public string Status { get; set; } = string.Empty;
        public int StatusCode { get; set; }
        public int? SubstituteUserId { get; set; }
        public string? SubstituteUserName { get; set; }
        public DateTime? CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }
        public int TotalActivities { get; set; }
        public int IssuesReported { get; set; }
        public string? Notes { get; set; }
        public string ColorCode { get; set; } = "#4F46E5";
        
        // Calculated properties
        public bool IsToday => Date.Date == DateTime.Today;
        public bool IsPast => Date.Date < DateTime.Today;
        public bool IsFuture => Date.Date > DateTime.Today;
        public bool IsCheckedIn => CheckInTime.HasValue;
        public bool IsCheckedOut => CheckOutTime.HasValue;
        public string DisplayDate => Date.ToString("dd/MM/yyyy");
        public string DisplayShiftTime => $"{ShiftStartTime:hh\\:mm} - {ShiftEndTime:hh\\:mm}";
    }
    
    /// <summary>
    /// DTO for shift activity logging
    /// </summary>
    public class LogShiftActivityRequest
    {
        public int ScheduleId { get; set; }
        public int ActivityType { get; set; }
        public string Details { get; set; } = string.Empty;
        public int? CorpseId { get; set; }
        public string? LocationCode { get; set; }
        public int? DurationMinutes { get; set; }
        public string? Notes { get; set; }
        public bool IsCritical { get; set; } = false;
    }
    
    /// <summary>
    /// DTO for shift statistics
    /// </summary>
    public class ShiftStatsDto
    {
        public int ScheduleId { get; set; }
        public string ShiftName { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string UserName { get; set; } = string.Empty;
        public int TotalActivities { get; set; }
        public int ReceiveCount { get; set; }
        public int HandoverCount { get; set; }
        public int TransferCount { get; set; }
        public int IssuesCount { get; set; }
        public TimeSpan? ActualDuration { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
