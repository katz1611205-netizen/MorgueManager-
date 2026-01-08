using MorgueManager.Core.Entities;
using MorgueManager.Core.Enums;
using System.Text.Json;

namespace MorgueManager.MauiApp.Services;

/// <summary>
/// Service quản lý trạng thái đăng nhập của người dùng với Secure Storage
/// </summary>
public class AuthStateService
{
    private const string USER_KEY = "current_user";
    private const string REMEMBER_KEY = "remember_login";
    
    private AppUser? _currentUser;

    public event Action? OnAuthStateChanged;

    public AppUser? CurrentUser
    {
        get => _currentUser;
        private set
        {
            _currentUser = value;
            OnAuthStateChanged?.Invoke();
        }
    }

    public bool IsAuthenticated => CurrentUser != null;

    public bool IsAdmin => CurrentUser?.Role == MorgueManager.Core.Enums.UserRole.Admin;

    public string UserDisplayName => CurrentUser?.FullName ?? "Guest";

    public string UserRoleName => CurrentUser?.Role.ToString() ?? "";

    public int CurrentUserId => CurrentUser?.Id ?? 0;

    /// <summary>
    /// Đăng nhập và lưu session
    /// </summary>
    public async Task LoginAsync(AppUser user, bool rememberMe = false)
    {
        CurrentUser = user;

        if (rememberMe)
        {
            try
            {
                // Lưu thông tin user vào Secure Storage
                var userData = new StoredUserData
                {
                    Id = user.Id,
                    Username = user.Username,
                    FullName = user.FullName,
                    Role = user.Role.ToString(),
                    IsActive = user.IsActive
                };
                
                var json = JsonSerializer.Serialize(userData);
                await SecureStorage.SetAsync(USER_KEY, json);
                await SecureStorage.SetAsync(REMEMBER_KEY, "true");
            }
            catch (Exception ex)
            {
                // Log error but don't fail login
                System.Diagnostics.Debug.WriteLine($"SecureStorage error: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Đăng nhập đồng bộ (cho compatibility)
    /// </summary>
    public void Login(AppUser user)
    {
        CurrentUser = user;
    }

    /// <summary>
    /// Đăng xuất và xóa session
    /// </summary>
    public async Task LogoutAsync()
    {
        CurrentUser = null;
        
        try
        {
            SecureStorage.Remove(USER_KEY);
            SecureStorage.Remove(REMEMBER_KEY);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"SecureStorage error: {ex.Message}");
        }
    }

    /// <summary>
    /// Đăng xuất đồng bộ
    /// </summary>
    public void Logout()
    {
        _ = LogoutAsync();
    }

    /// <summary>
    /// Kiểm tra và khôi phục session đã lưu
    /// </summary>
    public async Task<bool> TryRestoreSessionAsync()
    {
        try
        {
            var rememberMe = await SecureStorage.GetAsync(REMEMBER_KEY);
            if (rememberMe != "true") return false;

            var json = await SecureStorage.GetAsync(USER_KEY);
            if (string.IsNullOrEmpty(json)) return false;

            var userData = JsonSerializer.Deserialize<StoredUserData>(json);
            if (userData == null || !userData.IsActive) return false;

            // Khôi phục user từ stored data
            CurrentUser = new AppUser
            {
                Id = userData.Id,
                Username = userData.Username,
                FullName = userData.FullName,
                Role = Enum.Parse<UserRole>(userData.Role),
                IsActive = userData.IsActive
            };

            return true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Restore session error: {ex.Message}");
            return false;
        }
    }

    public bool HasPermission(MorgueManager.Core.Enums.UserRole requiredRole)
    {
        if (CurrentUser == null) return false;
        return CurrentUser.Role <= requiredRole;
    }

    /// <summary>
    /// Class để lưu trữ thông tin user đơn giản
    /// </summary>
    private class StoredUserData
    {
        public int Id { get; set; }
        public string Username { get; set; } = "";
        public string FullName { get; set; } = "";
        public string Role { get; set; } = "";
        public bool IsActive { get; set; }
    }
}
