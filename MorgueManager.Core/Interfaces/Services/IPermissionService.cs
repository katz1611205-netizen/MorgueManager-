using MorgueManager.Core.Enums;

namespace MorgueManager.Core.Interfaces.Services;

/// <summary>
/// Service kiểm tra quyền hạn
/// </summary>
public interface IPermissionService
{
    /// <summary>
    /// Kiểm tra user có quyền không
    /// </summary>
    Task<bool> HasPermissionAsync(string username, ReportPermission permission);

    /// <summary>
    /// Kiểm tra user có vai trò Admin không
    /// </summary>
    Task<bool> IsAdminAsync(string username);

    /// <summary>
    /// Lấy tất cả quyền của user
    /// </summary>
    Task<List<ReportPermission>> GetUserPermissionsAsync(string username);

    /// <summary>
    /// Check quyền và throw exception nếu không có
    /// </summary>
    Task EnsurePermissionAsync(string username, ReportPermission permission);
}
