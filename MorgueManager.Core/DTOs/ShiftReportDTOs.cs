using System;
using System.Collections.Generic;

namespace MorgueManager.Core.DTOs
{
    /// <summary>
    /// DTO for shift performance report
    /// </summary>
    public class ShiftPerformanceReportDto
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TotalShifts { get; set; }
        public int CompletedShifts { get; set; }
        public int CancelledShifts { get; set; }
        public int NoShowShifts { get; set; }
        public double CompletionRate => TotalShifts > 0 ? (CompletedShifts * 100.0 / TotalShifts) : 0;
        public double AttendanceRate => TotalShifts > 0 ? ((TotalShifts - NoShowShifts) * 100.0 / TotalShifts) : 0;
        
        public int TotalActivities { get; set; }
        public int TotalIssues { get; set; }
        public int CriticalIssues { get; set; }
        public TimeSpan TotalWorkDuration { get; set; }
        public TimeSpan AverageShiftDuration { get; set; }
        
        public List<EmployeeShiftPerformanceDto> EmployeePerformances { get; set; } = new();
        public List<ShiftTypeStatDto> ShiftTypeStats { get; set; } = new();
        public Dictionary<string, int> ActivityBreakdown { get; set; } = new();
    }
    
    /// <summary>
    /// DTO for individual employee shift performance
    /// </summary>
    public class EmployeeShiftPerformanceDto
    {
        public int UserId { get; set; }
        public string UserFullName { get; set; } = string.Empty;
        public int TotalShifts { get; set; }
        public int CompletedShifts { get; set; }
        public int LateCheckIns { get; set; }
        public int NoShows { get; set; }
        public int TotalActivities { get; set; }
        public int IssuesReported { get; set; }
        public TimeSpan TotalDuration { get; set; }
        public double PerformanceScore { get; set; }
        public string PerformanceRating => PerformanceScore switch
        {
            >= 90 => "Xuất sắc",
            >= 80 => "Tốt",
            >= 70 => "Khá",
            >= 60 => "Trung bình",
            _ => "Cần cải thiện"
        };
    }
    
    /// <summary>
    /// DTO for shift type statistics
    /// </summary>
    public class ShiftTypeStatDto
    {
        public int ShiftId { get; set; }
        public string ShiftName { get; set; } = string.Empty;
        public string ShiftIcon { get; set; } = string.Empty;
        public int TotalSchedules { get; set; }
        public int CompletedSchedules { get; set; }
        public int AverageActivitiesPerShift { get; set; }
        public int TotalIssues { get; set; }
        public TimeSpan AverageDuration { get; set; }
    }
    
    /// <summary>
    /// DTO for overtime analysis
    /// </summary>
    public class OvertimeReportDto
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TotalOvertimeShifts { get; set; }
        public TimeSpan TotalOvertimeDuration { get; set; }
        public decimal TotalOvertimeCost { get; set; }
        public List<EmployeeOvertimeDto> EmployeeOvertimes { get; set; } = new();
    }
    
    /// <summary>
    /// DTO for employee overtime details
    /// </summary>
    public class EmployeeOvertimeDto
    {
        public int UserId { get; set; }
        public string UserFullName { get; set; } = string.Empty;
        public int OvertimeShifts { get; set; }
        public TimeSpan TotalOvertimeDuration { get; set; }
        public decimal OvertimeCost { get; set; }
        public List<OvertimeDetailDto> OvertimeDetails { get; set; } = new();
    }
    
    /// <summary>
    /// DTO for specific overtime instance
    /// </summary>
    public class OvertimeDetailDto
    {
        public int ScheduleId { get; set; }
        public DateTime Date { get; set; }
        public string ShiftName { get; set; } = string.Empty;
        public TimeSpan PlannedDuration { get; set; }
        public TimeSpan ActualDuration { get; set; }
        public TimeSpan OvertimeDuration { get; set; }
        public string Reason { get; set; } = string.Empty;
    }
    
    /// <summary>
    /// DTO for shift attendance report
    /// </summary>
    public class ShiftAttendanceReportDto
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TotalScheduledShifts { get; set; }
        public int OnTimeCheckIns { get; set; }
        public int LateCheckIns { get; set; }
        public int NoShows { get; set; }
        public double PunctualityRate => TotalScheduledShifts > 0 ? (OnTimeCheckIns * 100.0 / TotalScheduledShifts) : 0;
        public List<EmployeeAttendanceDto> EmployeeAttendances { get; set; } = new();
    }
    
    /// <summary>
    /// DTO for employee attendance details
    /// </summary>
    public class EmployeeAttendanceDto
    {
        public int UserId { get; set; }
        public string UserFullName { get; set; } = string.Empty;
        public int TotalShifts { get; set; }
        public int OnTimeCheckIns { get; set; }
        public int LateCheckIns { get; set; }
        public int NoShows { get; set; }
        public double PunctualityRate => TotalShifts > 0 ? (OnTimeCheckIns * 100.0 / TotalShifts) : 0;
    }
}
