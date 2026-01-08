using Microsoft.EntityFrameworkCore;
using MorgueManager.Core.Common;
using MorgueManager.Core.DTOs;
using MorgueManager.Core.Enums;
using MorgueManager.Core.Interfaces.Services;
using MorgueManager.Infrastructure.Data;

namespace MorgueManager.Infrastructure.Services
{
    public class PublicStorageService : IPublicStorageService
    {
        private readonly MorgueDbContext _context;

        public PublicStorageService(MorgueDbContext context)
        {
            _context = context;
        }

        public async Task<ServiceResult<StoragePublicDto>> GetStorageByLocationCodeAsync(string locationCode)
        {
            try
            {
                // Tìm ng?n l?u tr? theo LocationCode
                var storage = await _context.Storages
                    .AsNoTracking()
                    .FirstOrDefaultAsync(s => s.LocationCode.ToUpper() == locationCode.ToUpper());

                if (storage == null)
                    return ServiceResult<StoragePublicDto>.Fail("Không tìm th?y ng?n l?u tr?.");

                // L?y config
                var warningConfig = await _context.SystemConfigs.FirstOrDefaultAsync(c => c.Key == "WarningThreshold");
                int warningDays = warningConfig != null && int.TryParse(warningConfig.Value, out int w) ? w : 30;

                // T?o DTO c? b?n
                var dto = new StoragePublicDto
                {
                    LocationCode = storage.LocationCode,
                    Zone = storage.Zone.ToString(),
                    LastUpdated = DateTime.Now.ToString("HH:mm dd/MM/yyyy")
                };

                // Xác ??nh tr?ng thái và màu s?c
                switch (storage.State)
                {
                    case StorageState.Available:
                        dto.Status = "Tr?ng - S?n sàng s? d?ng";
                        dto.StatusColor = "#10B981"; // Green
                        dto.IsOccupied = false;
                        break;

                    case StorageState.Maintenance:
                        dto.Status = "?ang b?o trì";
                        dto.StatusColor = "#F59E0B"; // Orange
                        dto.IsOccupied = false;
                        break;

                    case StorageState.PendingCleaning:
                        dto.Status = "Ch? v? sinh - Kh? khu?n";
                        dto.StatusColor = "#8B5CF6"; // Purple
                        dto.IsOccupied = false;
                        break;

                    case StorageState.Occupied:
                        dto.Status = "?ang s? d?ng";
                        dto.StatusColor = "#EF4444"; // Red
                        dto.IsOccupied = true;

                        // L?y thông tin thi th?
                        var corpse = await _context.Corpses
                            .AsNoTracking()
                            .FirstOrDefaultAsync(c => c.StorageId == storage.Id && 
                                                      c.Status == CorpseStatus.InStorage && 
                                                      !c.IsDeleted);

                        if (corpse != null)
                        {
                            var daysInStorage = Math.Max(1, (int)(DateTime.Now - corpse.ReceptionTime).TotalDays);
                            var isOverdue = daysInStorage > warningDays;

                            // Thông tin c? b?n
                            dto.OccupantName = corpse.FullName;
                            dto.Gender = corpse.Gender == Gender.Male ? "Nam" : "N?";
                            dto.Age = corpse.Age;
                            dto.ReceptionDate = corpse.ReceptionTime.ToString("HH:mm dd/MM/yyyy");
                            dto.DeathDate = corpse.DeathTime?.ToString("HH:mm dd/MM/yyyy");
                            dto.DaysInStorage = daysInStorage;
                            
                            // Thông tin chi ti?t - tách riêng t?ng tr??ng
                            dto.CauseOfDeath = corpse.CauseOfDeath;
                            dto.HealthTags = corpse.HealthTags;
                            dto.Notes = corpse.BelongingsInfo; // Ghi chú/Tài s?n
                            
                            // Hình ?nh nh?n d?ng
                            dto.ImagePath = corpse.AttachmentPaths;
                            
                            // Thông tin thân nhân
                            dto.RelativeName = corpse.RelativeName;
                            dto.RelativePhone = corpse.RelativePhone;
                            dto.RelativeAddress = corpse.RelativeAddress;
                            
                            // C?nh báo
                            dto.IsOverdue = isOverdue;

                            if (isOverdue)
                            {
                                dto.AlertMessage = $"?ã quá h?n l?u tr? {daysInStorage - warningDays} ngày!";
                                dto.StatusColor = "#DC2626"; // Dark red
                            }
                        }
                        break;
                }

                return ServiceResult<StoragePublicDto>.Ok(dto);
            }
            catch (Exception ex)
            {
                return ServiceResult<StoragePublicDto>.Fail("L?i: " + ex.Message);
            }
        }

        public async Task<ServiceResult<List<StorageMapItemDto>>> GetAllStoragesForMapAsync()
        {
            try
            {
                var storages = await _context.Storages
                    .AsNoTracking()
                    .OrderBy(s => s.LocationCode)
                    .Select(s => new StorageMapItemDto
                    {
                        LocationCode = s.LocationCode,
                        Zone = s.Zone.ToString(),
                        State = (int)s.State
                    })
                    .ToListAsync();

                return ServiceResult<List<StorageMapItemDto>>.Ok(storages);
            }
            catch (Exception ex)
            {
                return ServiceResult<List<StorageMapItemDto>>.Fail("L?i: " + ex.Message);
            }
        }
    }
}
