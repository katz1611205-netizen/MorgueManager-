using Microsoft.AspNetCore.Components;

namespace MorgueManager.MauiApp.Services;

/// <summary>
/// Service điều hướng giữa các trang
/// </summary>
public class NavigationService
{
    private NavigationManager? _navigationManager;

    public string CurrentPageTitle { get; private set; } = "TỔNG QUAN HỆ THỐNG";

    public event Action? OnPageChanged;

    public void Initialize(NavigationManager navigationManager)
    {
        _navigationManager = navigationManager;
    }

    public void NavigateTo(string uri, string pageTitle)
    {
        CurrentPageTitle = pageTitle;
        _navigationManager?.NavigateTo(uri);
        OnPageChanged?.Invoke();
    }

    public void NavigateToDashboard() => NavigateTo("/", "TỔNG QUAN HỆ THỐNG");
    public void NavigateToCorpseList() => NavigateTo("/corpse", "QUẢN LÝ THI THỂ");
    public void NavigateToStorage() => NavigateTo("/storage", "SƠ ĐỒ KHO LẠNH");
    public void NavigateToReports() => NavigateTo("/reports", "BÁO CÁO & XUẤT DỮ LIỆU");
    public void NavigateToAdmin() => NavigateTo("/admin", "QUẢN TRỊ HỆ THỐNG");
    public void NavigateToShift() => NavigateTo("/shift", "QUẢN LÝ LỊCH TRỰC");
    public void NavigateToLogin() 
    {
        CurrentPageTitle = "ĐĂNG NHẬP";
        _navigationManager?.NavigateTo("/login", forceLoad: true);
        OnPageChanged?.Invoke();
    }
}
