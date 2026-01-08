using FluentValidation;
using Microsoft.EntityFrameworkCore;
using MorgueManager.Core.Common;
using MorgueManager.Core.Constants;
using MorgueManager.Core.DTOs;
using MorgueManager.Core.Entities;
using MorgueManager.Core.Enums;
using MorgueManager.Core.Helpers;
using MorgueManager.Core.Interfaces.Services;
using MorgueManager.Core.Validators;
using MorgueManager.Infrastructure.Data;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MorgueManager.Infrastructure.Services
{
    public class CorpseService : ICorpseService
    {
        private readonly MorgueDbContext _context;
        private readonly CreateCorpseRequestValidator _createValidator;
        private readonly ILogger _logger = Log.ForContext<CorpseService>();

        public CorpseService(MorgueDbContext context)
        {
            _context = context;
            _createValidator = new CreateCorpseRequestValidator();
        }

        #region Get Methods

        public async Task<ServiceResult<List<CorpseDto>>> GetAllCorpsesAsync(string? keyword = null)
        {
            var filter = new CorpseFilterRequest { Keyword = keyword };
            return await GetFilteredCorpsesAsync(filter);
        }

        public async Task<ServiceResult<List<CorpseDto>>> GetFilteredCorpsesAsync(CorpseFilterRequest filter)
        {
            try
            {
                _logger.Debug("Loading corpses with filter: {@Filter}", filter);

                var query = _context.Corpses
                    .Include(c => c.Storage)
                    .AsNoTracking()
                    .AsQueryable();

                // Lọc theo keyword
                if (!string.IsNullOrWhiteSpace(filter.Keyword))
                {
                    var keyword = filter.Keyword.ToLower();
                    query = query.Where(c =>
                        c.FullName.ToLower().Contains(keyword) ||
                        (c.IdentityNumber != null && c.IdentityNumber.Contains(keyword)) ||
                        (c.Storage != null && c.Storage.LocationCode.ToLower().Contains(keyword)));
                }

                // Lọc theo trạng thái
                if (filter.Status.HasValue)
                    query = query.Where(c => c.Status == filter.Status.Value);
                // Lọc theo Zone
                if (filter.Zone.HasValue)
                    query = query.Where(c => c.Storage != null && c.Storage.Zone == filter.Zone.Value);
                // Lọc theo giới tính
                if (filter.Gender.HasValue)
                    query = query.Where(c => c.Gender == filter.Gender.Value);
                // Lọc theo ngày
                if (filter.FromDate.HasValue)
                    query = query.Where(c => c.ReceptionTime.Date >= filter.FromDate.Value.Date);
                if (filter.ToDate.HasValue)
                    query = query.Where(c => c.ReceptionTime.Date <= filter.ToDate.Value.Date);

                if (filter.IsOverdue == true)
                {
                    int warningDays = AppConstants.DefaultWarningDays;
                    var thresholdConfig = await _context.SystemConfigs.FirstOrDefaultAsync(x => x.Key == AppConstants.ConfigKeys.WarningThreshold);
                    if (thresholdConfig != null && int.TryParse(thresholdConfig.Value, out int t))
                        warningDays = t;

                    query = query.Where(c => c.Status != CorpseStatus.HandedOver 
                                          && c.ReceptionTime.AddDays(warningDays) <= DateTime.Now);
                }

                // Sắp xếp
                query = filter.SortBy?.ToLower() switch
                {
                    "fullname" => filter.SortDescending ? query.OrderByDescending(c => c.FullName) : query.OrderBy(c => c.FullName),
                    "status" => filter.SortDescending ? query.OrderByDescending(c => c.Status) : query.OrderBy(c => c.Status),
                    _ => filter.SortDescending ? query.OrderByDescending(c => c.ReceptionTime) : query.OrderBy(c => c.ReceptionTime)
                };

                var list = await query
                    .Select(c => new CorpseDto
                    {
                        Id = c.Id,
                        FullName = c.FullName,
                        Gender = c.Gender == Gender.Male ? "Nam" : (c.Gender == Gender.Female ? "Nữ" : "Chưa rõ"),
                        IdentityNumber = c.IdentityNumber ?? "N/A",
                        ReceptionTime = c.ReceptionTime,
                        StorageLocation = c.Storage != null ? c.Storage.LocationCode : "Chưa xếp",
                        Status = c.Status == CorpseStatus.Received ? "Mới tiếp nhận" :
                                 (c.Status == CorpseStatus.InStorage ? "Đang lưu kho" : "Đã bàn giao")
                    })
                    .ToListAsync();

                _logger.Information("Loaded {Count} corpses", list.Count);
                return ServiceResult<List<CorpseDto>>.Ok(list);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error loading corpses with filter: {@Filter}", filter);
                return ServiceResult<List<CorpseDto>>.Fail($"Lỗi tải danh sách: {ex.Message}");
            }
        }

        public async Task<ServiceResult<CorpseDetailDto>> GetCorpseDetailAsync(int id)
        {
            try
            {
                _logger.Debug("Loading corpse detail for ID: {Id}", id);

                var corpse = await _context.Corpses
                    .Include(c => c.Storage)
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (corpse == null)
                {
                    _logger.Warning("Corpse not found: {Id}", id);
                    return ServiceResult<CorpseDetailDto>.Fail("Không tìm thấy hồ sơ.");
                }

                int days = (int)(DateTime.Now - corpse.ReceptionTime).TotalDays;
                if (days < 1) days = 1;

                decimal price = AppConstants.DefaultPricePerDay;
                var configPrice = await _context.SystemConfigs.FirstOrDefaultAsync(x => x.Key == AppConstants.ConfigKeys.PricePerDay);
                if (configPrice != null && decimal.TryParse(configPrice.Value, out decimal dbPrice))
                    price = dbPrice;

                return ServiceResult<CorpseDetailDto>.Ok(new CorpseDetailDto
                {
                    Id = corpse.Id,
                    FullName = corpse.FullName,
                    Gender = corpse.Gender == Gender.Male ? "Nam" : (corpse.Gender == Gender.Female ? "Nữ" : "Chưa rõ"),
                    Age = corpse.Age,
                    IdentityNumber = corpse.IdentityNumber ?? "N/A",
                    ReceptionTime = corpse.ReceptionTime,
                    DeathTime = corpse.DeathTime,
                    HandoverTime = corpse.HandoverTime,
                    StorageLocation = corpse.Storage?.LocationCode ?? "Chưa xếp",
                    Status = corpse.Status == CorpseStatus.Received ? "Mới tiếp nhận" :
                             (corpse.Status == CorpseStatus.InStorage ? "Đang lưu kho" : "Đã bàn giao"),
                    CauseOfDeath = corpse.CauseOfDeath ?? string.Empty,
                    Notes = corpse.CauseOfDeath ?? string.Empty,
                    HealthTags = corpse.HealthTags ?? string.Empty,
                    ImagePath = corpse.AttachmentPaths ?? string.Empty,
                    RelativeName = corpse.RelativeName ?? string.Empty,
                    RelativePhone = corpse.RelativePhone ?? string.Empty,
                    RelativeAddress = corpse.RelativeAddress ?? string.Empty,
                    BelongingsInfo = corpse.BelongingsInfo ?? string.Empty,
                    DaysInStorage = days,
                    PricePerDay = price,
                    TotalCost = days * price
                });
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error loading corpse detail for ID: {Id}", id);
                return ServiceResult<CorpseDetailDto>.Fail(ex.Message);
            }
        }

        public async Task<ServiceResult<CorpseStatsDto>> GetCorpseStatsAsync()
        {
            try
            {
                int warningDays = AppConstants.DefaultWarningDays;
                var thresholdConfig = await _context.SystemConfigs.FirstOrDefaultAsync(x => x.Key == AppConstants.ConfigKeys.WarningThreshold);
                if (thresholdConfig != null && int.TryParse(thresholdConfig.Value, out int t))
                    warningDays = t;

                var stats = new CorpseStatsDto
                {
                    TotalRecords = await _context.Corpses.CountAsync(),
                    InStorageCount = await _context.Corpses.CountAsync(c => c.Status == CorpseStatus.InStorage),
                    ReceivedCount = await _context.Corpses.CountAsync(c => c.Status == CorpseStatus.Received),
                    HandedOverCount = await _context.Corpses.CountAsync(c => c.Status == CorpseStatus.HandedOver),
                    OverdueCount = await _context.Corpses.CountAsync(c => 
                        c.Status != CorpseStatus.HandedOver && c.ReceptionTime.AddDays(warningDays) <= DateTime.Now)
                };

                _logger.Debug("Stats loaded: Total={Total}, InStorage={InStorage}, Overdue={Overdue}", 
                    stats.TotalRecords, stats.InStorageCount, stats.OverdueCount);
                return ServiceResult<CorpseStatsDto>.Ok(stats);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error loading corpse stats");
                return ServiceResult<CorpseStatsDto>.Fail(ex.Message);
            }
        }

        #endregion

        #region Create / Update / Delete

        public async Task<ServiceResult<int>> CreateCorpseAsync(CreateCorpseRequest request)
        {
            _logger.Information("Creating new corpse: {FullName}", request.FullName);

            // === VALIDATION ===
            var validationResult = await _createValidator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                _logger.Warning("Validation failed for corpse creation: {@Errors}", errors);
                
                // Return detailed error message instead of generic one
                var errorMessage = string.Join("\n• ", errors);
                return ServiceResult<int>.Fail($"Dữ liệu không hợp lệ:\n• {errorMessage}", errors);
            }

            // === SANITIZATION ===
            request.FullName = InputSanitizer.Sanitize(request.FullName);
            request.IdentityNumber = InputSanitizer.SanitizeNumeric(request.IdentityNumber);
            request.CauseOfDeath = InputSanitizer.Sanitize(request.CauseOfDeath);
            request.HealthTags = InputSanitizer.Sanitize(request.HealthTags);
            request.Notes = InputSanitizer.Sanitize(request.Notes);
            request.RelativeName = InputSanitizer.Sanitize(request.RelativeName);
            request.RelativePhone = InputSanitizer.SanitizePhoneNumber(request.RelativePhone);
            request.RelativeAddress = InputSanitizer.Sanitize(request.RelativeAddress);
            request.PersonalBelongings = InputSanitizer.Sanitize(request.PersonalBelongings);

            var strategy = _context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    // Kiểm tra CCCD trùng
                    if (!string.IsNullOrWhiteSpace(request.IdentityNumber))
                    {
                        var trimmedIdentity = request.IdentityNumber.Trim();
                        bool exists = await _context.Corpses.AnyAsync(c => 
                            c.IdentityNumber != null && c.IdentityNumber == trimmedIdentity && !c.IsDeleted);
                        
                        if (exists)
                        {
                            _logger.Warning("Duplicate identity number: {IdentityNumber}", trimmedIdentity);
                            return ServiceResult<int>.Fail($"Số CCCD '{trimmedIdentity}' đã tồn tại trong hệ thống!");
                        }
                        request.IdentityNumber = trimmedIdentity;
                    }
                    else
                    {
                        request.IdentityNumber = null;
                    }

                    var corpse = new Corpse
                    {
                        FullName = request.FullName,
                        Gender = request.Gender,
                        IdentityNumber = request.IdentityNumber,
                        ReceptionTime = request.ReceptionTime,
                        CauseOfDeath = request.CauseOfDeath ?? "Chưa xác định",
                        HealthTags = request.HealthTags,
                        Age = request.Age,
                        DeathTime = request.DeathTime,
                        BelongingsInfo = request.PersonalBelongings,
                        Status = CorpseStatus.Received,
                        AttachmentPaths = request.ImagePath,
                        RelativeName = request.RelativeName,
                        RelativePhone = request.RelativePhone,
                        RelativeAddress = request.RelativeAddress,
                        CreatedDate = DateTime.Now
                    };

                    if (request.StorageId.HasValue)
                    {
                        var storage = await _context.Storages.FindAsync(request.StorageId.Value);
                        if (storage == null)
                        {
                            _logger.Warning("Storage not found: {StorageId}", request.StorageId.Value);
                            return ServiceResult<int>.Fail("Ngăn lạnh không tồn tại.");
                        }
                        if (storage.State != StorageState.Available)
                        {
                            _logger.Warning("Storage not available: {LocationCode}, State={State}", storage.LocationCode, storage.State);
                            return ServiceResult<int>.Fail($"Ngăn {storage.LocationCode} đang không khả dụng!");
                        }

                        corpse.StorageId = storage.Id;
                        corpse.Status = CorpseStatus.InStorage;
                        storage.State = StorageState.Occupied;
                        storage.UpdatedDate = DateTime.Now;
                    }

                    await _context.Corpses.AddAsync(corpse);
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    _logger.Information("Corpse created successfully: ID={Id}, FullName={FullName}, Storage={Storage}", 
                        corpse.Id, corpse.FullName, corpse.Storage?.LocationCode ?? "N/A");

                    return ServiceResult<int>.Ok(corpse.Id, "Tiếp nhận thành công!");
                }
                catch (DbUpdateException dbEx) when (dbEx.InnerException?.Message.Contains("IX_Corpses_IdentityNumber") == true)
                {
                    await transaction.RollbackAsync();
                    _logger.Error(dbEx, "Duplicate identity number constraint violation");
                    return ServiceResult<int>.Fail($"Số CCCD '{request.IdentityNumber}' đã tồn tại!");
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    _logger.Error(ex, "Error creating corpse: {FullName}", request.FullName);
                    return ServiceResult<int>.Fail($"Lỗi lưu Database: {ex.InnerException?.Message ?? ex.Message}");
                }
            });
        }

        public async Task<ServiceResult<bool>> UpdateCorpseAsync(UpdateCorpseRequest request)
        {
            _logger.Information("Updating corpse ID: {Id}", request.Id);

            var strategy = _context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    var corpse = await _context.Corpses.FindAsync(request.Id);
                    if (corpse == null)
                    {
                        _logger.Warning("Update failed - corpse not found: {Id}", request.Id);
                        return ServiceResult<bool>.Fail("Không tìm thấy hồ sơ.");
                    }

                    if (!string.IsNullOrWhiteSpace(request.IdentityNumber))
                    {
                        var trimmedIdentity = request.IdentityNumber.Trim();
                        if (trimmedIdentity != corpse.IdentityNumber)
                        {
                            bool exists = await _context.Corpses.AnyAsync(c => 
                                c.IdentityNumber != null && c.IdentityNumber == trimmedIdentity && 
                                c.Id != request.Id && !c.IsDeleted);
                                
                            if (exists)
                            {
                                _logger.Warning("Update failed - duplicate identity: {IdentityNumber}", trimmedIdentity);
                                return ServiceResult<bool>.Fail($"Số CCCD '{trimmedIdentity}' đã tồn tại!");
                            }
                        }
                        request.IdentityNumber = trimmedIdentity;
                    }
                    else
                    {
                        request.IdentityNumber = null;
                    }

                    // Cập nhật thông tin cơ bản
                    corpse.FullName = request.FullName;
                    corpse.Gender = request.Gender;
                    corpse.Age = request.Age;
                    corpse.IdentityNumber = request.IdentityNumber;

                    // Chi tiết
                    corpse.CauseOfDeath = request.CauseOfDeath ?? corpse.CauseOfDeath;
                    corpse.HealthTags = request.HealthTags;
                    corpse.DeathTime = request.DeathTime;

                    // Thân nhân
                    corpse.RelativeName = request.RelativeName;
                    corpse.RelativePhone = request.RelativePhone;
                    corpse.RelativeAddress = request.RelativeAddress;

                    // Tài sản
                    corpse.BelongingsInfo = request.BelongingsInfo;

                    // Hình ảnh (nếu có upload mới)
                    if (!string.IsNullOrEmpty(request.ImagePath))
                        corpse.AttachmentPaths = request.ImagePath;

                    corpse.UpdatedDate = DateTime.Now;

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    _logger.Information("Corpse updated successfully: ID={Id}", request.Id);
                    return ServiceResult<bool>.Ok(true, "Cập nhật thành công!");
                }
                catch (DbUpdateException dbEx) when (dbEx.InnerException?.Message.Contains("IX_Corpses_IdentityNumber") == true)
                {
                    await transaction.RollbackAsync();
                    _logger.Error(dbEx, "Update failed - duplicate identity constraint");
                    return ServiceResult<bool>.Fail($"Số CCCD '{request.IdentityNumber}' đã tồn tại!");
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    _logger.Error(ex, "Error updating corpse ID: {Id}", request.Id);
                    return ServiceResult<bool>.Fail($"Lỗi cập nhật: {ex.InnerException?.Message ?? ex.Message}");
                }
            });
        }

        public async Task<ServiceResult<bool>> DeleteCorpseAsync(int id)
        {
            _logger.Information("Deleting corpse ID: {Id}", id);

            var strategy = _context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    var corpse = await _context.Corpses.FindAsync(id);
                    if (corpse == null)
                    {
                        _logger.Warning("Delete failed - corpse not found: {Id}", id);
                        return ServiceResult<bool>.Fail("Không tìm thấy.");
                    }

                    corpse.IsDeleted = true;

                    if (corpse.StorageId.HasValue && corpse.Status == CorpseStatus.InStorage)
                    {
                        var storage = await _context.Storages.FindAsync(corpse.StorageId.Value);
                        if (storage != null)
                            storage.State = StorageState.Available;
                    }

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    _logger.Information("Corpse deleted (soft): ID={Id}, FullName={FullName}", id, corpse.FullName);
                    return ServiceResult<bool>.Ok(true, "Đã xóa hồ sơ.");
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    _logger.Error(ex, "Error deleting corpse ID: {Id}", id);
                    return ServiceResult<bool>.Fail(ex.Message);
                }
            });
        }

        #endregion

        #region Handover / Transfer

        public async Task<ServiceResult<bool>> HandoverCorpseAsync(int id)
        {
            _logger.Information("Initiating handover for corpse ID: {Id}", id);

            var strategy = _context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    var corpse = await _context.Corpses.FindAsync(id);
                    if (corpse == null)
                    {
                        _logger.Warning("Handover failed - corpse not found: {Id}", id);
                        return ServiceResult<bool>.Fail("Hồ sơ không tồn tại.");
                    }

                    corpse.Status = CorpseStatus.HandedOver;
                    corpse.HandoverTime = DateTime.Now;
                    corpse.UpdatedDate = DateTime.Now;

                    if (corpse.StorageId.HasValue)
                    {
                        var storage = await _context.Storages.FindAsync(corpse.StorageId.Value);
                        if (storage != null)
                        {
                            storage.State = StorageState.PendingCleaning;
                            storage.UpdatedDate = DateTime.Now;
                        }
                    }

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    _logger.Information("Handover completed for corpse ID: {Id}, Storage released: {StorageId}", id, corpse.StorageId);
                    return ServiceResult<bool>.Ok(true, "Đã bàn giao. Ngăn lạnh chuyển sang CHỜ VỆ SINH.");
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    _logger.Error(ex, "Error during handover for corpse ID: {Id}", id);
                    return ServiceResult<bool>.Fail(ex.Message);
                }
            });
        }

        public async Task<ServiceResult<bool>> TransferStorageAsync(TransferStorageRequest request)
        {
            return await TransferStorageAsync(request.CorpseId, request.NewStorageId);
        }

        public async Task<ServiceResult<bool>> TransferStorageAsync(int corpseId, int newStorageId)
        {
            _logger.Information("Transferring corpse {CorpseId} to storage {NewStorageId}", corpseId, newStorageId);

            var strategy = _context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    var corpse = await _context.Corpses
                        .Include(c => c.Storage)
                        .FirstOrDefaultAsync(c => c.Id == corpseId);

                    if (corpse == null)
                    {
                        _logger.Warning("Transfer failed - corpse not found: {Id}", corpseId);
                        return ServiceResult<bool>.Fail("Không tìm thấy hồ sơ.");
                    }

                    if (corpse.Status == CorpseStatus.HandedOver)
                    {
                        _logger.Warning("Transfer failed - corpse already handed over: {Id}", corpseId);
                        return ServiceResult<bool>.Fail("Hồ sơ đã bàn giao, không thể chuyển ngăn.");
                    }

                    var newStorage = await _context.Storages.FindAsync(newStorageId);
                    if (newStorage == null)
                    {
                        _logger.Warning("Transfer failed - new storage not found: {StorageId}", newStorageId);
                        return ServiceResult<bool>.Fail("Ngăn mới không tồn tại.");
                    }

                    if (newStorage.State != StorageState.Available)
                    {
                        _logger.Warning("Transfer failed - new storage not available: {LocationCode}", newStorage.LocationCode);
                        return ServiceResult<bool>.Fail($"Ngăn {newStorage.LocationCode} không khả dụng.");
                    }

                    var oldStorageCode = corpse.Storage?.LocationCode;

                    // Giải phóng ngăn cũ
                    if (corpse.Storage != null)
                    {
                        corpse.Storage.State = StorageState.PendingCleaning;
                        corpse.Storage.UpdatedDate = DateTime.Now;
                    }

                    // Gán ngăn mới
                    corpse.StorageId = newStorageId;
                    corpse.Status = CorpseStatus.InStorage;
                    corpse.UpdatedDate = DateTime.Now;

                    newStorage.State = StorageState.Occupied;
                    newStorage.UpdatedDate = DateTime.Now;

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    _logger.Information("Transfer completed: CorpseId={CorpseId}, From={OldStorage} To={NewStorage}", 
                        corpseId, oldStorageCode ?? "N/A", newStorage.LocationCode);
                    return ServiceResult<bool>.Ok(true, $"Đã chuyển sang ngăn {newStorage.LocationCode}.");
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    _logger.Error(ex, "Error transferring corpse {CorpseId} to storage {NewStorageId}", corpseId, newStorageId);
                    return ServiceResult<bool>.Fail($"Lỗi chuyển ngăn: {ex.InnerException?.Message ?? ex.Message}");
                }
            });
        }

        #endregion
    }
}
