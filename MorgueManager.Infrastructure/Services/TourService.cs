using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MorgueManager.Core.Common;
using MorgueManager.Core.DTOs;
using MorgueManager.Core.Entities;
using MorgueManager.Core.Interfaces.Services;
using MorgueManager.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace MorgueManager.Infrastructure.Services
{
    public class TourService : ITourService
    {
        private readonly MorgueDbContext _context;
        private readonly ILogger<TourService> _logger;

        public TourService(MorgueDbContext context, ILogger<TourService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<ServiceResult<TourDto>> GetModuleTourAsync(string moduleName)
        {
            try
            {
                var tour = GetTourConfiguration(moduleName);
                return ServiceResult<TourDto>.Ok(tour);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting tour for module {ModuleName}", moduleName);
                return ServiceResult<TourDto>.Fail("Không thể tải tour configuration");
            }
        }

        public async Task<ServiceResult<List<TourDto>>> GetAllToursAsync()
        {
            try
            {
                var tours = new List<TourDto>
                {
                    GetTourConfiguration("Dashboard"),
                    GetTourConfiguration("Storage"),
                    GetTourConfiguration("Corpse"),
                    GetTourConfiguration("Reports"),
                    GetTourConfiguration("Shift"),
                    GetTourConfiguration("Admin")
                };

                return ServiceResult<List<TourDto>>.Ok(tours);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all tours");
                return ServiceResult<List<TourDto>>.Fail("Không thể tải danh sách tours");
            }
        }

        public async Task<ServiceResult<UserTourProgressDto>> GetUserProgressAsync(int userId, string moduleName)
        {
            try
            {
                var progress = await _context.UserTourProgresses
                    .FirstOrDefaultAsync(x => x.UserId == userId && x.ModuleName == moduleName);

                if (progress == null)
                {
                    return ServiceResult<UserTourProgressDto>.Ok(null!);
                }

                var dto = MapToDto(progress);
                return ServiceResult<UserTourProgressDto>.Ok(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user progress for user {UserId}, module {ModuleName}", userId, moduleName);
                return ServiceResult<UserTourProgressDto>.Fail("Không thể tải progress");
            }
        }

        public async Task<ServiceResult<List<UserTourProgressDto>>> GetAllUserProgressAsync(int userId)
        {
            try
            {
                var progresses = await _context.UserTourProgresses
                    .Where(x => x.UserId == userId)
                    .ToListAsync();

                var dtos = progresses.Select(MapToDto).ToList();
                return ServiceResult<List<UserTourProgressDto>>.Ok(dtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all user progress for user {UserId}", userId);
                return ServiceResult<List<UserTourProgressDto>>.Fail("Không thể tải progress");
            }
        }

        public async Task<ServiceResult<TourResponse>> StartTourAsync(int userId, StartTourRequest request)
        {
            try
            {
                var tour = GetTourConfiguration(request.ModuleName);
                var progress = await _context.UserTourProgresses
                    .FirstOrDefaultAsync(x => x.UserId == userId && x.ModuleName == request.ModuleName);

                if (progress == null)
                {
                    progress = new UserTourProgress
                    {
                        UserId = userId,
                        ModuleName = request.ModuleName,
                        CurrentStep = 1,
                        LastViewedDate = DateTime.Now,
                        ViewCount = 1
                    };
                    _context.UserTourProgresses.Add(progress);
                }
                else
                {
                    if (request.ForceRestart)
                    {
                        progress.CurrentStep = 1;
                        progress.IsCompleted = false;
                        progress.CompletedStepsJson = "[]";
                    }
                    progress.LastViewedDate = DateTime.Now;
                    progress.ViewCount++;
                }

                await _context.SaveChangesAsync();

                var response = new TourResponse
                {
                    Success = true,
                    Message = "Tour started successfully",
                    Tour = tour,
                    Progress = MapToDto(progress),
                    ShouldShowTour = true
                };

                return ServiceResult<TourResponse>.Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error starting tour for user {UserId}, module {ModuleName}", userId, request.ModuleName);
                return ServiceResult<TourResponse>.Fail("Không thể bắt đầu tour");
            }
        }

        public async Task<ServiceResult<bool>> UpdateProgressAsync(int userId, UpdateTourProgressRequest request)
        {
            try
            {
                var progress = await _context.UserTourProgresses
                    .FirstOrDefaultAsync(x => x.UserId == userId && x.ModuleName == request.ModuleName);

                if (progress == null)
                {
                    return ServiceResult<bool>.Fail("Progress không tồn tại");
                }

                var completedSteps = JsonSerializer.Deserialize<List<int>>(progress.CompletedStepsJson) ?? new List<int>();
                if (!completedSteps.Contains(request.StepNumber))
                {
                    completedSteps.Add(request.StepNumber);
                    progress.CompletedStepsJson = JsonSerializer.Serialize(completedSteps);
                }

                progress.CurrentStep = request.StepNumber;
                progress.LastViewedDate = DateTime.Now;
                progress.NeverShowAgain = request.NeverShowAgain;

                if (request.IsCompleted)
                {
                    progress.IsCompleted = true;
                    progress.CompletedDate = DateTime.Now;
                }

                await _context.SaveChangesAsync();
                return ServiceResult<bool>.Ok(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating progress for user {UserId}, module {ModuleName}", userId, request.ModuleName);
                return ServiceResult<bool>.Fail("Không thể cập nhật progress");
            }
        }

        public async Task<ServiceResult<bool>> MarkTourCompletedAsync(int userId, string moduleName)
        {
            try
            {
                var progress = await _context.UserTourProgresses
                    .FirstOrDefaultAsync(x => x.UserId == userId && x.ModuleName == moduleName);

                if (progress == null)
                {
                    return ServiceResult<bool>.Fail("Progress không tồn tại");
                }

                progress.IsCompleted = true;
                progress.CompletedDate = DateTime.Now;
                await _context.SaveChangesAsync();

                return ServiceResult<bool>.Ok(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error marking tour completed for user {UserId}, module {ModuleName}", userId, moduleName);
                return ServiceResult<bool>.Fail("Không thể hoàn thành tour");
            }
        }

        public async Task<ServiceResult<bool>> SkipTourAsync(int userId, string moduleName, bool neverShowAgain = false)
        {
            try
            {
                var progress = await _context.UserTourProgresses
                    .FirstOrDefaultAsync(x => x.UserId == userId && x.ModuleName == moduleName);

                if (progress == null)
                {
                    progress = new UserTourProgress
                    {
                        UserId = userId,
                        ModuleName = moduleName,
                        NeverShowAgain = neverShowAgain,
                        SkipCount = 1
                    };
                    _context.UserTourProgresses.Add(progress);
                }
                else
                {
                    progress.NeverShowAgain = neverShowAgain;
                    progress.SkipCount++;
                }

                await _context.SaveChangesAsync();
                return ServiceResult<bool>.Ok(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error skipping tour for user {UserId}, module {ModuleName}", userId, moduleName);
                return ServiceResult<bool>.Fail("Không thể skip tour");
            }
        }

        public async Task<ServiceResult<bool>> ResetTourAsync(int userId, ResetTourRequest request)
        {
            try
            {
                if (request.ResetAllModules)
                {
                    var allProgresses = await _context.UserTourProgresses
                        .Where(x => x.UserId == userId)
                        .ToListAsync();

                    _context.UserTourProgresses.RemoveRange(allProgresses);
                }
                else if (!string.IsNullOrEmpty(request.ModuleName))
                {
                    var progress = await _context.UserTourProgresses
                        .FirstOrDefaultAsync(x => x.UserId == userId && x.ModuleName == request.ModuleName);

                    if (progress != null)
                    {
                        _context.UserTourProgresses.Remove(progress);
                    }
                }

                await _context.SaveChangesAsync();
                return ServiceResult<bool>.Ok(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error resetting tour for user {UserId}", userId);
                return ServiceResult<bool>.Fail("Không thể reset tour");
            }
        }

        public async Task<ServiceResult<bool>> ShouldShowTourAsync(int userId, string moduleName)
        {
            try
            {
                var progress = await _context.UserTourProgresses
                    .FirstOrDefaultAsync(x => x.UserId == userId && x.ModuleName == moduleName);

                if (progress == null)
                    return ServiceResult<bool>.Ok(true);

                if (progress.NeverShowAgain || progress.IsCompleted)
                    return ServiceResult<bool>.Ok(false);

                return ServiceResult<bool>.Ok(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking should show tour for user {UserId}, module {ModuleName}", userId, moduleName);
                return ServiceResult<bool>.Ok(false);
            }
        }

        public async Task<ServiceResult<TourStatisticsDto>> GetTourStatisticsAsync(string moduleName)
        {
            try
            {
                var progresses = await _context.UserTourProgresses
                    .Where(x => x.ModuleName == moduleName)
                    .ToListAsync();

                var totalUsers = await _context.Users.CountAsync(x => x.IsActive);
                var completedUsers = progresses.Count(x => x.IsCompleted);
                var inProgressUsers = progresses.Count(x => !x.IsCompleted && !x.NeverShowAgain);
                var skippedUsers = progresses.Count(x => x.NeverShowAgain);

                var stats = new TourStatisticsDto
                {
                    ModuleName = moduleName,
                    TotalUsers = totalUsers,
                    CompletedUsers = completedUsers,
                    InProgressUsers = inProgressUsers,
                    SkippedUsers = skippedUsers,
                    CompletionRate = totalUsers > 0 ? Math.Round((double)completedUsers / totalUsers * 100, 2) : 0,
                    AverageStepsCompleted = progresses.Count > 0 ? Math.Round(progresses.Average(x => x.CurrentStep), 2) : 0,
                    LastUpdated = DateTime.Now
                };

                return ServiceResult<TourStatisticsDto>.Ok(stats);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting tour statistics for module {ModuleName}", moduleName);
                return ServiceResult<TourStatisticsDto>.Fail("Không thể tải statistics");
            }
        }

        public async Task<ServiceResult<List<TourStatisticsDto>>> GetAllTourStatisticsAsync()
        {
            try
            {
                var modules = new[] { "Dashboard", "Storage", "Corpse", "Reports", "Shift", "Admin" };
                var allStats = new List<TourStatisticsDto>();

                foreach (var module in modules)
                {
                    var result = await GetTourStatisticsAsync(module);
                    if (result.Success && result.Data != null)
                    {
                        allStats.Add(result.Data);
                    }
                }

                return ServiceResult<List<TourStatisticsDto>>.Ok(allStats);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all tour statistics");
                return ServiceResult<List<TourStatisticsDto>>.Fail("Không thể tải statistics");
            }
        }

        #region Private Helper Methods

        private UserTourProgressDto MapToDto(UserTourProgress entity)
        {
            var completedSteps = JsonSerializer.Deserialize<List<int>>(entity.CompletedStepsJson) ?? new List<int>();

            return new UserTourProgressDto
            {
                Id = entity.Id,
                UserId = entity.UserId,
                ModuleName = entity.ModuleName,
                CurrentStep = entity.CurrentStep,
                IsCompleted = entity.IsCompleted,
                NeverShowAgain = entity.NeverShowAgain,
                LastViewedDate = entity.LastViewedDate,
                CompletedDate = entity.CompletedDate,
                CompletedSteps = completedSteps,
                ViewCount = entity.ViewCount,
                SkipCount = entity.SkipCount
            };
        }

        private TourDto GetTourConfiguration(string moduleName)
        {
            return moduleName switch
            {
                "Dashboard" => GetDashboardTour(),
                "Storage" => GetStorageTour(),
                "Corpse" => GetCorpseTour(),
                "Reports" => GetReportsTour(),
                "Shift" => GetShiftTour(),
                "Admin" => GetAdminTour(),
                _ => throw new ArgumentException($"Unknown module: {moduleName}")
            };
        }

        private TourDto GetDashboardTour()
        {
            return new TourDto
            {
                Id = 1,
                ModuleName = "Dashboard",
                Title = "Hướng dẫn Dashboard",
                Description = "Tìm hiểu cách sử dụng Dashboard để theo dõi hệ thống",
                TotalSteps = 5,
                IsEnabled = true,
                Version = "1.0",
                Steps = new List<TourStepDto>
                {
                    new TourStepDto
                    {
                        Id = 1,
                        StepNumber = 1,
                        Title = "🎉 Chào mừng đến với Dashboard",
                        Description = "Dashboard là trung tâm điều khiển của hệ thống. Tại đây bạn có thể xem tổng quan về tình trạng hoạt động, thống kê và các thông báo quan trọng.",
                        Position = TourStepPosition.Center,
                        Icon = "🏠",
                        NextButtonText = "Tiếp theo →"
                    },
                    new TourStepDto
                    {
                        Id = 2,
                        StepNumber = 2,
                        Title = "📊 Các thẻ KPI",
                        Description = "Các thẻ KPI hiển thị số liệu quan trọng: Tổng thể đang lưu giữ, Dạng lưu trữ, Đã bàn giao trong tuần, và Tỷ lệ lưu trữ. Click vào từng thẻ để xem chi tiết.",
                        TargetElementId = "kpi-cards-container",
                        Position = TourStepPosition.Bottom,
                        Icon = "📋"
                    },
                    new TourStepDto
                    {
                        Id = 3,
                        StepNumber = 3,
                        Title = "📈 Biểu đồ thống kê",
                        Description = "Biểu đồ hiển thị xu hướng tiếp nhận và bàn giao theo thời gian. Sử dụng để phân tích và dự đoán nhu cầu.",
                        TargetElementId = "chart-section",
                        Position = TourStepPosition.Bottom,
                        Icon = "📊"
                    },
                    new TourStepDto
                    {
                        Id = 4,
                        StepNumber = 4,
                        Title = "🏢 Thống kê theo khu vực",
                        Description = "Xem tình trạng sử dụng của từng Zone (A, B, C...). Màu sắc và phần trăm cho biết mức độ đầy của khu vực.",
                        TargetElementId = "zone-stats-section",
                        Position = TourStepPosition.Top,
                        Icon = "🗂️"
                    },
                    new TourStepDto
                    {
                        Id = 5,
                        StepNumber = 5,
                        Title = "📝 Lịch sử hoạt động",
                        Description = "Theo dõi các hoạt động gần đây trong hệ thống: tiếp nhận, bàn giao, chuyển ngăn, v.v. Giúp kiểm soát và audit.",
                        TargetElementId = "activity-log-section",
                        Position = TourStepPosition.Top,
                        Icon = "📜",
                        NextButtonText = "Hoàn thành ✓"
                    }
                }
            };
        }

        private TourDto GetStorageTour()
        {
            return new TourDto
            {
                Id = 2,
                ModuleName = "Storage",
                Title = "Hướng dẫn Quản lý Ngăn",
                Description = "Tìm hiểu cách quản lý và theo dõi các ngăn lưu giữ",
                TotalSteps = 4,
                IsEnabled = true,
                Version = "1.0",
                Steps = new List<TourStepDto>
                {
                    new TourStepDto
                    {
                        Id = 1,
                        StepNumber = 1,
                        Title = "🗺️ Sơ đồ ngăn lưu giữ",
                        Description = "Đây là sơ đồ hiển thị tất cả các ngăn trong hệ thống. Mỗi ô vuông đại diện cho một ngăn.",
                        TargetElementId = "storage-map-container",
                        Position = TourStepPosition.Bottom,
                        Icon = "🗺️"
                    },
                    new TourStepDto
                    {
                        Id = 2,
                        StepNumber = 2,
                        Title = "🏷️ Chuyển đổi khu vực",
                        Description = "Sử dụng các tab để chuyển giữa các Zone khác nhau (Zone A, B, C...). Mỗi zone có số lượng ngăn riêng.",
                        TargetElementId = "zone-tabs",
                        Position = TourStepPosition.Bottom,
                        Icon = "📑"
                    },
                    new TourStepDto
                    {
                        Id = 3,
                        StepNumber = 3,
                        Title = "🎨 Màu sắc trạng thái",
                        Description = "Màu xanh: Trống, Màu xanh dương: Đang có người, Màu vàng: Bảo trì. Click vào legend để filter.",
                        TargetElementId = "slot-legend",
                        Position = TourStepPosition.Top,
                        Icon = "🎨"
                    },
                    new TourStepDto
                    {
                        Id = 4,
                        StepNumber = 4,
                        Title = "⚙️ Thao tác với ngăn",
                        Description = "Click vào ngăn để xem chi tiết và thực hiện các thao tác: Xem thông tin, Chuyển trạng thái, Bảo trì.",
                        TargetElementId = "storage-detail-actions",
                        Position = TourStepPosition.Left,
                        Icon = "⚙️",
                        NextButtonText = "Hoàn thành ✓"
                    }
                }
            };
        }

        private TourDto GetCorpseTour()
        {
            return new TourDto
            {
                Id = 3,
                ModuleName = "Corpse",
                Title = "Hướng dẫn Quản lý Thi thể",
                Description = "Học cách tiếp nhận, quản lý và bàn giao thi thể",
                TotalSteps = 6,
                IsEnabled = true,
                Version = "1.0",
                Steps = new List<TourStepDto>
                {
                    new TourStepDto
                    {
                        Id = 1,
                        StepNumber = 1,
                        Title = "📋 Danh sách thi thể",
                        Description = "Xem danh sách tất cả thi thể đang quản lý. Sử dụng search và filter để tìm nhanh.",
                        TargetElementId = "corpse-list-container",
                        Position = TourStepPosition.Bottom,
                        Icon = "📋"
                    },
                    new TourStepDto
                    {
                        Id = 2,
                        StepNumber = 2,
                        Title = "➕ Tiếp nhận thi thể mới",
                        Description = "Click nút 'Tiếp nhận' để thêm thi thể mới vào hệ thống. Form sẽ hướng dẫn các thông tin cần thiết.",
                        TargetElementId = "create-corpse-button",
                        Position = TourStepPosition.Bottom,
                        Icon = "➕"
                    },
                    new TourStepDto
                    {
                        Id = 3,
                        StepNumber = 3,
                        Title = "✅ Validation form",
                        Description = "Các trường có dấu * là bắt buộc. Hệ thống sẽ tự động validate dữ liệu và hiển thị lỗi nếu có.",
                        TargetElementId = "corpse-form",
                        Position = TourStepPosition.Right,
                        Icon = "✅"
                    },
                    new TourStepDto
                    {
                        Id = 4,
                        StepNumber = 4,
                        Title = "🗄️ Chọn ngăn lưu giữ",
                        Description = "Chọn ngăn trống để lưu giữ. Hệ thống chỉ hiển thị các ngăn đang available.",
                        TargetElementId = "storage-selector",
                        Position = TourStepPosition.Left,
                        Icon = "🗄️"
                    },
                    new TourStepDto
                    {
                        Id = 5,
                        StepNumber = 5,
                        Title = "👁️ Xem chi tiết",
                        Description = "Click vào thi thể để xem thông tin chi tiết: thông tin cá nhân, tài sản, lịch sử hoạt động.",
                        TargetElementId = "corpse-detail-tabs",
                        Position = TourStepPosition.Left,
                        Icon = "👁️"
                    },
                    new TourStepDto
                    {
                        Id = 6,
                        StepNumber = 6,
                        Title = "📜 Lịch sử hoạt động",
                        Description = "Xem toàn bộ lịch sử: tiếp nhận, chuyển ngăn, bàn giao. Mọi thao tác đều được ghi lại.",
                        TargetElementId = "activity-history-section",
                        Position = TourStepPosition.Top,
                        Icon = "📜",
                        NextButtonText = "Hoàn thành ✓"
                    }
                }
            };
        }

        private TourDto GetReportsTour()
        {
            return new TourDto
            {
                Id = 4,
                ModuleName = "Reports",
                Title = "Hướng dẫn Báo cáo",
                Description = "Tạo và xuất các báo cáo thống kê",
                TotalSteps = 3,
                IsEnabled = true,
                Version = "1.0",
                Steps = new List<TourStepDto>
                {
                    new TourStepDto
                    {
                        Id = 1,
                        StepNumber = 1,
                        Title = "📊 Loại báo cáo",
                        Description = "Chọn loại báo cáo bạn muốn: Báo cáo tổng hợp, Báo cáo theo khu vực, Báo cáo doanh thu, v.v.",
                        TargetElementId = "report-type-selector",
                        Position = TourStepPosition.Bottom,
                        Icon = "📊"
                    },
                    new TourStepDto
                    {
                        Id = 2,
                        StepNumber = 2,
                        Title = "🔍 Lọc và tham số",
                        Description = "Chọn khoảng thời gian, khu vực, và các tham số khác để tùy chỉnh báo cáo theo nhu cầu.",
                        TargetElementId = "report-filters",
                        Position = TourStepPosition.Bottom,
                        Icon = "🔍"
                    },
                    new TourStepDto
                    {
                        Id = 3,
                        StepNumber = 3,
                        Title = "💾 Xuất báo cáo",
                        Description = "Xuất báo cáo sang Excel, PDF hoặc in trực tiếp. Báo cáo sẽ được tải về máy của bạn.",
                        TargetElementId = "export-buttons",
                        Position = TourStepPosition.Left,
                        Icon = "💾",
                        NextButtonText = "Hoàn thành ✓"
                    }
                }
            };
        }

        private TourDto GetShiftTour()
        {
            return new TourDto
            {
                Id = 5,
                ModuleName = "Shift",
                Title = "Hướng dẫn Quản lý Ca",
                Description = "Tìm hiểu cách quản lý và theo dõi ca làm việc",
                TotalSteps = 3,
                IsEnabled = true,
                Version = "1.0",
                Steps = new List<TourStepDto>
                {
                    new TourStepDto
                    {
                        Id = 1,
                        StepNumber = 1,
                        Title = "🕒 Thời gian ca làm việc",
                        Description = "Ca làm việc được phân chia theo khung giờ. Xem và chỉnh sửa thời gian cho từng ca.",
                        TargetElementId = "shift-time-container",
                        Position = TourStepPosition.Top,
                        Icon = "🕒",
                        NextButtonText = "Tiếp theo →"
                    },
                    new TourStepDto
                    {
                        Id = 2,
                        StepNumber = 2,
                        Title = "👥 Nhân viên trong ca",
                        Description = "Xem danh sách nhân viên làm việc trong ca. Có thể thêm, sửa, xóa nhân viên trong ca.",
                        TargetElementId = "shift-employee-container",
                        Position = TourStepPosition.Top,
                        Icon = "👥"
                    },
                    new TourStepDto
                    {
                        Id = 3,
                        StepNumber = 3,
                        Title = "🔔 Thông báo và nhắc việc",
                        Description = "Thiết lập thông báo cho các sự kiện quan trọng trong ca: bắt đầu, kết thúc, và nhắc việc riêng cho từng nhân viên.",
                        TargetElementId = "shift-notification-container",
                        Position = TourStepPosition.Top,
                        Icon = "🔔",
                        NextButtonText = "Hoàn thành ✓"
                    }
                }
            };
        }

        private TourDto GetAdminTour()
        {
            return new TourDto
            {
                Id = 6,
                ModuleName = "Admin",
                Title = "Hướng dẫn Quản trị viên",
                Description = "Tìm hiểu các chức năng quản trị hệ thống",
                TotalSteps = 4,
                IsEnabled = true,
                Version = "1.0",
                Steps = new List<TourStepDto>
                {
                    new TourStepDto
                    {
                        Id = 1,
                        StepNumber = 1,
                        Title = "⚙️ Cấu hình hệ thống",
                        Description = "Thiết lập các tham số chung của hệ thống: tên công ty, địa chỉ, thông tin liên hệ.",
                        TargetElementId = "admin-system-config",
                        Position = TourStepPosition.Top,
                        Icon = "⚙️",
                        NextButtonText = "Tiếp theo →"
                    },
                    new TourStepDto
                    {
                        Id = 2,
                        StepNumber = 2,
                        Title = "🛠️ Quản lý người dùng",
                        Description = "Thêm, sửa, xóa người dùng trong hệ thống. Phân quyền truy cập cho từng người dùng.",
                        TargetElementId = "admin-user-management",
                        Position = TourStepPosition.Top,
                        Icon = "🛠️"
                    },
                    new TourStepDto
                    {
                        Id = 3,
                        StepNumber = 3,
                        Title = "📊 Theo dõi hoạt động",
                        Description = "Xem báo cáo và thống kê về hoạt động của hệ thống: số liệu người dùng, hoạt động trong ngày, v.v.",
                        TargetElementId = "admin-activity-monitor",
                        Position = TourStepPosition.Top,
                        Icon = "📊"
                    },
                    new TourStepDto
                    {
                        Id = 4,
                        StepNumber = 4,
                        Title = "📚 Trợ giúp và hỗ trợ",
                        Description = "Truy cập tài liệu hướng dẫn sử dụng, câu hỏi thường gặp và hỗ trợ trực tuyến.",
                        TargetElementId = "admin-help-support",
                        Position = TourStepPosition.Top,
                        Icon = "📚",
                        NextButtonText = "Hoàn thành ✓"
                    }
                }
            };
        }

        #endregion
    }
}
