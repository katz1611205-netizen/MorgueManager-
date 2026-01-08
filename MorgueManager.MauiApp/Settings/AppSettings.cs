namespace MorgueManager.MauiApp.Settings;

/// <summary>
/// Cấu hình ứng dụng MAUI
/// </summary>
public static class AppSettings
{
    /// <summary>
    /// URL cơ sở của WebAPI (dùng cho QR code)
    /// Cập nhật giá trị này khi thay đổi ngrok URL
    /// </summary>
    public static string WebApiBaseUrl { get; set; } = "https://e3f481dfe5b3.ngrok-free.app";

    /// <summary>
    /// Email API endpoints
    /// </summary>
    public static class EmailApi
    {
        public static string SendReport => $"{WebApiBaseUrl}/api/Email/send-report";
        public static string SendTest => $"{WebApiBaseUrl}/api/Email/send-test";
        public static string SendCustom => $"{WebApiBaseUrl}/api/Email/send-custom";
        public static string SendOverdueReminder => $"{WebApiBaseUrl}/api/Email/send-overdue-reminder";
        public static string ValidateSettings => $"{WebApiBaseUrl}/api/Email/validate-settings";
    }

    /// <summary>
    /// OTP API endpoints
    /// </summary>
    public static class OtpApi
    {
        public static string SendOtp => $"{WebApiBaseUrl}/api/Otp/send";
        public static string ValidateOtp => $"{WebApiBaseUrl}/api/Otp/validate";
        public static string ResendOtp => $"{WebApiBaseUrl}/api/Otp/resend";
        public static string InvalidateOtp => $"{WebApiBaseUrl}/api/Otp/invalidate";
    }
}
