using MorgueManager.Core.Common;
using MorgueManager.Core.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MorgueManager.Core.Interfaces.Services
{
    public interface ICorpseService
    {
        // Danh sách
        Task<ServiceResult<List<CorpseDto>>> GetAllCorpsesAsync(string? keyword = null);
        
        /// <summary>
        /// Lấy danh sách với bộ lọc nâng cao
        /// </summary>
        Task<ServiceResult<List<CorpseDto>>> GetFilteredCorpsesAsync(CorpseFilterRequest filter);

        // CRUD
        Task<ServiceResult<int>> CreateCorpseAsync(CreateCorpseRequest request);
        Task<ServiceResult<CorpseDetailDto>> GetCorpseDetailAsync(int id);
        
        /// <summary>
        /// Cập nhật thông tin thi thể
        /// </summary>
        Task<ServiceResult<bool>> UpdateCorpseAsync(UpdateCorpseRequest request);
        
        Task<ServiceResult<bool>> HandoverCorpseAsync(int id);
        Task<ServiceResult<bool>> DeleteCorpseAsync(int id);

        /// <summary>
        /// Chuyển ngăn lưu trữ
        /// </summary>
        Task<ServiceResult<bool>> TransferStorageAsync(TransferStorageRequest request);
        
        /// <summary>
        /// Chuyển ngăn lưu trữ (overload for drag and drop)
        /// </summary>
        Task<ServiceResult<bool>> TransferStorageAsync(int corpseId, int newStorageId);

        /// <summary>
        /// Lấy thống kê nhanh cho danh sách
        /// </summary>
        Task<ServiceResult<CorpseStatsDto>> GetCorpseStatsAsync();
    }
}