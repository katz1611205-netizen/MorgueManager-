using MorgueManager.Core.DTOs;
using MorgueManager.MauiApp.Settings;
using System.Net.Http.Json;
using System.Text.Json;

namespace MorgueManager.MauiApp.Services;

/// <summary>
/// Email API Service for MAUI App - Phase 4
/// </summary>
public class EmailApiService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly JsonSerializerOptions _jsonOptions;

    public EmailApiService(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
    }

    /// <summary>
    /// Gửi email báo cáo
    /// </summary>
    public async Task<(bool Success, string Message)> SendReportEmailAsync(SendReportEmailRequest request)
    {
        try
        {
            var httpClient = _httpClientFactory.CreateClient("EmailApi");
            var response = await httpClient.PostAsJsonAsync("api/Email/send-report", request);
            var result = await response.Content.ReadFromJsonAsync<ApiResponse<EmailSendResult>>(_jsonOptions);

            if (result?.Success == true)
            {
                return (true, result.Message ?? "Email đã được gửi thành công");
            }

            return (false, result?.Message ?? "Lỗi không xác định");
        }
        catch (Exception ex)
        {
            return (false, $"Lỗi kết nối: {ex.Message}");
        }
    }

    /// <summary>
    /// Gửi email test
    /// </summary>
    public async Task<(bool Success, string Message)> SendTestEmailAsync(string recipientEmail)
    {
        try
        {
            var httpClient = _httpClientFactory.CreateClient("EmailApi");
            var request = new { RecipientEmail = recipientEmail };
            var response = await httpClient.PostAsJsonAsync("api/Email/send-test", request);
            var result = await response.Content.ReadFromJsonAsync<ApiResponse<EmailSendResult>>(_jsonOptions);

            if (result?.Success == true)
            {
                return (true, result.Message ?? "Email test đã được gửi thành công");
            }

            return (false, result?.Message ?? "Lỗi không xác định");
        }
        catch (Exception ex)
        {
            return (false, $"Lỗi kết nối: {ex.Message}");
        }
    }

    /// <summary>
    /// Gửi email nhắc nhở về thi thể quá hạn
    /// </summary>
    public async Task<(bool Success, string Message)> SendOverdueReminderAsync(
        List<string> recipients,
        int criticalCount,
        int warningCount)
    {
        try
        {
            var httpClient = _httpClientFactory.CreateClient("EmailApi");
            var request = new
            {
                Recipients = recipients,
                CriticalCount = criticalCount,
                WarningCount = warningCount
            };

            var response = await httpClient.PostAsJsonAsync("api/Email/send-overdue-reminder", request);
            var result = await response.Content.ReadFromJsonAsync<ApiResponse<EmailSendResult>>(_jsonOptions);

            if (result?.Success == true)
            {
                return (true, result.Message ?? "Email nhắc nhở đã được gửi thành công");
            }

            return (false, result?.Message ?? "Lỗi không xác định");
        }
        catch (Exception ex)
        {
            return (false, $"Lỗi kết nối: {ex.Message}");
        }
    }

    /// <summary>
    /// Validate email settings
    /// </summary>
    public async Task<(bool Success, string Message)> ValidateEmailSettingsAsync()
    {
        try
        {
            var httpClient = _httpClientFactory.CreateClient("EmailApi");
            var response = await httpClient.GetAsync("api/Email/validate-settings");
            var result = await response.Content.ReadFromJsonAsync<ApiResponse<bool>>(_jsonOptions);

            if (result?.Success == true)
            {
                return (true, result.Message ?? "Cấu hình email hợp lệ");
            }

            return (false, result?.Message ?? "Cấu hình email không hợp lệ");
        }
        catch (Exception ex)
        {
            return (false, $"Lỗi kết nối: {ex.Message}");
        }
    }

    /// <summary>
    /// Helper class for API response
    /// </summary>
    private class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public T? Data { get; set; }
    }
}
