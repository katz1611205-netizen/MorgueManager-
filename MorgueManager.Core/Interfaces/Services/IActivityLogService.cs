using MorgueManager.Core.Common;
using MorgueManager.Core.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MorgueManager.Core.Interfaces.Services
{
    /// <summary>
    /// Service qu?n lý l?ch s? ho?t ??ng
    /// </summary>
    public interface IActivityLogService
    {
        /// <summary>
        /// Ghi log ho?t ??ng
        /// </summary>
        Task LogActivityAsync(CreateActivityLogRequest request);

        /// <summary>
        /// L?y danh sách l?ch s? theo b? l?c
        /// </summary>
        Task<ServiceResult<List<ActivityLogDto>>> GetActivityLogsAsync(ActivityLogFilterRequest filter);

        /// <summary>
        /// L?y l?ch s? c?a m?t entity c? th?
        /// </summary>
        Task<ServiceResult<List<ActivityLogDto>>> GetEntityHistoryAsync(string entityType, int entityId);

        /// <summary>
        /// L?y l?ch s? ho?t ??ng g?n ?ây
        /// </summary>
        Task<ServiceResult<List<ActivityLogDto>>> GetRecentActivitiesAsync(int count = 20);
    }
}
