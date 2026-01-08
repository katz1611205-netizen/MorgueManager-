using MorgueManager.Core.Common;
using MorgueManager.Core.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MorgueManager.Core.Interfaces.Services
{
    public interface IStorageService
    {
        Task<ServiceResult<List<StorageSimpleDto>>> GetAvailableStoragesAsync();
        Task<ServiceResult<List<StorageMapDto>>> GetStorageMapAsync();
        Task<ServiceResult<bool>> ToggleMaintenanceAsync(int storageId, string reason);
        Task<ServiceResult<bool>> ConfirmCleaningAsync(int storageId);

        // Lịch sử ngăn lạnh
        Task<ServiceResult<List<StorageHistoryDto>>> GetStorageHistoryAsync(int storageId);

        // Cảnh báo quá hạn
        Task<ServiceResult<List<StorageAlertDto>>> GetOverdueAlertsAsync();

        // Thống kê
        Task<ServiceResult<StorageStatsDto>> GetStorageStatsAsync();

        // Đặt ngày đến hạn cho ngăn
        Task<ServiceResult<bool>> SetDeadlineAsync(int storageId, int deadlineDays);
    }
}