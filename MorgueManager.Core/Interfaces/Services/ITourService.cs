using MorgueManager.Core.Common;
using MorgueManager.Core.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MorgueManager.Core.Interfaces.Services
{
    /// <summary>
    /// Service interface cho Product Tour functionality
    /// </summary>
    public interface ITourService
    {
        /// <summary>
        /// Lấy tour configuration cho module
        /// </summary>
        Task<ServiceResult<TourDto>> GetModuleTourAsync(string moduleName);

        /// <summary>
        /// Lấy tất cả tours có trong hệ thống
        /// </summary>
        Task<ServiceResult<List<TourDto>>> GetAllToursAsync();

        /// <summary>
        /// Lấy progress của user cho module cụ thể
        /// </summary>
        Task<ServiceResult<UserTourProgressDto>> GetUserProgressAsync(int userId, string moduleName);

        /// <summary>
        /// Lấy tất cả progress của user
        /// </summary>
        Task<ServiceResult<List<UserTourProgressDto>>> GetAllUserProgressAsync(int userId);

        /// <summary>
        /// Bắt đầu tour cho user
        /// </summary>
        Task<ServiceResult<TourResponse>> StartTourAsync(int userId, StartTourRequest request);

        /// <summary>
        /// Cập nhật progress của user
        /// </summary>
        Task<ServiceResult<bool>> UpdateProgressAsync(int userId, UpdateTourProgressRequest request);

        /// <summary>
        /// Đánh dấu tour đã hoàn thành
        /// </summary>
        Task<ServiceResult<bool>> MarkTourCompletedAsync(int userId, string moduleName);

        /// <summary>
        /// Skip tour và đánh dấu không hiển thị lại
        /// </summary>
        Task<ServiceResult<bool>> SkipTourAsync(int userId, string moduleName, bool neverShowAgain = false);

        /// <summary>
        /// Reset tour cho user
        /// </summary>
        Task<ServiceResult<bool>> ResetTourAsync(int userId, ResetTourRequest request);

        /// <summary>
        /// Kiểm tra xem có nên hiển thị tour không
        /// </summary>
        Task<ServiceResult<bool>> ShouldShowTourAsync(int userId, string moduleName);

        /// <summary>
        /// Lấy statistics cho admin
        /// </summary>
        Task<ServiceResult<TourStatisticsDto>> GetTourStatisticsAsync(string moduleName);

        /// <summary>
        /// Lấy statistics cho tất cả modules
        /// </summary>
        Task<ServiceResult<List<TourStatisticsDto>>> GetAllTourStatisticsAsync();
    }
}
