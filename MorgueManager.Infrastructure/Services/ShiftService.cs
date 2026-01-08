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
    public class ShiftService : IShiftService
    {
        private readonly MorgueDbContext _context;
        
        public ShiftService(MorgueDbContext context)
        {
            _context = context;
        }
        
        #region Shift CRUD
        
        public async Task<ServiceResult<List<Shift>>> GetAllShiftsAsync()
        {
            try
            {
                var shifts = await _context.Shifts
                    .Where(s => s.IsActive)
                    .OrderBy(s => s.DisplayOrder)
                    .ToListAsync();
                    
                return ServiceResult<List<Shift>>.Ok(shifts);
            }
            catch (Exception ex)
            {
                return ServiceResult<List<Shift>>.Fail($"L?i khi l?y danh sách ca: {ex.Message}");
            }
        }
        
        public async Task<ServiceResult<Shift>> GetShiftByIdAsync(int shiftId)
        {
            try
            {
                var shift = await _context.Shifts.FindAsync(shiftId);
                
                if (shift == null)
                    return ServiceResult<Shift>.Fail("Không tìm th?y ca tr?c");
                    
                return ServiceResult<Shift>.Ok(shift);
            }
            catch (Exception ex)
            {
                return ServiceResult<Shift>.Fail($"L?i: {ex.Message}");
            }
        }
        
        public async Task<ServiceResult<Shift>> CreateShiftAsync(Shift shift)
        {
            try
            {
                _context.Shifts.Add(shift);
                await _context.SaveChangesAsync();
                
                return ServiceResult<Shift>.Ok(shift, "T?o ca tr?c thành công");
            }
            catch (Exception ex)
            {
                return ServiceResult<Shift>.Fail($"L?i khi t?o ca: {ex.Message}");
            }
        }
        
        public async Task<ServiceResult<Shift>> UpdateShiftAsync(Shift shift)
        {
            try
            {
                _context.Entry(shift).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                
                return ServiceResult<Shift>.Ok(shift, "C?p nh?t ca tr?c thành công");
            }
            catch (Exception ex)
            {
                return ServiceResult<Shift>.Fail($"L?i khi c?p nh?t: {ex.Message}");
            }
        }
        
        public async Task<ServiceResult<bool>> DeleteShiftAsync(int shiftId)
        {
            try
            {
                var shift = await _context.Shifts.FindAsync(shiftId);
                if (shift == null)
                    return ServiceResult<bool>.Fail("Không tìm th?y ca tr?c");
                
                shift.IsActive = false;
                await _context.SaveChangesAsync();
                
                return ServiceResult<bool>.Ok(true, "Xóa ca tr?c thành công");
            }
            catch (Exception ex)
            {
                return ServiceResult<bool>.Fail($"L?i khi xóa: {ex.Message}");
            }
        }
        
        #endregion
        
        #region Schedule CRUD
        
        public async Task<ServiceResult<ScheduleDto>> CreateScheduleAsync(CreateScheduleRequest request, int createdBy)
        {
            try
            {
                // Validate user availability
                var availability = await IsUserAvailableAsync(request.UserId, request.Date, request.ShiftId);
                if (!availability.Success || !availability.Data)
                {
                    return ServiceResult<ScheduleDto>.Fail("Nhân viên dã có l?ch tr?c trong th?i gian này");
                }
                
                var schedule = new Schedule
                {
                    UserId = request.UserId,
                    ShiftId = request.ShiftId,
                    Date = request.Date,
                    SubstituteUserId = request.SubstituteUserId,
                    Notes = request.Notes,
                    Status = ScheduleStatus.Scheduled,
                    CreatedBy = createdBy,
                    CreatedDate = DateTime.Now
                };
                
                _context.Schedules.Add(schedule);
                await _context.SaveChangesAsync();
                
                var dto = await MapToScheduleDtoAsync(schedule);
                return ServiceResult<ScheduleDto>.Ok(dto, "T?o l?ch tr?c thành công");
            }
            catch (Exception ex)
            {
                return ServiceResult<ScheduleDto>.Fail($"L?i khi t?o l?ch: {ex.Message}");
            }
        }
        
        public async Task<ServiceResult<ScheduleDto>> GetScheduleByIdAsync(int scheduleId)
        {
            try
            {
                var schedule = await _context.Schedules
                    .Include(s => s.User)
                    .Include(s => s.Shift)
                    .Include(s => s.SubstituteUser)
                    .FirstOrDefaultAsync(s => s.ScheduleId == scheduleId);
                
                if (schedule == null)
                    return ServiceResult<ScheduleDto>.Fail("Không tìm th?y l?ch tr?c");
                
                var dto = await MapToScheduleDtoAsync(schedule);
                return ServiceResult<ScheduleDto>.Ok(dto);
            }
            catch (Exception ex)
            {
                return ServiceResult<ScheduleDto>.Fail($"L?i: {ex.Message}");
            }
        }
        
        public async Task<ServiceResult<List<ScheduleDto>>> GetSchedulesByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            try
            {
                var schedules = await _context.Schedules
                    .Include(s => s.User)
                    .Include(s => s.Shift)
                    .Include(s => s.SubstituteUser)
                    .Where(s => s.Date >= startDate && s.Date <= endDate)
                    .OrderBy(s => s.Date)
                    .ThenBy(s => s.Shift.StartTime)
                    .ToListAsync();
                
                var dtos = new List<ScheduleDto>();
                foreach (var schedule in schedules)
                {
                    dtos.Add(await MapToScheduleDtoAsync(schedule));
                }
                
                return ServiceResult<List<ScheduleDto>>.Ok(dtos);
            }
            catch (Exception ex)
            {
                return ServiceResult<List<ScheduleDto>>.Fail($"L?i: {ex.Message}");
            }
        }
        
        public async Task<ServiceResult<List<ScheduleDto>>> GetTodaySchedulesAsync()
        {
            return await GetSchedulesByDateAsync(DateTime.Today);
        }
        
        public async Task<ServiceResult<List<ScheduleDto>>> GetSchedulesByDateAsync(DateTime date)
        {
            return await GetSchedulesByDateRangeAsync(date.Date, date.Date);
        }
        
        public async Task<ServiceResult<List<ScheduleDto>>> GetSchedulesByUserAsync(int userId, DateTime? startDate = null, DateTime? endDate = null)
        {
            try
            {
                var query = _context.Schedules
                    .Include(s => s.User)
                    .Include(s => s.Shift)
                    .Where(s => s.UserId == userId);
                
                if (startDate.HasValue)
                    query = query.Where(s => s.Date >= startDate.Value);
                    
                if (endDate.HasValue)
                    query = query.Where(s => s.Date <= endDate.Value);
                
                var schedules = await query
                    .OrderBy(s => s.Date)
                    .ThenBy(s => s.Shift.StartTime)
                    .ToListAsync();
                
                var dtos = new List<ScheduleDto>();
                foreach (var schedule in schedules)
                {
                    dtos.Add(await MapToScheduleDtoAsync(schedule));
                }
                
                return ServiceResult<List<ScheduleDto>>.Ok(dtos);
            }
            catch (Exception ex)
            {
                return ServiceResult<List<ScheduleDto>>.Fail($"L?i: {ex.Message}");
            }
        }
        
        #endregion
        
        #region Check-in/Check-out
        
        public async Task<ServiceResult<ScheduleDto>> CheckInAsync(CheckInOutRequest request)
        {
            try
            {
                var schedule = await _context.Schedules
                    .Include(s => s.Shift)
                    .Include(s => s.User)
                    .FirstOrDefaultAsync(s => s.ScheduleId == request.ScheduleId);
                
                if (schedule == null)
                    return ServiceResult<ScheduleDto>.Fail("Không tìm th?y l?ch tr?c");
                
                if (schedule.CheckInTime.HasValue)
                    return ServiceResult<ScheduleDto>.Fail("Ðã check-in tru?c dó");
                
                schedule.CheckInTime = request.Timestamp;
                schedule.Status = ScheduleStatus.InProgress;
                
                if (!string.IsNullOrEmpty(request.Notes))
                    schedule.Notes = request.Notes;
                
                // Log activity
                await LogActivityAsync(new LogShiftActivityRequest
                {
                    ScheduleId = schedule.ScheduleId,
                    ActivityType = (int)ActivityType.CheckIn,
                    Details = "Check-in ca tr?c",
                    Notes = request.Notes
                });
                
                await _context.SaveChangesAsync();
                
                var dto = await MapToScheduleDtoAsync(schedule);
                return ServiceResult<ScheduleDto>.Ok(dto, "Check-in thành công");
            }
            catch (Exception ex)
            {
                return ServiceResult<ScheduleDto>.Fail($"L?i check-in: {ex.Message}");
            }
        }
        
        public async Task<ServiceResult<ScheduleDto>> CheckOutAsync(CheckInOutRequest request)
        {
            try
            {
                var schedule = await _context.Schedules
                    .Include(s => s.Shift)
                    .Include(s => s.User)
                    .FirstOrDefaultAsync(s => s.ScheduleId == request.ScheduleId);
                
                if (schedule == null)
                    return ServiceResult<ScheduleDto>.Fail("Không tìm th?y l?ch tr?c");
                
                if (!schedule.CheckInTime.HasValue)
                    return ServiceResult<ScheduleDto>.Fail("Chua check-in");
                
                if (schedule.CheckOutTime.HasValue)
                    return ServiceResult<ScheduleDto>.Fail("Ðã check-out tru?c dó");
                
                schedule.CheckOutTime = request.Timestamp;
                schedule.Status = ScheduleStatus.Completed;
                
                // Log activity
                await LogActivityAsync(new LogShiftActivityRequest
                {
                    ScheduleId = schedule.ScheduleId,
                    ActivityType = (int)ActivityType.CheckOut,
                    Details = "Check-out ca tr?c",
                    Notes = request.Notes
                });
                
                await _context.SaveChangesAsync();
                
                var dto = await MapToScheduleDtoAsync(schedule);
                return ServiceResult<ScheduleDto>.Ok(dto, "Check-out thành công");
            }
            catch (Exception ex)
            {
                return ServiceResult<ScheduleDto>.Fail($"L?i check-out: {ex.Message}");
            }
        }
        
        public async Task<ServiceResult<ScheduleDto>> GetCurrentShiftAsync(int userId)
        {
            try
            {
                var now = DateTime.Now;
                var today = now.Date;
                
                var schedule = await _context.Schedules
                    .Include(s => s.Shift)
                    .Include(s => s.User)
                    .Where(s => s.UserId == userId && 
                                s.Date == today && 
                                s.CheckInTime.HasValue && 
                                !s.CheckOutTime.HasValue)
                    .FirstOrDefaultAsync();
                
                if (schedule == null)
                    return ServiceResult<ScheduleDto>.Fail("Không có ca tr?c hi?n t?i");
                
                var dto = await MapToScheduleDtoAsync(schedule);
                return ServiceResult<ScheduleDto>.Ok(dto);
            }
            catch (Exception ex)
            {
                return ServiceResult<ScheduleDto>.Fail($"L?i: {ex.Message}");
            }
        }
        
        #endregion
        
        #region Activity Logging
        
        public async Task<ServiceResult<ShiftActivity>> LogActivityAsync(LogShiftActivityRequest request)
        {
            try
            {
                var activity = new ShiftActivity
                {
                    ScheduleId = request.ScheduleId,
                    ActivityType = (ActivityType)request.ActivityType,
                    Details = request.Details,
                    CorpseId = request.CorpseId,
                    LocationCode = request.LocationCode,
                    DurationMinutes = request.DurationMinutes,
                    Notes = request.Notes,
                    IsCritical = request.IsCritical,
                    Timestamp = DateTime.Now
                };
                
                _context.ShiftActivities.Add(activity);
                
                // Update schedule activity count
                var schedule = await _context.Schedules.FindAsync(request.ScheduleId);
                if (schedule != null)
                {
                    schedule.TotalActivities++;
                    
                    if (request.ActivityType == (int)ActivityType.ReportIssue)
                        schedule.IssuesReported++;
                }
                
                await _context.SaveChangesAsync();
                
                return ServiceResult<ShiftActivity>.Ok(activity, "Ghi nh?n ho?t d?ng thành công");
            }
            catch (Exception ex)
            {
                return ServiceResult<ShiftActivity>.Fail($"L?i khi ghi log: {ex.Message}");
            }
        }
        
        public async Task<ServiceResult<List<ShiftActivity>>> GetShiftActivitiesAsync(int scheduleId)
        {
            try
            {
                var activities = await _context.ShiftActivities
                    .Where(a => a.ScheduleId == scheduleId)
                    .OrderBy(a => a.Timestamp)
                    .ToListAsync();
                
                return ServiceResult<List<ShiftActivity>>.Ok(activities);
            }
            catch (Exception ex)
            {
                return ServiceResult<List<ShiftActivity>>.Fail($"L?i: {ex.Message}");
            }
        }
        
        #endregion
        
        #region Statistics
        
        public async Task<ServiceResult<ShiftStatsDto>> GetShiftStatsAsync(int scheduleId)
        {
            try
            {
                var schedule = await _context.Schedules
                    .Include(s => s.Shift)
                    .Include(s => s.User)
                    .Include(s => s.ShiftActivities)
                    .FirstOrDefaultAsync(s => s.ScheduleId == scheduleId);
                
                if (schedule == null)
                    return ServiceResult<ShiftStatsDto>.Fail("Không tìm th?y l?ch tr?c");
                
                var activities = schedule.ShiftActivities.ToList();
                
                var stats = new ShiftStatsDto
                {
                    ScheduleId = schedule.ScheduleId,
                    ShiftName = schedule.Shift.ShiftName,
                    Date = schedule.Date,
                    UserName = schedule.User.FullName,
                    TotalActivities = schedule.TotalActivities,
                    ReceiveCount = activities.Count(a => a.ActivityType == ActivityType.ReceiveCorpse),
                    HandoverCount = activities.Count(a => a.ActivityType == ActivityType.HandoverCorpse),
                    TransferCount = activities.Count(a => a.ActivityType == ActivityType.TransferStorage),
                    IssuesCount = schedule.IssuesReported,
                    Status = schedule.Status.ToString()
                };
                
                if (schedule.CheckInTime.HasValue && schedule.CheckOutTime.HasValue)
                {
                    stats.ActualDuration = schedule.CheckOutTime.Value - schedule.CheckInTime.Value;
                }
                
                return ServiceResult<ShiftStatsDto>.Ok(stats);
            }
            catch (Exception ex)
            {
                return ServiceResult<ShiftStatsDto>.Fail($"L?i: {ex.Message}");
            }
        }
        
        public async Task<ServiceResult<List<ShiftStatsDto>>> GetWeeklyStatsAsync(DateTime startDate)
        {
            var endDate = startDate.AddDays(7);
            var schedules = await GetSchedulesByDateRangeAsync(startDate, endDate);
            
            if (!schedules.Success)
                return ServiceResult<List<ShiftStatsDto>>.Fail(schedules.Message);
            
            var statsList = new List<ShiftStatsDto>();
            foreach (var schedule in schedules.Data!)
            {
                var stats = await GetShiftStatsAsync(schedule.ScheduleId);
                if (stats.Success)
                    statsList.Add(stats.Data!);
            }
            
            return ServiceResult<List<ShiftStatsDto>>.Ok(statsList);
        }
        
        public async Task<ServiceResult<Dictionary<string, int>>> GetActivitySummaryAsync(int scheduleId)
        {
            try
            {
                var activities = await _context.ShiftActivities
                    .Where(a => a.ScheduleId == scheduleId)
                    .ToListAsync();
                
                var summary = activities
                    .GroupBy(a => a.ActivityType.ToString())
                    .ToDictionary(g => g.Key, g => g.Count());
                
                return ServiceResult<Dictionary<string, int>>.Ok(summary);
            }
            catch (Exception ex)
            {
                return ServiceResult<Dictionary<string, int>>.Fail($"L?i: {ex.Message}");
            }
        }
        
        #endregion
        
        #region Validation
        
        public async Task<ServiceResult<bool>> IsUserAvailableAsync(int userId, DateTime date, int shiftId)
        {
            try
            {
                var exists = await _context.Schedules
                    .AnyAsync(s => s.UserId == userId && 
                                   s.Date == date.Date && 
                                   s.ShiftId == shiftId &&
                                   s.Status != ScheduleStatus.Cancelled);
                
                return ServiceResult<bool>.Ok(!exists);
            }
            catch (Exception ex)
            {
                return ServiceResult<bool>.Fail($"L?i: {ex.Message}");
            }
        }
        
        public async Task<ServiceResult<bool>> HasConflictingScheduleAsync(int userId, DateTime date, int shiftId)
        {
            return await IsUserAvailableAsync(userId, date, shiftId);
        }
        
        #endregion
        
        #region Helper Methods
        
        private async Task<ScheduleDto> MapToScheduleDtoAsync(Schedule schedule)
        {
            // Ensure navigation properties are loaded
            if (schedule.Shift == null)
            {
                await _context.Entry(schedule).Reference(s => s.Shift).LoadAsync();
            }
            if (schedule.User == null)
            {
                await _context.Entry(schedule).Reference(s => s.User).LoadAsync();
            }
            
            return new ScheduleDto
            {
                ScheduleId = schedule.ScheduleId,
                UserId = schedule.UserId,
                UserName = schedule.User?.Username ?? "",
                UserFullName = schedule.User?.FullName ?? "",
                ShiftId = schedule.ShiftId,
                ShiftName = schedule.Shift?.ShiftName ?? "",
                ShiftIcon = schedule.Shift?.Icon ?? "??",
                ShiftStartTime = schedule.Shift?.StartTime ?? TimeSpan.Zero,
                ShiftEndTime = schedule.Shift?.EndTime ?? TimeSpan.Zero,
                Date = schedule.Date,
                Status = schedule.Status.ToString(),
                StatusCode = (int)schedule.Status,
                SubstituteUserId = schedule.SubstituteUserId,
                SubstituteUserName = schedule.SubstituteUser?.FullName,
                CheckInTime = schedule.CheckInTime,
                CheckOutTime = schedule.CheckOutTime,
                TotalActivities = schedule.TotalActivities,
                IssuesReported = schedule.IssuesReported,
                Notes = schedule.Notes,
                ColorCode = schedule.Shift?.ColorCode ?? "#4F46E5"
            };
        }
        
        #endregion
        
        #region Not Implemented Yet
        
        public Task<ServiceResult<ScheduleDto>> UpdateScheduleAsync(UpdateScheduleRequest request, int modifiedBy)
        {
            throw new NotImplementedException("Will implement in Phase 2");
        }
        
        public Task<ServiceResult<bool>> DeleteScheduleAsync(int scheduleId)
        {
            throw new NotImplementedException("Will implement in Phase 2");
        }
        
        public Task<ServiceResult<List<ScheduleDto>>> GenerateWeeklyScheduleAsync(DateTime startDate, List<int> userIds)
        {
            throw new NotImplementedException("Will implement in Phase 3");
        }
        
        #region Reports & Analytics
        
        public async Task<ServiceResult<ShiftPerformanceReportDto>> GetShiftPerformanceReportAsync(DateTime startDate, DateTime endDate)
        {
            try
            {
                var schedules = await _context.Schedules
                    .Include(s => s.Shift)
                    .Include(s => s.User)
                    .Include(s => s.ShiftActivities)
                    .Where(s => s.Date >= startDate && s.Date <= endDate)
                    .ToListAsync();

                var report = new ShiftPerformanceReportDto
                {
                    StartDate = startDate,
                    EndDate = endDate,
                    TotalShifts = schedules.Count,
                    CompletedShifts = schedules.Count(s => s.Status == ScheduleStatus.Completed),
                    CancelledShifts = schedules.Count(s => s.Status == ScheduleStatus.Cancelled),
                    NoShowShifts = schedules.Count(s => s.Status == ScheduleStatus.NoShow),
                    TotalActivities = schedules.Sum(s => s.TotalActivities),
                    TotalIssues = schedules.Sum(s => s.IssuesReported),
                    CriticalIssues = schedules.SelectMany(s => s.ShiftActivities).Count(a => a.IsCritical)
                };

                // Calculate durations
                var completedWithTimes = schedules.Where(s => s.CheckInTime.HasValue && s.CheckOutTime.HasValue).ToList();
                if (completedWithTimes.Any())
                {
                    report.TotalWorkDuration = TimeSpan.FromMinutes(completedWithTimes.Sum(s => (s.CheckOutTime!.Value - s.CheckInTime!.Value).TotalMinutes));
                    report.AverageShiftDuration = TimeSpan.FromMinutes(report.TotalWorkDuration.TotalMinutes / completedWithTimes.Count);
                }

                // Employee performances
                var employeeGroups = schedules.GroupBy(s => s.UserId);
                foreach (var group in employeeGroups)
                {
                    var empSchedules = group.ToList();
                    report.EmployeePerformances.Add(new EmployeeShiftPerformanceDto
                    {
                        UserId = group.Key,
                        UserFullName = empSchedules.First().User.FullName,
                        TotalShifts = empSchedules.Count,
                        CompletedShifts = empSchedules.Count(s => s.Status == ScheduleStatus.Completed),
                        NoShows = empSchedules.Count(s => s.Status == ScheduleStatus.NoShow),
                        TotalActivities = empSchedules.Sum(s => s.TotalActivities),
                        IssuesReported = empSchedules.Sum(s => s.IssuesReported)
                    });
                }

                return ServiceResult<ShiftPerformanceReportDto>.Ok(report);
            }
            catch (Exception ex)
            {
                return ServiceResult<ShiftPerformanceReportDto>.Fail($"Lỗi: {ex.Message}");
            }
        }

        public async Task<ServiceResult<OvertimeReportDto>> GetOvertimeReportAsync(DateTime startDate, DateTime endDate)
        {
            try
            {
                var schedules = await _context.Schedules
                    .Include(s => s.Shift)
                    .Include(s => s.User)
                    .Where(s => s.Date >= startDate && s.Date <= endDate && 
                                s.CheckInTime.HasValue && s.CheckOutTime.HasValue)
                    .ToListAsync();

                var overtimeSchedules = schedules.Where(s =>
                {
                    var actualDuration = s.CheckOutTime!.Value - s.CheckInTime!.Value;
                    var plannedDuration = TimeSpan.FromHours(s.Shift.DurationHours);
                    return actualDuration > plannedDuration;
                }).ToList();

                var report = new OvertimeReportDto
                {
                    StartDate = startDate,
                    EndDate = endDate,
                    TotalOvertimeShifts = overtimeSchedules.Count,
                    TotalOvertimeDuration = TimeSpan.FromMinutes(overtimeSchedules.Sum(s =>
                    {
                        var actual = s.CheckOutTime!.Value - s.CheckInTime!.Value;
                        var planned = TimeSpan.FromHours(s.Shift.DurationHours);
                        return (actual - planned).TotalMinutes;
                    }))
                };

                return ServiceResult<OvertimeReportDto>.Ok(report);
            }
            catch (Exception ex)
            {
                return ServiceResult<OvertimeReportDto>.Fail($"Lỗi: {ex.Message}");
            }
        }

        public async Task<ServiceResult<ShiftAttendanceReportDto>> GetAttendanceReportAsync(DateTime startDate, DateTime endDate)
        {
            try
            {
                var schedules = await _context.Schedules
                    .Include(s => s.User)
                    .Include(s => s.Shift)
                    .Where(s => s.Date >= startDate && s.Date <= endDate)
                    .ToListAsync();

                var report = new ShiftAttendanceReportDto
                {
                    StartDate = startDate,
                    EndDate = endDate,
                    TotalScheduledShifts = schedules.Count,
                    OnTimeCheckIns = schedules.Count(s => s.CheckInTime.HasValue && 
                        s.CheckInTime.Value.TimeOfDay <= s.Shift.StartTime.Add(TimeSpan.FromMinutes(15))),
                    LateCheckIns = schedules.Count(s => s.CheckInTime.HasValue && 
                        s.CheckInTime.Value.TimeOfDay > s.Shift.StartTime.Add(TimeSpan.FromMinutes(15))),
                    NoShows = schedules.Count(s => s.Status == ScheduleStatus.NoShow)
                };

                return ServiceResult<ShiftAttendanceReportDto>.Ok(report);
            }
            catch (Exception ex)
            {
                return ServiceResult<ShiftAttendanceReportDto>.Fail($"Lỗi: {ex.Message}");
            }
        }

        public async Task<ServiceResult<List<EmployeeShiftPerformanceDto>>> GetTopPerformersAsync(DateTime startDate, DateTime endDate, int top = 10)
        {
            try
            {
                var performanceReport = await GetShiftPerformanceReportAsync(startDate, endDate);
                if (!performanceReport.Success || performanceReport.Data == null)
                    return ServiceResult<List<EmployeeShiftPerformanceDto>>.Fail("Không thể tạo báo cáo");

                var topPerformers = performanceReport.Data.EmployeePerformances
                    .OrderByDescending(e => e.CompletedShifts)
                    .ThenBy(e => e.NoShows)
                    .ThenByDescending(e => e.TotalActivities)
                    .Take(top)
                    .ToList();

                return ServiceResult<List<EmployeeShiftPerformanceDto>>.Ok(topPerformers);
            }
            catch (Exception ex)
            {
                return ServiceResult<List<EmployeeShiftPerformanceDto>>.Fail($"Lỗi: {ex.Message}");
            }
        }

        #endregion
        
        #endregion
    }
}
