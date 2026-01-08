using Microsoft.EntityFrameworkCore;
using MorgueManager.Core.Common;
using MorgueManager.Core.DTOs;
using MorgueManager.Core.Entities;
using MorgueManager.Core.Interfaces.Services;
using MorgueManager.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MorgueManager.Infrastructure.Services
{
    public class ActivityLogService : IActivityLogService
    {
        private readonly MorgueDbContext _context;
        private static int? _currentUserId;
        private static string _currentUserName = "System";

        public ActivityLogService(MorgueDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Thi?t l?p user hi?n t?i cho logging
        /// </summary>
        public static void SetCurrentUser(int? userId, string userName)
        {
            _currentUserId = userId;
            _currentUserName = userName ?? "System";
        }

        public async Task LogActivityAsync(CreateActivityLogRequest request)
        {
            try
            {
                var log = new ActivityLog
                {
                    ActionType = request.ActionType,
                    Description = request.Description,
                    EntityType = request.EntityType,
                    EntityId = request.EntityId,
                    OldValues = request.OldValues,
                    NewValues = request.NewValues,
                    UserId = _currentUserId,
                    UserName = _currentUserName,
                    ActionTime = DateTime.Now
                };

                _context.ActivityLogs.Add(log);
                await _context.SaveChangesAsync();
            }
            catch
            {
                // Không throw exception ?? không ?nh h??ng nghi?p v? chính
            }
        }

        public async Task<ServiceResult<List<ActivityLogDto>>> GetActivityLogsAsync(ActivityLogFilterRequest filter)
        {
            try
            {
                var query = _context.ActivityLogs.AsNoTracking().AsQueryable();

                // Apply filters
                if (!string.IsNullOrEmpty(filter.ActionType))
                    query = query.Where(x => x.ActionType == filter.ActionType);

                if (!string.IsNullOrEmpty(filter.EntityType))
                    query = query.Where(x => x.EntityType == filter.EntityType);

                if (filter.EntityId.HasValue)
                    query = query.Where(x => x.EntityId == filter.EntityId);

                if (filter.UserId.HasValue)
                    query = query.Where(x => x.UserId == filter.UserId);

                if (filter.FromDate.HasValue)
                    query = query.Where(x => x.ActionTime >= filter.FromDate.Value);

                if (filter.ToDate.HasValue)
                    query = query.Where(x => x.ActionTime <= filter.ToDate.Value.AddDays(1));

                // Paging
                var total = await query.CountAsync();
                var logs = await query
                    .OrderByDescending(x => x.ActionTime)
                    .Skip((filter.PageNumber - 1) * filter.PageSize)
                    .Take(filter.PageSize)
                    .Select(x => new ActivityLogDto
                    {
                        Id = x.Id,
                        ActionType = x.ActionType,
                        ActionTypeDisplay = GetActionTypeDisplay(x.ActionType),
                        Description = x.Description,
                        EntityType = x.EntityType,
                        EntityId = x.EntityId,
                        UserName = x.UserName,
                        ActionTime = x.ActionTime
                    })
                    .ToListAsync();

                return ServiceResult<List<ActivityLogDto>>.Ok(logs);
            }
            catch (Exception ex)
            {
                return ServiceResult<List<ActivityLogDto>>.Fail($"L?i: {ex.Message}");
            }
        }

        public async Task<ServiceResult<List<ActivityLogDto>>> GetEntityHistoryAsync(string entityType, int entityId)
        {
            try
            {
                var logs = await _context.ActivityLogs
                    .AsNoTracking()
                    .Where(x => x.EntityType == entityType && x.EntityId == entityId)
                    .OrderByDescending(x => x.ActionTime)
                    .Select(x => new ActivityLogDto
                    {
                        Id = x.Id,
                        ActionType = x.ActionType,
                        ActionTypeDisplay = GetActionTypeDisplay(x.ActionType),
                        Description = x.Description,
                        EntityType = x.EntityType,
                        EntityId = x.EntityId,
                        UserName = x.UserName,
                        ActionTime = x.ActionTime
                    })
                    .ToListAsync();

                return ServiceResult<List<ActivityLogDto>>.Ok(logs);
            }
            catch (Exception ex)
            {
                return ServiceResult<List<ActivityLogDto>>.Fail($"L?i: {ex.Message}");
            }
        }

        public async Task<ServiceResult<List<ActivityLogDto>>> GetRecentActivitiesAsync(int count = 20)
        {
            try
            {
                var logs = await _context.ActivityLogs
                    .AsNoTracking()
                    .OrderByDescending(x => x.ActionTime)
                    .Take(count)
                    .Select(x => new ActivityLogDto
                    {
                        Id = x.Id,
                        ActionType = x.ActionType,
                        ActionTypeDisplay = GetActionTypeDisplay(x.ActionType),
                        Description = x.Description,
                        EntityType = x.EntityType,
                        EntityId = x.EntityId,
                        UserName = x.UserName,
                        ActionTime = x.ActionTime
                    })
                    .ToListAsync();

                return ServiceResult<List<ActivityLogDto>>.Ok(logs);
            }
            catch (Exception ex)
            {
                return ServiceResult<List<ActivityLogDto>>.Fail($"L?i: {ex.Message}");
            }
        }

        private static string GetActionTypeDisplay(string actionType)
        {
            return actionType switch
            {
                "Create" => "?? T?o m?i",
                "Update" => "?? C?p nh?t",
                "Delete" => "??? Xóa",
                "Handover" => "?? Bàn giao",
                "Transfer" => "?? Chuy?n ng?n",
                "Export" => "?? Xu?t báo cáo",
                "Login" => "?? ??ng nh?p",
                "Logout" => "?? ??ng xu?t",
                _ => actionType
            };
        }
    }
}
