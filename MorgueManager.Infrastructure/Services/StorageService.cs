using Microsoft.EntityFrameworkCore;
using MorgueManager.Core.Common;
using MorgueManager.Core.DTOs;
using MorgueManager.Core.Enums;
using MorgueManager.Core.Interfaces.Services;
using MorgueManager.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MorgueManager.Core.Entities;

namespace MorgueManager.Infrastructure.Services
{
    public class StorageService : IStorageService
    {
        private readonly MorgueDbContext _context;

        public StorageService(MorgueDbContext context)
        {
            _context = context;
        }

        public async Task<ServiceResult<List<StorageSimpleDto>>> GetAvailableStoragesAsync()
        {
            try
            {
                var list = await _context.Storages
                    .Where(s => s.State == StorageState.Available) // Chỉ lấy ngăn trống
                    .OrderBy(s => s.LocationCode)
                    .Select(s => new StorageSimpleDto
                    {
                        Id = s.Id,
                        LocationCode = s.LocationCode
                    })
                    .ToListAsync();

                return ServiceResult<List<StorageSimpleDto>>.Ok(list);
            }
            catch (Exception ex)
            {
                return ServiceResult<List<StorageSimpleDto>>.Fail(ex.Message);
            }
        }
        public async Task<ServiceResult<List<StorageMapDto>>> GetStorageMapAsync()
        {
            try
            {
                // Lấy config giá lưu trữ và ngưỡng cảnh báo
                var priceConfig = await _context.SystemConfigs.FirstOrDefaultAsync(c => c.Key == "PricePerDay");
                decimal pricePerDay = priceConfig != null && decimal.TryParse(priceConfig.Value, out decimal p) ? p : 500000m;
                
                var warningConfig = await _context.SystemConfigs.FirstOrDefaultAsync(c => c.Key == "WarningThreshold");
                int warningDays = warningConfig != null && int.TryParse(warningConfig.Value, out int w) ? w : 30;

                // Lấy tất cả ngăn lạnh
                var storages = await _context.Storages
                    .AsNoTracking()
                    .OrderBy(s => s.LocationCode)
                    .ToListAsync();

                // Lấy tất cả corpse đang lưu kho (không bị xóa)
                var corpsesInStorage = await _context.Corpses
                    .AsNoTracking()
                    .Where(c => c.Status == CorpseStatus.InStorage && !c.IsDeleted && c.StorageId != null)
                    .ToListAsync();

                var list = storages.Select(s =>
                {
                    // Tìm corpse đang nằm trong ngăn này
                    var corpse = corpsesInStorage.FirstOrDefault(c => c.StorageId == s.Id);
                    var daysInStorage = corpse != null ? Math.Max(1, (int)(DateTime.Now - corpse.ReceptionTime).TotalDays) : 0;

                    return new StorageMapDto
                    {
                        Id = s.Id,
                        LocationCode = s.LocationCode,
                        State = s.State,
                        Zone = s.Zone.ToString(),

                        // Thông tin người
                        CorpseId = corpse?.Id,
                        OccupantName = corpse?.FullName,
                        Gender = corpse != null ? (corpse.Gender == Gender.Male ? "Nam" : "Nữ") : null,
                        ReceptionDate = corpse?.ReceptionTime.ToString("dd/MM HH:mm"),
                        ReceptionTime = corpse?.ReceptionTime,
                        ImagePath = corpse?.AttachmentPaths, // Thêm hình ảnh

                        // Thông tin thời gian
                        DaysInStorage = daysInStorage,
                        WarningThreshold = warningDays,

                        // Chi phí
                        CauseOfDeath = corpse?.CauseOfDeath,
                        CurrentCost = daysInStorage > 0 ? daysInStorage * pricePerDay : null
                    };
                }).ToList();

                return ServiceResult<List<StorageMapDto>>.Ok(list);
            }
            catch (Exception ex)
            {
                return ServiceResult<List<StorageMapDto>>.Fail(ex.Message);
            }
        }
        public async Task<ServiceResult<bool>> ToggleMaintenanceAsync(int storageId, string reason)
        {
            var strategy = _context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    var storage = await _context.Storages.FindAsync(storageId);
                    if (storage == null) return ServiceResult<bool>.Fail("Không tìm thấy ngăn lạnh.");

                    if (storage.State == StorageState.Occupied)
                        return ServiceResult<bool>.Fail("Không thể bảo trì ngăn đang chứa thi thể!");

                    if (storage.State == StorageState.Available)
                    {
                        // === CHUYỂN SANG BẢO TRÌ ===
                        storage.State = StorageState.Maintenance;

                        // Ghi log
                        var log = new MaintenanceLog
                        {
                            StorageId = storage.Id,
                            Reason = reason,
                            StartDate = DateTime.Now,
                            PerformedBy = "Admin",
                            CreatedDate = DateTime.Now
                        };
                        await _context.MaintenanceLogs.AddAsync(log);
                    }
                    else if (storage.State == StorageState.Maintenance)
                    {
                        // === KẾT THÚC BẢO TRÌ ===
                        storage.State = StorageState.Available;

                        // Cập nhật log gần nhất
                        var lastLog = await _context.MaintenanceLogs
                            .Where(l => l.StorageId == storage.Id && l.EndDate == null)
                            .OrderByDescending(l => l.StartDate)
                            .FirstOrDefaultAsync();

                        if (lastLog != null)
                        {
                            lastLog.EndDate = DateTime.Now;
                            lastLog.Note += " | Đã hoàn tất sửa chữa.";
                        }
                    }

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    return ServiceResult<bool>.Ok(true, "Cập nhật trạng thái thành công.");
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    return ServiceResult<bool>.Fail("Lỗi: " + ex.Message);
                }
            });
        }
        public async Task<ServiceResult<bool>> ConfirmCleaningAsync(int storageId)
        {
            try
            {
                var storage = await _context.Storages.FindAsync(storageId);
                if (storage == null) return ServiceResult<bool>.Fail("Không tìm thấy ngăn lạnh.");

                if (storage.State != StorageState.PendingCleaning)
                    return ServiceResult<bool>.Fail("Ngăn này không ở trạng thái chờ vệ sinh.");

                // Chuyển về Sẵn sàng
                storage.State = StorageState.Available;
                storage.UpdatedDate = DateTime.Now;

                await _context.SaveChangesAsync();
                return ServiceResult<bool>.Ok(true, "Đã xác nhận vệ sinh. Ngăn lạnh sẵn sàng sử dụng.");
            }
            catch (Exception ex)
            {
                return ServiceResult<bool>.Fail(ex.Message);
            }
        }
        public async Task<ServiceResult<bool>> MoveCorpseAsync(int currentStorageId, int targetStorageId)
        {
            var strategy = _context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    var source = await _context.Storages.FindAsync(currentStorageId);
                    var target = await _context.Storages.FindAsync(targetStorageId);

                    if (source == null || target == null) return ServiceResult<bool>.Fail("Ngăn lạnh không tồn tại.");
                    if (source.State != StorageState.Occupied) return ServiceResult<bool>.Fail("Ngăn nguồn không có thi thể.");
                    if (target.State != StorageState.Available) return ServiceResult<bool>.Fail("Ngăn đích không trống.");

                    // 1. Tìm thi thể đang ở ngăn nguồn
                    var corpse = await _context.Corpses.FirstOrDefaultAsync(c => c.StorageId == source.Id && c.Status == CorpseStatus.InStorage);
                    if (corpse == null) return ServiceResult<bool>.Fail("Không tìm thấy dữ liệu thi thể.");

                    // 2. Chuyển đổi
                    corpse.StorageId = target.Id;

                    source.State = StorageState.PendingCleaning;
                    target.State = StorageState.Occupied;

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    return ServiceResult<bool>.Ok(true, "Chuyển ngăn thành công.");
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    return ServiceResult<bool>.Fail(ex.Message);
                }
            });
        }

        public async Task<ServiceResult<List<StorageHistoryDto>>> GetStorageHistoryAsync(int storageId)
        {
            try
            {
                var storage = await _context.Storages.FindAsync(storageId);
                if (storage == null)
                    return ServiceResult<List<StorageHistoryDto>>.Fail("Không tìm thấy ngăn lạnh.");

                var history = new List<StorageHistoryDto>();

                // 1. Lấy lịch sử bảo trì
                var maintenanceLogs = await _context.MaintenanceLogs
                    .Where(m => m.StorageId == storageId)
                    .OrderByDescending(m => m.StartDate)
                    .Take(20)
                    .ToListAsync();

                foreach (var log in maintenanceLogs)
                {
                    history.Add(new StorageHistoryDto
                    {
                        Id = log.Id,
                        StorageId = storageId,
                        LocationCode = storage.LocationCode,
                        ActionType = "Maintenance",
                        CheckInTime = log.StartDate,
                        CheckOutTime = log.EndDate,
                        Reason = log.Reason,
                        PerformedBy = log.PerformedBy
                    });
                }

                // 2. Lấy lịch sử thi thể đã lưu tại ngăn này
                var corpses = await _context.Corpses
                    .Where(c => c.StorageId == storageId || 
                           _context.ActivityLogs.Any(a => a.EntityType == "Corpse" && a.EntityId == c.Id && 
                                                          a.NewValues != null && a.NewValues.Contains(storage.LocationCode)))
                    .OrderByDescending(c => c.ReceptionTime)
                    .Take(20)
                    .ToListAsync();

                foreach (var corpse in corpses)
                {
                    var daysStored = corpse.HandoverTime.HasValue
                        ? (int)(corpse.HandoverTime.Value - corpse.ReceptionTime).TotalDays
                        : (int)(DateTime.Now - corpse.ReceptionTime).TotalDays;

                    history.Add(new StorageHistoryDto
                    {
                        Id = corpse.Id,
                        StorageId = storageId,
                        LocationCode = storage.LocationCode,
                        CorpseId = corpse.Id,
                        CorpseName = corpse.FullName,
                        Gender = corpse.Gender == Gender.Male ? "Nam" : "Nữ",
                        ActionType = corpse.Status == CorpseStatus.HandedOver ? "CheckOut" : "CheckIn",
                        CheckInTime = corpse.ReceptionTime,
                        CheckOutTime = corpse.HandoverTime,
                        DaysStored = daysStored
                    });
                }

                // Sắp xếp theo thời gian mới nhất
                var result = history.OrderByDescending(h => h.CheckInTime).ToList();

                return ServiceResult<List<StorageHistoryDto>>.Ok(result);
            }
            catch (Exception ex)
            {
                return ServiceResult<List<StorageHistoryDto>>.Fail(ex.Message);
            }
        }

        public async Task<ServiceResult<List<StorageAlertDto>>> GetOverdueAlertsAsync()
        {
            try
            {
                // Lấy ngưỡng cảnh báo từ config
                int warningDays = 30;
                var config = await _context.SystemConfigs.FirstOrDefaultAsync(c => c.Key == "WarningThreshold");
                if (config != null && int.TryParse(config.Value, out int threshold))
                    warningDays = threshold;

                var alerts = new List<StorageAlertDto>();

                // Lấy tất cả thi thể đang lưu kho
                var corpsesInStorage = await _context.Corpses
                    .Include(c => c.Storage)
                    .Where(c => c.Status == CorpseStatus.InStorage && !c.IsDeleted && c.StorageId != null)
                    .ToListAsync();

                foreach (var corpse in corpsesInStorage)
                {
                    var daysInStorage = (int)(DateTime.Now - corpse.ReceptionTime).TotalDays;
                    
                    if (daysInStorage >= warningDays - 5) // Cảnh báo trước 5 ngày
                    {
                        var daysOverdue = daysInStorage - warningDays;
                        var alertLevel = daysOverdue >= 0 ? "Critical" : "Warning";
                        var message = daysOverdue >= 0
                            ? $"Đã quá hạn {daysOverdue} ngày!"
                            : $"Còn {Math.Abs(daysOverdue)} ngày đến hạn";

                        alerts.Add(new StorageAlertDto
                        {
                            StorageId = corpse.Storage?.Id ?? 0,
                            LocationCode = corpse.Storage?.LocationCode ?? "",
                            CorpseName = corpse.FullName,
                            DaysInStorage = daysInStorage,
                            DaysOverdue = Math.Max(0, daysOverdue),
                            AlertLevel = alertLevel,
                            Message = message
                        });
                    }
                }

                // Sắp xếp theo mức độ nghiêm trọng
                var result = alerts.OrderByDescending(a => a.DaysOverdue).ThenBy(a => a.AlertLevel).ToList();

                return ServiceResult<List<StorageAlertDto>>.Ok(result);
            }
            catch (Exception ex)
            {
                return ServiceResult<List<StorageAlertDto>>.Fail(ex.Message);
            }
        }

        public async Task<ServiceResult<StorageStatsDto>> GetStorageStatsAsync()
        {
            try
            {
                var storages = await _context.Storages.AsNoTracking().ToListAsync();
                var corpsesInStorage = await _context.Corpses
                    .AsNoTracking()
                    .Where(c => c.Status == CorpseStatus.InStorage && !c.IsDeleted)
                    .ToListAsync();

                int warningDays = 30;
                var config = await _context.SystemConfigs.FirstOrDefaultAsync(c => c.Key == "WarningThreshold");
                if (config != null && int.TryParse(config.Value, out int threshold))
                    warningDays = threshold;

                var overdueCount = corpsesInStorage.Count(c => (DateTime.Now - c.ReceptionTime).TotalDays > warningDays);

                var zoneAStorages = storages.Where(s => s.LocationCode.StartsWith("A")).ToList();
                var zoneBStorages = storages.Where(s => s.LocationCode.StartsWith("B")).ToList();

                var stats = new StorageStatsDto
                {
                    TotalSlots = storages.Count,
                    AvailableSlots = storages.Count(s => s.State == StorageState.Available),
                    OccupiedSlots = storages.Count(s => s.State == StorageState.Occupied),
                    MaintenanceSlots = storages.Count(s => s.State == StorageState.Maintenance),
                    PendingCleaningSlots = storages.Count(s => s.State == StorageState.PendingCleaning),
                    OverdueSlots = overdueCount,
                    ZoneATotal = zoneAStorages.Count,
                    ZoneAOccupied = zoneAStorages.Count(s => s.State == StorageState.Occupied),
                    ZoneBTotal = zoneBStorages.Count,
                    ZoneBOccupied = zoneBStorages.Count(s => s.State == StorageState.Occupied)
                };

                return ServiceResult<StorageStatsDto>.Ok(stats);
            }
            catch (Exception ex)
            {
                return ServiceResult<StorageStatsDto>.Fail(ex.Message);
            }
        }

        public async Task<ServiceResult<bool>> SetDeadlineAsync(int storageId, int deadlineDays)
        {
            try
            {
                if (deadlineDays < 1 || deadlineDays > 365)
                    return ServiceResult<bool>.Fail("Số ngày phải từ 1 đến 365.");

                var storage = await _context.Storages.FindAsync(storageId);
                if (storage == null)
                    return ServiceResult<bool>.Fail("Không tìm thấy ngăn lạnh.");

                // Cập nhật DeadlineDays cho ngăn này
                storage.DeadlineDays = deadlineDays;
                storage.UpdatedDate = DateTime.Now;

                await _context.SaveChangesAsync();

                return ServiceResult<bool>.Ok(true, $"Đã đặt hạn lưu trữ {deadlineDays} ngày cho ngăn {storage.LocationCode}.");
            }
            catch (Exception ex)
            {
                return ServiceResult<bool>.Fail("Lỗi: " + ex.Message);
            }
        }
    }
}
