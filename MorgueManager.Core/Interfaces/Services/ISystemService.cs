using MorgueManager.Core.Common;
using MorgueManager.Core.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MorgueManager.Core.Interfaces.Services
{
    /// <summary>
    /// Interface quản lý hệ thống tổng hợp
    /// </summary>
    public interface ISystemService
    {
        #region System Settings

        /// <summary>
        /// Lấy tất cả cấu hình hệ thống
        /// </summary>
        Task<ServiceResult<SystemSettingsFullDto>> GetSystemSettingsAsync();

        /// <summary>
        /// Cập nhật một cấu hình
        /// </summary>
        Task<ServiceResult<bool>> UpdateSettingAsync(string key, string value);

        /// <summary>
        /// Cập nhật nhiều cấu hình cùng lúc
        /// </summary>
        Task<ServiceResult<bool>> UpdateSettingsAsync(Dictionary<string, string> settings);

        #endregion

        #region Storage Management

        /// <summary>
        /// Lấy danh sách ngăn lạnh (admin view)
        /// </summary>
        Task<ServiceResult<List<StorageAdminDto>>> GetAllStoragesAdminAsync();

        /// <summary>
        /// Lấy thống kê theo Zone
        /// </summary>
        Task<ServiceResult<List<ZoneStatsDto>>> GetZoneStatsAsync();

        /// <summary>
        /// Thêm ngăn lạnh mới
        /// </summary>
        Task<ServiceResult<int>> CreateStorageAsync(CreateStorageRequest request);

        /// <summary>
        /// Cập nhật ngăn lạnh
        /// </summary>
        Task<ServiceResult<bool>> UpdateStorageAsync(UpdateStorageRequest request);

        /// <summary>
        /// Xóa ngăn lạnh (chỉ khi trống)
        /// </summary>
        Task<ServiceResult<bool>> DeleteStorageAsync(int id);

        #endregion

        #region Activity Logs

        /// <summary>
        /// Lấy danh sách nhật ký với filter
        /// </summary>
        Task<ServiceResult<List<ActivityLogDetailDto>>> GetActivityLogsAsync(ActivityLogFilterRequest filter);

        /// <summary>
        /// Lấy thống kê nhật ký
        /// </summary>
        Task<ServiceResult<ActivityLogStatsDto>> GetActivityLogStatsAsync();

        /// <summary>
        /// Xóa nhật ký cũ (theo số ngày)
        /// </summary>
        Task<ServiceResult<int>> CleanupOldLogsAsync(int olderThanDays);

        #endregion

        #region Backup & Restore

        /// <summary>
        /// Tạo bản sao lưu database
        /// </summary>
        Task<ServiceResult<BackupResultDto>> CreateBackupAsync(string? customPath = null);

        /// <summary>
        /// Lấy danh sách bản sao lưu
        /// </summary>
        Task<ServiceResult<List<BackupInfoDto>>> GetBackupListAsync();

        /// <summary>
        /// Khôi phục từ bản sao lưu
        /// </summary>
        Task<ServiceResult<bool>> RestoreBackupAsync(string backupPath);

        /// <summary>
        /// Xóa bản sao lưu
        /// </summary>
        Task<ServiceResult<bool>> DeleteBackupAsync(string backupPath);

        /// <summary>
        /// Xuất dữ liệu ra file (Excel/JSON)
        /// </summary>
        Task<ServiceResult<byte[]>> ExportDataAsync(string exportType, string format);

        /// <summary>
        /// Nhập dữ liệu từ file
        /// </summary>
        Task<ServiceResult<int>> ImportDataAsync(string importType, byte[] fileData);

        #endregion

        #region System Dashboard

        /// <summary>
        /// Lấy dashboard quản trị
        /// </summary>
        Task<ServiceResult<SystemDashboardDto>> GetSystemDashboardAsync();

        /// <summary>
        /// Kiểm tra health của hệ thống
        /// </summary>
        Task<ServiceResult<Dictionary<string, bool>>> HealthCheckAsync();

        #endregion
    }
}
