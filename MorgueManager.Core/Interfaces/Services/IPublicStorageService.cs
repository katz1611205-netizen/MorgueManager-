using MorgueManager.Core.Common;
using MorgueManager.Core.DTOs;

namespace MorgueManager.Core.Interfaces.Services
{
    public interface IPublicStorageService
    {
        Task<ServiceResult<StoragePublicDto>> GetStorageByLocationCodeAsync(string locationCode);
        Task<ServiceResult<List<StorageMapItemDto>>> GetAllStoragesForMapAsync();
    }
}
