namespace MorgueManager.MauiApp.Services;

/// <summary>
/// Service hiển thị thông báo toast
/// </summary>
public class ToastService
{
    public event Action<ToastMessage>? OnShow;
    public event Action? OnHide;

    public void ShowSuccess(string message, string? title = null)
    {
        Show(new ToastMessage
        {
            Type = ToastType.Success,
            Title = title ?? "Thành công",
            Message = message
        });
    }

    public void ShowError(string message, string? title = null)
    {
        Show(new ToastMessage
        {
            Type = ToastType.Error,
            Title = title ?? "Lỗi",
            Message = message
        });
    }

    public void ShowWarning(string message, string? title = null)
    {
        Show(new ToastMessage
        {
            Type = ToastType.Warning,
            Title = title ?? "Cảnh báo",
            Message = message
        });
    }

    public void ShowInfo(string message, string? title = null)
    {
        Show(new ToastMessage
        {
            Type = ToastType.Info,
            Title = title ?? "Thông tin",
            Message = message
        });
    }

    private void Show(ToastMessage message)
    {
        OnShow?.Invoke(message);
    }

    public void Hide()
    {
        OnHide?.Invoke();
    }
}

public class ToastMessage
{
    public ToastType Type { get; set; }
    public string Title { get; set; } = "";
    public string Message { get; set; } = "";
    public int Duration { get; set; } = 3000; // ms
}

public enum ToastType
{
    Success,
    Error,
    Warning,
    Info
}
