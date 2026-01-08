using MorgueManager.Core.DTOs;
using MorgueManager.MauiApp.Settings;
using System.Net.Http.Json;
using System.Text.Json;

namespace MorgueManager.MauiApp.Services;

/// <summary>
/// OTP API Service - MAUI Integration
/// </summary>
public class OtpApiService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly JsonSerializerOptions _jsonOptions;

    public OtpApiService(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
    }

    /// <summary>
    /// Gửi OTP qua email
    /// </summary>
    public async Task<OtpResponseDto> SendOtpAsync(string email, string purpose)
    {
        try
        {
            var httpClient = _httpClientFactory.CreateClient("OtpApi");
            var request = new OtpRequestDto
            {
                Email = email,
                Purpose = purpose
            };

            var response = await httpClient.PostAsJsonAsync(
                "api/Otp/send",
                request);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<OtpResponseDto>(_jsonOptions);
                return result ?? new OtpResponseDto
                {
                    Success = false,
                    Message = "Không nhận được phản hồi từ server"
                };
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            try
            {
                var errorResult = JsonSerializer.Deserialize<OtpResponseDto>(errorContent, _jsonOptions);
                return errorResult ?? new OtpResponseDto
                {
                    Success = false,
                    Message = $"Lỗi gửi OTP: {response.StatusCode}"
                };
            }
            catch
            {
                return new OtpResponseDto
                {
                    Success = false,
                    Message = $"Lỗi gửi OTP: {response.StatusCode}"
                };
            }
        }
        catch (HttpRequestException ex)
        {
            return new OtpResponseDto
            {
                Success = false,
                Message = $"Lỗi kết nối: {ex.Message}"
            };
        }
        catch (Exception ex)
        {
            return new OtpResponseDto
            {
                Success = false,
                Message = $"Lỗi không xác định: {ex.Message}"
            };
        }
    }

    /// <summary>
    /// Xác thực OTP
    /// </summary>
    public async Task<OtpResponseDto> ValidateOtpAsync(string email, string otpCode, string purpose)
    {
        try
        {
            var httpClient = _httpClientFactory.CreateClient("OtpApi");
            var request = new OtpValidationDto
            {
                Email = email,
                OtpCode = otpCode,
                Purpose = purpose
            };

            var response = await httpClient.PostAsJsonAsync(
                "api/Otp/validate",
                request);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<OtpResponseDto>(_jsonOptions);
                return result ?? new OtpResponseDto
                {
                    Success = false,
                    Message = "Không nhận được phản hồi từ server"
                };
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            try
            {
                var errorResult = JsonSerializer.Deserialize<OtpResponseDto>(errorContent, _jsonOptions);
                return errorResult ?? new OtpResponseDto
                {
                    Success = false,
                    Message = $"Lỗi xác thực OTP: {response.StatusCode}"
                };
            }
            catch
            {
                return new OtpResponseDto
                {
                    Success = false,
                    Message = $"Lỗi xác thực OTP: {response.StatusCode}"
                };
            }
        }
        catch (HttpRequestException ex)
        {
            return new OtpResponseDto
            {
                Success = false,
                Message = $"Lỗi kết nối: {ex.Message}"
            };
        }
        catch (Exception ex)
        {
            return new OtpResponseDto
            {
                Success = false,
                Message = $"Lỗi không xác định: {ex.Message}"
            };
        }
    }

    /// <summary>
    /// Gửi lại OTP
    /// </summary>
    public async Task<OtpResponseDto> ResendOtpAsync(string email, string purpose)
    {
        try
        {
            var httpClient = _httpClientFactory.CreateClient("OtpApi");
            var request = new OtpRequestDto
            {
                Email = email,
                Purpose = purpose
            };

            var response = await httpClient.PostAsJsonAsync(
                "api/Otp/resend",
                request);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<OtpResponseDto>(_jsonOptions);
                return result ?? new OtpResponseDto
                {
                    Success = false,
                    Message = "Không nhận được phản hồi từ server"
                };
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            try
            {
                var errorResult = JsonSerializer.Deserialize<OtpResponseDto>(errorContent, _jsonOptions);
                return errorResult ?? new OtpResponseDto
                {
                    Success = false,
                    Message = $"Lỗi gửi lại OTP: {response.StatusCode}"
                };
            }
            catch
            {
                return new OtpResponseDto
                {
                    Success = false,
                    Message = $"Lỗi gửi lại OTP: {response.StatusCode}"
                };
            }
        }
        catch (HttpRequestException ex)
        {
            return new OtpResponseDto
            {
                Success = false,
                Message = $"Lỗi kết nối: {ex.Message}"
            };
        }
        catch (Exception ex)
        {
            return new OtpResponseDto
            {
                Success = false,
                Message = $"Lỗi không xác định: {ex.Message}"
            };
        }
    }

    /// <summary>
    /// Hủy OTP
    /// </summary>
    public async Task<bool> InvalidateOtpAsync(string email, string purpose)
    {
        try
        {
            var httpClient = _httpClientFactory.CreateClient("OtpApi");
            var request = new OtpRequestDto
            {
                Email = email,
                Purpose = purpose
            };

            var response = await httpClient.PostAsJsonAsync(
                "api/Otp/invalidate",
                request);

            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }
}
