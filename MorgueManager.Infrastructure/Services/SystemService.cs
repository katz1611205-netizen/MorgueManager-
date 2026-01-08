using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MorgueManager.Core.Common;
using MorgueManager.Core.Constants;
using MorgueManager.Core.DTOs;
using MorgueManager.Core.Entities;
using MorgueManager.Core.Enums;
using MorgueManager.Core.Helpers;
using MorgueManager.Core.Interfaces.Services;
using MorgueManager.Infrastructure.Data;
using Serilog;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace MorgueManager.Infrastructure.Services
{
    public class SystemService : ISystemService
    {
        private readonly MorgueDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly ILogger _logger = Log.ForContext<SystemService>();

        public SystemService(MorgueDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        #region System Settings

        public async Task<ServiceResult<SystemSettingsFullDto>> GetSystemSettingsAsync()
        {
            try
            {
                _logger.Debug("Loading system settings");
                var configs = await _context.SystemConfigs.AsNoTracking().ToListAsync();
                var settings = new SystemSettingsFullDto();

                foreach (var config in configs)
                {
                    switch (config.Key)
                    {
                        case "OrganizationName": settings.OrganizationName = config.Value; break;
                        case "OrganizationAddress": settings.OrganizationAddress = config.Value; break;
                        case "OrganizationPhone": settings.OrganizationPhone = config.Value; break;
                        case "OrganizationEmail": settings.OrganizationEmail = config.Value; break;
                        case "LogoPath": settings.LogoPath = config.Value; break;
                        case "PricePerDay": if (decimal.TryParse(config.Value, out var price)) settings.PricePerDay = price; break;
                        case "WarningThreshold": if (int.TryParse(config.Value, out var warn)) settings.WarningThresholdDays = warn; break;
                        case "CriticalThreshold": if (int.TryParse(config.Value, out var crit)) settings.CriticalThresholdDays = crit; break;
                        case "EnableEmailNotification": settings.EnableEmailNotification = config.Value == "true"; break;
                        case "SmtpServer": settings.SmtpServer = config.Value; break;
                        case "SmtpPort": if (int.TryParse(config.Value, out var port)) settings.SmtpPort = port; break;
                        case "SmtpUsername": settings.SmtpUsername = config.Value; break;
                        case "SmtpPassword": settings.SmtpPassword = config.Value; break;
                        case "EnableAutoBackup": settings.EnableAutoBackup = config.Value == "true"; break;
                        case "BackupPath": settings.BackupPath = config.Value; break;
                        case "BackupRetentionDays": if (int.TryParse(config.Value, out var ret)) settings.BackupRetentionDays = ret; break;
                    }
                }

                _logger.Information("System settings loaded: {ConfigCount} configurations", configs.Count);
                return ServiceResult<SystemSettingsFullDto>.Ok(settings);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error loading system settings");
                return ServiceResult<SystemSettingsFullDto>.Fail($"Lỗi tải cấu hình: {ex.Message}");
            }
        }

        public async Task<ServiceResult<bool>> UpdateSettingAsync(string key, string value)
        {
            try
            {
                _logger.Information("Updating setting: {Key}", key);
                
                var config = await _context.SystemConfigs.FirstOrDefaultAsync(c => c.Key == key);
                if (config == null)
                {
                    config = new SystemConfig { Key = key, Value = value, CreatedDate = DateTime.Now };
                    await _context.SystemConfigs.AddAsync(config);
                    _logger.Debug("Created new config: {Key}={Value}", key, value);
                }
                else
                {
                    config.Value = value;
                    config.UpdatedDate = DateTime.Now;
                    _logger.Debug("Updated config: {Key}={Value}", key, value);
                }

                await _context.SaveChangesAsync();
                return ServiceResult<bool>.Ok(true, "Đã lưu cấu hình.");
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error updating setting: {Key}", key);
                return ServiceResult<bool>.Fail($"Lỗi lưu cấu hình: {ex.Message}");
            }
        }

        public async Task<ServiceResult<bool>> UpdateSettingsAsync(Dictionary<string, string> settings)
        {
            _logger.Information("Updating {Count} settings", settings.Count);
            
            var strategy = _context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    foreach (var kvp in settings)
                    {
                        var config = await _context.SystemConfigs.FirstOrDefaultAsync(c => c.Key == kvp.Key);
                        if (config == null)
                        {
                            config = new SystemConfig { Key = kvp.Key, Value = kvp.Value, CreatedDate = DateTime.Now };
                            await _context.SystemConfigs.AddAsync(config);
                        }
                        else
                        {
                            config.Value = kvp.Value;
                            config.UpdatedDate = DateTime.Now;
                        }
                    }

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                    
                    _logger.Information("Successfully updated {Count} settings", settings.Count);
                    return ServiceResult<bool>.Ok(true, $"Đã lưu {settings.Count} cấu hình.");
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    _logger.Error(ex, "Error updating settings batch");
                    return ServiceResult<bool>.Fail($"Lỗi lưu cấu hình: {ex.Message}");
                }
            });
        }

        #endregion

        #region Storage Management

        public async Task<ServiceResult<List<StorageAdminDto>>> GetAllStoragesAdminAsync()
        {
            try
            {
                _logger.Debug("Loading all storages for admin");
                
                var storages = await _context.Storages
                    .AsNoTracking()
                    .OrderBy(s => s.Zone)
                    .ThenBy(s => s.LocationCode)
                    .ToListAsync();

                var corpses = await _context.Corpses
                    .Where(c => c.Status == CorpseStatus.InStorage && !c.IsDeleted)
                    .Select(c => new { c.StorageId, c.FullName })
                    .ToListAsync();

                var result = storages.Select(s => new StorageAdminDto
                {
                    Id = s.Id,
                    LocationCode = s.LocationCode,
                    Zone = s.Zone.ToString(),
                    ZoneDisplay = s.Zone == StorageZone.A ? "Khu A - Ngăn lạnh thường" : "Khu B - Ngăn đông lạnh",
                    State = s.State.ToString(),
                    StateDisplay = s.State switch
                    {
                        StorageState.Available => "Trống",
                        StorageState.Occupied => "Đang sử dụng",
                        StorageState.Maintenance => "Bảo trì",
                        StorageState.PendingCleaning => "Chờ vệ sinh",
                        _ => "Không xác định"
                    },
                    DeadlineDays = s.DeadlineDays,
                    CreatedDate = s.CreatedDate,
                    CurrentOccupant = corpses.FirstOrDefault(c => c.StorageId == s.Id)?.FullName ?? ""
                }).ToList();

                _logger.Information("Loaded {Count} storages", result.Count);
                return ServiceResult<List<StorageAdminDto>>.Ok(result);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error loading storages for admin");
                return ServiceResult<List<StorageAdminDto>>.Fail($"Lỗi tải danh sách: {ex.Message}");
            }
        }

        public async Task<ServiceResult<List<ZoneStatsDto>>> GetZoneStatsAsync()
        {
            try
            {
                var storages = await _context.Storages.AsNoTracking().ToListAsync();

                var stats = storages
                    .GroupBy(s => s.Zone)
                    .Select(g => new ZoneStatsDto
                    {
                        Zone = g.Key.ToString(),
                        ZoneName = g.Key == StorageZone.A ? "Khu A - Ngăn lạnh thường" : "Khu B - Ngăn đông lạnh",
                        TotalSlots = g.Count(),
                        AvailableSlots = g.Count(s => s.State == StorageState.Available),
                        OccupiedSlots = g.Count(s => s.State == StorageState.Occupied),
                        MaintenanceSlots = g.Count(s => s.State == StorageState.Maintenance || s.State == StorageState.PendingCleaning),
                        UsagePercent = g.Count() > 0 ? Math.Round((double)g.Count(s => s.State == StorageState.Occupied) / g.Count() * 100, 1) : 0
                    })
                    .OrderBy(z => z.Zone)
                    .ToList();

                return ServiceResult<List<ZoneStatsDto>>.Ok(stats);
            }
            catch (Exception ex)
            {
                return ServiceResult<List<ZoneStatsDto>>.Fail(ex.Message);
            }
        }

        public async Task<ServiceResult<int>> CreateStorageAsync(CreateStorageRequest request)
        {
            try
            {
                _logger.Information("Creating storage: {LocationCode}", request.LocationCode);
                
                var exists = await _context.Storages.AnyAsync(s => s.LocationCode == request.LocationCode);
                if (exists)
                {
                    _logger.Warning("Storage creation failed - duplicate code: {LocationCode}", request.LocationCode);
                    return ServiceResult<int>.Fail($"Mã ngăn '{request.LocationCode}' đã tồn tại!");
                }

                var storage = new Storage
                {
                    LocationCode = request.LocationCode,
                    Zone = (StorageZone)request.Zone,
                    State = StorageState.Available,
                    DeadlineDays = request.DeadlineDays,
                    CreatedDate = DateTime.Now
                };

                await _context.Storages.AddAsync(storage);
                await _context.SaveChangesAsync();

                _logger.Information("Storage created: ID={Id}, Code={LocationCode}", storage.Id, storage.LocationCode);
                return ServiceResult<int>.Ok(storage.Id, $"Đã thêm ngăn {request.LocationCode}.");
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error creating storage: {LocationCode}", request.LocationCode);
                return ServiceResult<int>.Fail($"Lỗi thêm ngăn: {ex.Message}");
            }
        }

        public async Task<ServiceResult<bool>> UpdateStorageAsync(UpdateStorageRequest request)
        {
            try
            {
                var storage = await _context.Storages.FindAsync(request.Id);
                if (storage == null)
                    return ServiceResult<bool>.Fail("Không tìm thấy ngăn lạnh.");

                // Kiểm tra mã ngăn trùng (nếu thay đổi)
                if (storage.LocationCode != request.LocationCode)
                {
                    var exists = await _context.Storages.AnyAsync(s => s.LocationCode == request.LocationCode && s.Id != request.Id);
                    if (exists)
                        return ServiceResult<bool>.Fail($"Mã ngăn '{request.LocationCode}' đã tồn tại!");
                }

                storage.LocationCode = request.LocationCode;
                storage.Zone = (StorageZone)request.Zone;
                storage.DeadlineDays = request.DeadlineDays;
                storage.UpdatedDate = DateTime.Now;

                await _context.SaveChangesAsync();
                return ServiceResult<bool>.Ok(true, "Đã cập nhật ngăn lạnh.");
            }
            catch (Exception ex)
            {
                return ServiceResult<bool>.Fail($"Lỗi cập nhật: {ex.Message}");
            }
        }

        public async Task<ServiceResult<bool>> DeleteStorageAsync(int id)
        {
            try
            {
                var storage = await _context.Storages.FindAsync(id);
                if (storage == null)
                    return ServiceResult<bool>.Fail("Không tìm thấy ngăn lạnh.");

                if (storage.State == StorageState.Occupied)
                    return ServiceResult<bool>.Fail("Không thể xóa ngăn đang có thi thể!");

                // Kiểm tra có corpse nào đang tham chiếu không
                var hasCorpse = await _context.Corpses.AnyAsync(c => c.StorageId == id && !c.IsDeleted);
                if (hasCorpse)
                    return ServiceResult<bool>.Fail("Không thể xóa ngăn có hồ sơ liên quan!");

                _context.Storages.Remove(storage);
                await _context.SaveChangesAsync();

                return ServiceResult<bool>.Ok(true, $"Đã xóa ngăn {storage.LocationCode}.");
            }
            catch (Exception ex)
            {
                return ServiceResult<bool>.Fail($"Lỗi xóa: {ex.Message}");
            }
        }

        #endregion

        #region Activity Logs

        public async Task<ServiceResult<List<ActivityLogDetailDto>>> GetActivityLogsAsync(ActivityLogFilterRequest filter)
        {
            try
            {
                var query = _context.ActivityLogs
                    .Include(a => a.User)
                    .AsNoTracking()
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(filter.Keyword))
                {
                    var kw = filter.Keyword.ToLower();
                    query = query.Where(a => a.Description.ToLower().Contains(kw) || a.UserName.ToLower().Contains(kw));
                }

                if (!string.IsNullOrWhiteSpace(filter.ActionType))
                    query = query.Where(a => a.ActionType == filter.ActionType);

                if (!string.IsNullOrWhiteSpace(filter.EntityType))
                    query = query.Where(a => a.EntityType == filter.EntityType);

                if (filter.UserId.HasValue)
                    query = query.Where(a => a.UserId == filter.UserId);

                if (filter.FromDate.HasValue)
                    query = query.Where(a => a.ActionTime.Date >= filter.FromDate.Value.Date);

                if (filter.ToDate.HasValue)
                    query = query.Where(a => a.ActionTime.Date <= filter.ToDate.Value.Date);

                var logs = await query
                    .OrderByDescending(a => a.ActionTime)
                    .Skip((filter.PageNumber - 1) * filter.PageSize)
                    .Take(filter.PageSize)
                    .Select(a => new ActivityLogDetailDto
                    {
                        Id = a.Id,
                        ActionType = a.ActionType,
                        ActionTypeDisplay = GetActionTypeDisplay(a.ActionType),
                        EntityType = a.EntityType,
                        EntityId = a.EntityId,
                        Description = a.Description,
                        UserName = a.UserName,
                        ActionTime = a.ActionTime,
                        ActionTimeDisplay = a.ActionTime.ToString("dd/MM/yyyy HH:mm:ss"),
                        IpAddress = a.IpAddress ?? "",
                        OldValues = a.OldValues ?? "",
                        NewValues = a.NewValues ?? ""
                    })
                    .ToListAsync();

                return ServiceResult<List<ActivityLogDetailDto>>.Ok(logs);
            }
            catch (Exception ex)
            {
                return ServiceResult<List<ActivityLogDetailDto>>.Fail(ex.Message);
            }
        }

        public async Task<ServiceResult<ActivityLogStatsDto>> GetActivityLogStatsAsync()
        {
            try
            {
                var today = DateTime.Today;
                var weekStart = today.AddDays(-(int)today.DayOfWeek);

                var logs = await _context.ActivityLogs.AsNoTracking().ToListAsync();

                var stats = new ActivityLogStatsDto
                {
                    TotalLogs = logs.Count,
                    TodayLogs = logs.Count(l => l.ActionTime.Date == today),
                    ThisWeekLogs = logs.Count(l => l.ActionTime.Date >= weekStart),
                    LogsByActionType = logs.GroupBy(l => l.ActionType).ToDictionary(g => g.Key, g => g.Count()),
                    LogsByUser = logs.GroupBy(l => l.UserName).ToDictionary(g => g.Key, g => g.Count()),
                    RecentLogs = logs.OrderByDescending(l => l.ActionTime).Take(10).Select(a => new ActivityLogDetailDto
                    {
                        Id = a.Id,
                        ActionType = a.ActionType,
                        ActionTypeDisplay = GetActionTypeDisplay(a.ActionType),
                        EntityType = a.EntityType,
                        Description = a.Description,
                        UserName = a.UserName,
                        ActionTime = a.ActionTime,
                        ActionTimeDisplay = a.ActionTime.ToString("dd/MM HH:mm")
                    }).ToList()
                };

                return ServiceResult<ActivityLogStatsDto>.Ok(stats);
            }
            catch (Exception ex)
            {
                return ServiceResult<ActivityLogStatsDto>.Fail(ex.Message);
            }
        }

        public async Task<ServiceResult<int>> CleanupOldLogsAsync(int olderThanDays)
        {
            _logger.Information("Starting log cleanup for logs older than {Days} days", olderThanDays);
            
            try
            {
                var cutoffDate = DateTime.Now.AddDays(-olderThanDays);
                var oldLogs = await _context.ActivityLogs.Where(l => l.ActionTime < cutoffDate).ToListAsync();
                var count = oldLogs.Count;

                _context.ActivityLogs.RemoveRange(oldLogs);
                await _context.SaveChangesAsync();

                _logger.Information("Log cleanup completed: {Count} logs removed", count);
                return ServiceResult<int>.Ok(count, $"Đã xóa {count} nhật ký cũ hơn {olderThanDays} ngày.");
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error during log cleanup");
                return ServiceResult<int>.Fail(ex.Message);
            }
        }

        private static string GetActionTypeDisplay(string actionType) => actionType switch
        {
            "Create" => "➕ Tạo mới",
            "Update" => "✏️ Cập nhật",
            "Delete" => "🗑️ Xóa",
            "Login" => "🔑 Đăng nhập",
            "Logout" => "🚪 Đăng xuất",
            "Handover" => "📤 Bàn giao",
            "Transfer" => "🔀 Chuyển ngăn",
            "Maintenance" => "🔧 Bảo trì",
            _ => actionType
        };

        #endregion

        #region Backup & Restore

        public async Task<ServiceResult<BackupResultDto>> CreateBackupAsync(string? customPath = null)
        {
            _logger.Information("Starting database backup");
            var stopwatch = Stopwatch.StartNew();
            
            try
            {
                var baseBackupFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Backups");
                string backupFolder;
                
                if (!string.IsNullOrEmpty(customPath))
                {
                    backupFolder = InputSanitizer.SanitizePath(customPath, baseBackupFolder);
                    _logger.Debug("Using custom backup path: {Path}", backupFolder);
                }
                else
                {
                    backupFolder = baseBackupFolder;
                }

                if (!Directory.Exists(backupFolder))
                    Directory.CreateDirectory(backupFolder);

                var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                var fileName = InputSanitizer.SanitizeFileName($"MorgueManager_Backup_{timestamp}.bak");
                var filePath = Path.Combine(backupFolder, fileName);

                var connectionString = _configuration.GetConnectionString("DefaultConnection");
                if (string.IsNullOrEmpty(connectionString))
                {
                    _logger.Error("Connection string 'DefaultConnection' not found");
                    return ServiceResult<BackupResultDto>.Fail("Không tìm thấy cấu hình kết nối database.");
                }

                var builder = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(connectionString);
                
                if (string.IsNullOrWhiteSpace(builder.InitialCatalog))
                {
                    _logger.Error("Database name is empty in connection string");
                    return ServiceResult<BackupResultDto>.Fail("Connection string không chứa tên database.");
                }
                
                string dbName;
                try
                {
                    dbName = InputSanitizer.SanitizeDatabaseName(builder.InitialCatalog);
                }
                catch (ArgumentException ex)
                {
                    _logger.Error(ex, "Database name sanitization failed: {DbName}", builder.InitialCatalog);
                    return ServiceResult<BackupResultDto>.Fail($"Tên database không hợp lệ: {ex.Message}");
                }

                _logger.Debug("Executing backup for database: {DbName} to {FilePath}", dbName, filePath);

                var sql = $@"
                    DECLARE @dbName NVARCHAR(128) = QUOTENAME(@p0)
                    DECLARE @backupPath NVARCHAR(500) = @p1
                    DECLARE @sql NVARCHAR(MAX) = N'BACKUP DATABASE ' + @dbName + N' TO DISK = N''' + REPLACE(@backupPath, '''', '''''') + N''' WITH FORMAT, INIT, NAME = N''MorgueManager Backup'''
                    EXEC sp_executesql @sql";

                await _context.Database.ExecuteSqlRawAsync(sql, dbName, filePath);

                stopwatch.Stop();

                var fileInfo = new FileInfo(filePath);
                var result = new BackupResultDto
                {
                    Success = true,
                    Message = "Sao lưu thành công!",
                    FilePath = filePath,
                    FileSizeBytes = fileInfo.Exists ? fileInfo.Length : 0,
                    Duration = stopwatch.Elapsed
                };

                _logger.Information("Backup completed: File={FileName}, Size={Size}, Duration={Duration}ms", 
                    fileName, FormatFileSize(result.FileSizeBytes), stopwatch.ElapsedMilliseconds);

                return ServiceResult<BackupResultDto>.Ok(result);
            }
            catch (UnauthorizedAccessException ex)
            {
                stopwatch.Stop();
                _logger.Error(ex, "Backup failed - unauthorized access");
                return ServiceResult<BackupResultDto>.Fail("Không có quyền truy cập thư mục sao lưu.");
            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
            {
                stopwatch.Stop();
                _logger.Error(ex, "Backup failed - SQL error");
                return ServiceResult<BackupResultDto>.Fail($"Lỗi SQL Server: {ex.Message}");
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.Error(ex, "Backup failed");
                return ServiceResult<BackupResultDto>.Fail($"Lỗi sao lưu: {ex.Message}");
            }
        }

        public async Task<ServiceResult<List<BackupInfoDto>>> GetBackupListAsync()
        {
            try
            {
                var backupFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Backups");
                if (!Directory.Exists(backupFolder))
                    return ServiceResult<List<BackupInfoDto>>.Ok(new List<BackupInfoDto>());

                var files = Directory.GetFiles(backupFolder, "*.bak")
                    .Select(f => new FileInfo(f))
                    .OrderByDescending(f => f.CreationTime)
                    .Select(f => new BackupInfoDto
                    {
                        FileName = f.Name,
                        FilePath = f.FullName,
                        CreatedDate = f.CreationTime,
                        FileSizeBytes = f.Length,
                        FileSizeDisplay = FormatFileSize(f.Length),
                        BackupType = f.Name.Contains("Auto") ? "Tự động" : "Thủ công",
                        IsValid = f.Length > 0
                    })
                    .ToList();

                return await Task.FromResult(ServiceResult<List<BackupInfoDto>>.Ok(files));
            }
            catch (Exception ex)
            {
                return ServiceResult<List<BackupInfoDto>>.Fail(ex.Message);
            }
        }

        public async Task<ServiceResult<bool>> RestoreBackupAsync(string backupPath)
        {
            _logger.Warning("Initiating database restore from: {Path}", backupPath);
            
            try
            {
                var baseBackupFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Backups");
                var fullPath = Path.GetFullPath(backupPath);
                var basePath = Path.GetFullPath(baseBackupFolder);
                
                if (!fullPath.StartsWith(basePath, StringComparison.OrdinalIgnoreCase))
                {
                    _logger.Error("Restore blocked - path traversal attempt: {Path}", backupPath);
                    return ServiceResult<bool>.Fail("Đường dẫn file sao lưu không được phép.");
                }

                if (!File.Exists(fullPath))
                {
                    _logger.Warning("Restore failed - file not found: {Path}", fullPath);
                    return ServiceResult<bool>.Fail("File sao lưu không tồn tại!");
                }

                if (!fullPath.EndsWith(".bak", StringComparison.OrdinalIgnoreCase))
                {
                    _logger.Warning("Restore blocked - invalid file extension: {Path}", fullPath);
                    return ServiceResult<bool>.Fail("File sao lưu không hợp lệ.");
                }

                var connectionString = _configuration.GetConnectionString("DefaultConnection");
                var builder = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(connectionString);
                
                var dbName = InputSanitizer.SanitizeDatabaseName(builder.InitialCatalog);
                if (string.IsNullOrEmpty(dbName))
                    return ServiceResult<bool>.Fail("Database name không hợp lệ.");

                _logger.Warning("Restoring database {DbName} from {Path}", dbName, fullPath);

                var sql = $@"
                    DECLARE @dbName NVARCHAR(128) = QUOTENAME(@p0)
                    DECLARE @backupPath NVARCHAR(500) = @p1
                    DECLARE @sql NVARCHAR(MAX) = N'USE master; ALTER DATABASE ' + @dbName + N' SET SINGLE_USER WITH ROLLBACK IMMEDIATE; RESTORE DATABASE ' + @dbName + N' FROM DISK = N''' + REPLACE(@backupPath, '''', '''''') + N''' WITH REPLACE; ALTER DATABASE ' + @dbName + N' SET MULTI_USER;'
                    EXEC sp_executesql @sql";

                await _context.Database.ExecuteSqlRawAsync(sql, dbName, fullPath);

                _logger.Warning("Database restore completed successfully");
                return ServiceResult<bool>.Ok(true, "Khôi phục thành công! Vui lòng khởi động lại ứng dụng.");
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Database restore failed");
                return ServiceResult<bool>.Fail($"Lỗi khôi phục: {ex.Message}");
            }
        }

        public async Task<ServiceResult<bool>> DeleteBackupAsync(string backupPath)
        {
            try
            {
                // === VALIDATE BACKUP PATH ===
                var baseBackupFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Backups");
                
                // Ensure backup path is within allowed directory
                var fullPath = Path.GetFullPath(backupPath);
                var basePath = Path.GetFullPath(baseBackupFolder);
                
                if (!fullPath.StartsWith(basePath, StringComparison.OrdinalIgnoreCase))
                    return ServiceResult<bool>.Fail("Đường dẫn file không được phép.");

                // Validate file extension
                if (!fullPath.EndsWith(".bak", StringComparison.OrdinalIgnoreCase))
                    return ServiceResult<bool>.Fail("Chỉ được xóa file sao lưu (.bak).");

                if (File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                    return await Task.FromResult(ServiceResult<bool>.Ok(true, "Đã xóa bản sao lưu."));
                }
                return ServiceResult<bool>.Fail("File không tồn tại.");
            }
            catch (UnauthorizedAccessException)
            {
                return ServiceResult<bool>.Fail("Không có quyền xóa file.");
            }
            catch (Exception ex)
            {
                return ServiceResult<bool>.Fail(ex.Message);
            }
        }

        public async Task<ServiceResult<byte[]>> ExportDataAsync(string exportType, string format)
        {
            // TODO: Implement export to Excel/JSON
            return await Task.FromResult(ServiceResult<byte[]>.Fail("Chức năng đang phát triển"));
        }

        public async Task<ServiceResult<int>> ImportDataAsync(string importType, byte[] fileData)
        {
            // TODO: Implement import from Excel/JSON  
            return await Task.FromResult(ServiceResult<int>.Fail("Chức năng đang phát triển"));
        }

        private static string FormatFileSize(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB" };
            int order = 0;
            double len = bytes;
            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len /= 1024;
            }
            return $"{len:0.##} {sizes[order]}";
        }

        #endregion

        #region System Dashboard

        public async Task<ServiceResult<SystemDashboardDto>> GetSystemDashboardAsync()
        {
            try
            {
                var today = DateTime.Today;
                var weekStart = today.AddDays(-(int)today.DayOfWeek);
                var monthStart = new DateTime(today.Year, today.Month, 1);

                var dashboard = new SystemDashboardDto
                {
                    // Users
                    TotalUsers = await _context.Users.CountAsync(),
                    ActiveUsers = await _context.Users.CountAsync(u => u.IsActive && !u.IsDeleted),

                    // Corpses
                    TotalCorpses = await _context.Corpses.CountAsync(c => !c.IsDeleted),
                    CorpsesInStorage = await _context.Corpses.CountAsync(c => c.Status == CorpseStatus.InStorage && !c.IsDeleted),

                    // Storages
                    TotalStorages = await _context.Storages.CountAsync(),
                    AvailableStorages = await _context.Storages.CountAsync(s => s.State == StorageState.Available),

                    // Activities
                    TodayActions = await _context.ActivityLogs.CountAsync(a => a.ActionTime.Date == today),
                    ThisWeekActions = await _context.ActivityLogs.CountAsync(a => a.ActionTime.Date >= weekStart),
                    ThisMonthActions = await _context.ActivityLogs.CountAsync(a => a.ActionTime.Date >= monthStart),

                    // System Info
                    ServerTime = DateTime.Now,
                    SystemVersion = "1.0.0"
                };

                // Alerts
                dashboard.Alerts = await GetSystemAlertsAsync();

                // Last 7 days stats
                dashboard.Last7DaysStats = await GetLast7DaysStatsAsync();

                // Backup info
                var backupResult = await GetBackupListAsync();
                if (backupResult.Success && backupResult.Data?.Count > 0)
                    dashboard.LastBackupDate = backupResult.Data.First().CreatedDate.ToString("dd/MM/yyyy HH:mm");
                else
                    dashboard.LastBackupDate = "Chưa có";

                return ServiceResult<SystemDashboardDto>.Ok(dashboard);
            }
            catch (Exception ex)
            {
                return ServiceResult<SystemDashboardDto>.Fail(ex.Message);
            }
        }

        private async Task<List<SystemAlertDto>> GetSystemAlertsAsync()
        {
            var alerts = new List<SystemAlertDto>();

            // Kiểm tra ngăn quá hạn
            var warningThreshold = 30;
            var config = await _context.SystemConfigs.FirstOrDefaultAsync(c => c.Key == "WarningThreshold");
            if (config != null && int.TryParse(config.Value, out var w)) warningThreshold = w;

            var overdueCount = await _context.Corpses.CountAsync(c =>
                c.Status == CorpseStatus.InStorage && !c.IsDeleted &&
                c.ReceptionTime.AddDays(warningThreshold) <= DateTime.Now);

            if (overdueCount > 0)
            {
                alerts.Add(new SystemAlertDto
                {
                    AlertType = "Warning",
                    Title = "Cảnh báo quá hạn",
                    Message = $"Có {overdueCount} thi thể đã quá hạn lưu trữ",
                    CreatedAt = DateTime.Now,
                    Icon = "⚠️"
                });
            }

            // Kiểm tra ngăn bảo trì
            var maintenanceCount = await _context.Storages.CountAsync(s => s.State == StorageState.Maintenance);
            if (maintenanceCount > 0)
            {
                alerts.Add(new SystemAlertDto
                {
                    AlertType = "Info",
                    Title = "Ngăn đang bảo trì",
                    Message = $"Có {maintenanceCount} ngăn đang trong quá trình bảo trì",
                    CreatedAt = DateTime.Now,
                    Icon = "🔧"
                });
            }

            // Kiểm tra công suất
            var totalStorages = await _context.Storages.CountAsync();
            var occupiedStorages = await _context.Storages.CountAsync(s => s.State == StorageState.Occupied);
            var usagePercent = totalStorages > 0 ? (double)occupiedStorages / totalStorages * 100 : 0;

            if (usagePercent >= 90)
            {
                alerts.Add(new SystemAlertDto
                {
                    AlertType = "Error",
                    Title = "Công suất gần đầy",
                    Message = $"Kho lạnh đã sử dụng {usagePercent:F1}% công suất",
                    CreatedAt = DateTime.Now,
                    Icon = "🚨"
                });
            }

            return alerts;
        }

        private async Task<List<DailyStatsDto>> GetLast7DaysStatsAsync()
        {
            var stats = new List<DailyStatsDto>();
            var today = DateTime.Today;

            for (int i = 6; i >= 0; i--)
            {
                var date = today.AddDays(-i);
                stats.Add(new DailyStatsDto
                {
                    Date = date,
                    DateDisplay = date.ToString("dd/MM"),
                    NewCorpses = await _context.Corpses.CountAsync(c => c.CreatedDate.Date == date),
                    HandedOver = await _context.Corpses.CountAsync(c => c.HandoverTime.HasValue && c.HandoverTime.Value.Date == date),
                    TotalActions = await _context.ActivityLogs.CountAsync(a => a.ActionTime.Date == date)
                });
            }

            return stats;
        }

        public async Task<ServiceResult<Dictionary<string, bool>>> HealthCheckAsync()
        {
            var health = new Dictionary<string, bool>();

            try
            {
                // Database connection
                health["Database"] = await _context.Database.CanConnectAsync();

                // Check tables
                health["Users"] = await _context.Users.AnyAsync();
                health["Storages"] = await _context.Storages.AnyAsync();

                // Check backup folder
                var backupFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Backups");
                health["BackupFolder"] = Directory.Exists(backupFolder) || TryCreateDirectory(backupFolder);

                return ServiceResult<Dictionary<string, bool>>.Ok(health);
            }
            catch (Exception ex)
            {
                health["Error"] = false;
                return ServiceResult<Dictionary<string, bool>>.Fail(ex.Message);
            }
        }

        private static bool TryCreateDirectory(string path)
        {
            try { Directory.CreateDirectory(path); return true; }
            catch { return false; }
        }

        #endregion
    }
}
