using Microsoft.Extensions.Logging;
using MorgueManager.Core.Enums;
using MorgueManager.Core.Interfaces.Services;

namespace MorgueManager.Infrastructure.Services;

/// <summary>
/// Implementation của Permission Service
/// Simplified version - assumes role-based permissions
/// </summary>
public class PermissionService : IPermissionService
{
    private readonly ILogger<PermissionService> _logger;

    // Mapping vai trò -> quyền hạn
    private static readonly Dictionary<string, List<ReportPermission>> RolePermissions = new()
    {
        ["Admin"] = new List<ReportPermission>
        {
            ReportPermission.ViewReports,
            ReportPermission.PreviewReports,
            ReportPermission.ExportPdf,
            ReportPermission.ExportExcel,
            ReportPermission.SendEmail,
            ReportPermission.ScheduleReports,
            ReportPermission.ManageTemplates,
            ReportPermission.ViewAuditLog,
            ReportPermission.DeleteReports
        },
        ["User"] = new List<ReportPermission>
        {
            ReportPermission.ViewReports,
            ReportPermission.PreviewReports
        },
        ["Manager"] = new List<ReportPermission>
        {
            ReportPermission.ViewReports,
            ReportPermission.PreviewReports,
            ReportPermission.ExportPdf,
            ReportPermission.ExportExcel
        }
    };

    public PermissionService(ILogger<PermissionService> logger)
    {
        _logger = logger;
    }

    public Task<bool> HasPermissionAsync(string username, ReportPermission permission)
    {
        // Simplified: Check based on username pattern
        // In real app, query database for user roles
        var role = GetUserRole(username);
        
        if (RolePermissions.TryGetValue(role, out var permissions))
        {
            return Task.FromResult(permissions.Contains(permission));
        }

        return Task.FromResult(false);
    }

    public Task<bool> IsAdminAsync(string username)
    {
        var role = GetUserRole(username);
        return Task.FromResult(role == "Admin");
    }

    public Task<List<ReportPermission>> GetUserPermissionsAsync(string username)
    {
        var role = GetUserRole(username);
        
        if (RolePermissions.TryGetValue(role, out var permissions))
        {
            return Task.FromResult(permissions);
        }

        return Task.FromResult(new List<ReportPermission>());
    }

    public async Task EnsurePermissionAsync(string username, ReportPermission permission)
    {
        var hasPermission = await HasPermissionAsync(username, permission);
        
        if (!hasPermission)
        {
            _logger.LogWarning(
                "Permission denied: User {Username} attempted to use {Permission}",
                username, permission);
            
            throw new UnauthorizedAccessException(
                $"Bạn không có quyền: {GetPermissionDisplayName(permission)}");
        }
    }

    /// <summary>
    /// Lấy role của user (simplified)
    /// Trong thực tế, query từ database hoặc authentication system
    /// </summary>
    private string GetUserRole(string username)
    {
        // Simplified logic:
        // - username contains "admin" → Admin role
        // - username contains "manager" → Manager role
        // - others → User role
        
        var lowerUsername = username.ToLower();
        
        if (lowerUsername.Contains("admin"))
            return "Admin";
        
        if (lowerUsername.Contains("manager"))
            return "Manager";
        
        return "User";
    }

    /// <summary>
    /// Lấy tên hiển thị của quyền
    /// </summary>
    private string GetPermissionDisplayName(ReportPermission permission)
    {
        return permission switch
        {
            ReportPermission.ViewReports => "Xem báo cáo",
            ReportPermission.PreviewReports => "Xem trước báo cáo",
            ReportPermission.ExportPdf => "Xuất PDF",
            ReportPermission.ExportExcel => "Xuất Excel",
            ReportPermission.SendEmail => "Gửi email báo cáo",
            ReportPermission.ScheduleReports => "Lên lịch báo cáo",
            ReportPermission.ManageTemplates => "Quản lý template",
            ReportPermission.ViewAuditLog => "Xem audit log",
            ReportPermission.DeleteReports => "Xóa báo cáo",
            _ => permission.ToString()
        };
    }
}
