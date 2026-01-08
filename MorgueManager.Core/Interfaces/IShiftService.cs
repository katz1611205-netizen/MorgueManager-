using MorgueManager.Core.Common;
using MorgueManager.Core.DTOs;
using MorgueManager.Core.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MorgueManager.Core.Interfaces
{
    /// <summary>
    /// Service interface for shift management operations
    /// </summary>
    public interface IShiftService
    {
        // Shift CRUD
        Task<ServiceResult<List<Shift>>> GetAllShiftsAsync();
        Task<ServiceResult<Shift>> GetShiftByIdAsync(int shiftId);
        Task<ServiceResult<Shift>> CreateShiftAsync(Shift shift);
        Task<ServiceResult<Shift>> UpdateShiftAsync(Shift shift);
        Task<ServiceResult<bool>> DeleteShiftAsync(int shiftId);
        
        // Schedule CRUD
        Task<ServiceResult<ScheduleDto>> CreateScheduleAsync(CreateScheduleRequest request, int createdBy);
        Task<ServiceResult<ScheduleDto>> UpdateScheduleAsync(UpdateScheduleRequest request, int modifiedBy);
        Task<ServiceResult<bool>> DeleteScheduleAsync(int scheduleId);
        Task<ServiceResult<ScheduleDto>> GetScheduleByIdAsync(int scheduleId);
        Task<ServiceResult<List<ScheduleDto>>> GetSchedulesByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<ServiceResult<List<ScheduleDto>>> GetSchedulesByUserAsync(int userId, DateTime? startDate = null, DateTime? endDate = null);
        Task<ServiceResult<List<ScheduleDto>>> GetSchedulesByDateAsync(DateTime date);
        Task<ServiceResult<List<ScheduleDto>>> GetTodaySchedulesAsync();
        
        // Check-in/Check-out
        Task<ServiceResult<ScheduleDto>> CheckInAsync(CheckInOutRequest request);
        Task<ServiceResult<ScheduleDto>> CheckOutAsync(CheckInOutRequest request);
        Task<ServiceResult<ScheduleDto>> GetCurrentShiftAsync(int userId);
        
        // Activity logging
        Task<ServiceResult<ShiftActivity>> LogActivityAsync(LogShiftActivityRequest request);
        Task<ServiceResult<List<ShiftActivity>>> GetShiftActivitiesAsync(int scheduleId);
        
        // Statistics & Reports
        Task<ServiceResult<ShiftStatsDto>> GetShiftStatsAsync(int scheduleId);
        Task<ServiceResult<List<ShiftStatsDto>>> GetWeeklyStatsAsync(DateTime startDate);
        Task<ServiceResult<Dictionary<string, int>>> GetActivitySummaryAsync(int scheduleId);
        
        // Schedule validation
        Task<ServiceResult<bool>> IsUserAvailableAsync(int userId, DateTime date, int shiftId);
        Task<ServiceResult<bool>> HasConflictingScheduleAsync(int userId, DateTime date, int shiftId);
        
        // Auto-scheduling
        Task<ServiceResult<List<ScheduleDto>>> GenerateWeeklyScheduleAsync(DateTime startDate, List<int> userIds);
        
        // Reports & Analytics
        Task<ServiceResult<ShiftPerformanceReportDto>> GetShiftPerformanceReportAsync(DateTime startDate, DateTime endDate);
        Task<ServiceResult<OvertimeReportDto>> GetOvertimeReportAsync(DateTime startDate, DateTime endDate);
        Task<ServiceResult<ShiftAttendanceReportDto>> GetAttendanceReportAsync(DateTime startDate, DateTime endDate);
        Task<ServiceResult<List<EmployeeShiftPerformanceDto>>> GetTopPerformersAsync(DateTime startDate, DateTime endDate, int top = 10);
    }
}
