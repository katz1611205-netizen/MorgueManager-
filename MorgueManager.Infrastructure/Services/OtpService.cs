using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MorgueManager.Core.DTOs;
using MorgueManager.Core.Entities;
using MorgueManager.Core.Interfaces.Services;
using MorgueManager.Core.Settings;
using MorgueManager.Infrastructure.Data;
using System.Security.Cryptography;
using System.Text;

namespace MorgueManager.Infrastructure.Services;

/// <summary>
/// OTP Service Implementation - Phase 1
/// </summary>
public class OtpService : IOtpService
{
    private readonly MorgueDbContext _context;
    private readonly IEmailService _emailService;
    private readonly ILogger<OtpService> _logger;
    private readonly OtpAnalyticsService _analyticsService;
    private readonly OtpSettings _otpSettings;

    public OtpService(
        MorgueDbContext context,
        IEmailService emailService,
        ILogger<OtpService> logger,
        OtpAnalyticsService analyticsService,
        IOptions<OtpSettings> otpSettings)
    {
        _context = context;
        _emailService = emailService;
        _logger = logger;
        _analyticsService = analyticsService;
        _otpSettings = otpSettings.Value;
    }

    public async Task<OtpResponseDto> GenerateOtpAsync(
        string email,
        string purpose,
        string? ipAddress = null,
        string? userAgent = null)
    {
        try
        {
            // Check if IP is blocked
            if (!string.IsNullOrEmpty(ipAddress))
            {
                var isBlocked = await IsIpBlockedAsync(ipAddress);
                if (isBlocked)
                {
                    _logger.LogWarning("Blocked IP {IpAddress} attempted to request OTP for {Email}", ipAddress, email);
                    return new OtpResponseDto
                    {
                        Success = false,
                        Message = "Your IP address has been temporarily blocked due to suspicious activity. Please try again later."
                    };
                }
            }

            // Validate email
            if (string.IsNullOrWhiteSpace(email) || !IsValidEmail(email))
            {
                return new OtpResponseDto
                {
                    Success = false,
                    Message = "Email không hợp lệ"
                };
            }

            // Check rate limiting
            var rateLimitCheck = await CheckRateLimitAsync(email, purpose);
            if (!rateLimitCheck.IsAllowed)
            {
                return new OtpResponseDto
                {
                    Success = false,
                    Message = $"Bạn đã yêu cầu OTP quá nhiều lần. Vui lòng thử lại sau {rateLimitCheck.RetryAfterSeconds} giây.",
                    RetryAfterSeconds = rateLimitCheck.RetryAfterSeconds
                };
            }

            // Invalidate old OTPs
            await InvalidateOtpAsync(email, purpose);

            // Generate OTP
            string otpCode = GenerateOtpCode();
            string otpHash = HashOtpCode(otpCode);

            // Create OTP token
            var otpToken = new OtpToken
            {
                Email = email,
                OtpCodeHash = otpHash,
                Purpose = purpose,
                ExpiresAt = DateTime.UtcNow.AddMinutes(_otpSettings.ExpirationMinutes),
                IsUsed = false,
                AttemptCount = 0,
                IpAddress = ipAddress,
                UserAgent = userAgent,
                CreatedDate = DateTime.UtcNow
            };

            _context.OtpTokens.Add(otpToken);
            await _context.SaveChangesAsync();

            // Send OTP via email
            var emailResult = await _emailService.SendOtpEmailAsync(
                email,
                otpCode,
                purpose,
                otpToken.ExpiresAt);

            if (!emailResult.Success)
            {
                _logger.LogError("Failed to send OTP email to {Email}: {Error}",
                    email, emailResult.Message);

                return new OtpResponseDto
                {
                    Success = false,
                    Message = "Không thể gửi email OTP. Vui lòng thử lại sau."
                };
            }

            _logger.LogInformation("OTP generated and sent successfully to {Email} for {Purpose}",
                email, purpose);

            // Record analytics
            await _analyticsService.RecordGenerationAsync(purpose);

            return new OtpResponseDto
            {
                Success = true,
                Message = "Mã OTP đã được gửi đến email của bạn",
                ExpiresAt = otpToken.ExpiresAt,
                AttemptsRemaining = _otpSettings.MaxAttempts
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating OTP for {Email}", email);
            return new OtpResponseDto
            {
                Success = false,
                Message = "Có lỗi xảy ra khi tạo OTP"
            };
        }
    }

    public async Task<OtpResponseDto> ValidateOtpAsync(
        string email,
        string otpCode,
        string purpose)
    {
        try
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(otpCode))
            {
                return new OtpResponseDto
                {
                    Success = false,
                    Message = "Email hoặc mã OTP không hợp lệ"
                };
            }

            // Find active OTP
            var otpToken = await _context.OtpTokens
                .Where(x => x.Email == email
                    && x.Purpose == purpose
                    && !x.IsUsed
                    && x.ExpiresAt > DateTime.UtcNow)
                .OrderByDescending(x => x.CreatedDate)
                .FirstOrDefaultAsync();

            if (otpToken == null)
            {
                return new OtpResponseDto
                {
                    Success = false,
                    Message = "Mã OTP không tồn tại hoặc đã hết hạn"
                };
            }

            // Check max attempts
            if (otpToken.AttemptCount >= _otpSettings.MaxAttempts)
            {
                otpToken.IsUsed = true;
                await _context.SaveChangesAsync();

                // Block IP after max attempts
                if (!string.IsNullOrEmpty(otpToken.IpAddress))
                {
                    await BlockIpAsync(otpToken.IpAddress, email, "Exceeded maximum OTP attempts", 1);
                }

                _logger.LogWarning("OTP max attempts reached for {Email}", email);

                return new OtpResponseDto
                {
                    Success = false,
                    Message = "Bạn đã nhập sai mã OTP quá nhiều lần. Vui lòng yêu cầu mã mới."
                };
            }

            // Validate OTP
            string otpHash = HashOtpCode(otpCode);
            if (otpToken.OtpCodeHash != otpHash)
            {
                otpToken.AttemptCount++;
                await _context.SaveChangesAsync();

                // Record failed attempt
                await _analyticsService.RecordFailureAsync(purpose);

                int attemptsRemaining = _otpSettings.MaxAttempts - otpToken.AttemptCount;

                _logger.LogWarning("Invalid OTP attempt for {Email}. Attempts remaining: {Attempts}",
                    email, attemptsRemaining);

                return new OtpResponseDto
                {
                    Success = false,
                    Message = $"Mã OTP không chính xác. Còn {attemptsRemaining} lần thử.",
                    AttemptsRemaining = attemptsRemaining
                };
            }

            // Mark as used
            otpToken.IsUsed = true;
            otpToken.UpdatedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            // Record successful verification
            await _analyticsService.RecordSuccessAsync(purpose, otpToken.CreatedDate);

            _logger.LogInformation("OTP validated successfully for {Email}", email);

            return new OtpResponseDto
            {
                Success = true,
                Message = "Xác thực OTP thành công"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error validating OTP for {Email}", email);
            return new OtpResponseDto
            {
                Success = false,
                Message = "Có lỗi xảy ra khi xác thực OTP"
            };
        }
    }

    public async Task<OtpResponseDto> ResendOtpAsync(
        string email,
        string purpose,
        string? ipAddress = null,
        string? userAgent = null)
    {
        try
        {
            // Check cooldown
            var lastOtp = await _context.OtpTokens
                .Where(x => x.Email == email && x.Purpose == purpose)
                .OrderByDescending(x => x.CreatedDate)
                .FirstOrDefaultAsync();

            if (lastOtp != null)
            {
                var timeSinceLastOtp = DateTime.UtcNow - lastOtp.CreatedDate;
                if (timeSinceLastOtp.TotalSeconds < _otpSettings.ResendCooldownSeconds)
                {
                    int retryAfter = _otpSettings.ResendCooldownSeconds - (int)timeSinceLastOtp.TotalSeconds;
                    return new OtpResponseDto
                    {
                        Success = false,
                        Message = $"Vui lòng đợi {retryAfter} giây trước khi gửi lại OTP",
                        RetryAfterSeconds = retryAfter
                    };
                }
            }

            // Generate new OTP
            var result = await GenerateOtpAsync(email, purpose, ipAddress, userAgent);

            // Record resend
            await _analyticsService.RecordResendAsync(purpose);

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error resending OTP for {Email}", email);
            return new OtpResponseDto
            {
                Success = false,
                Message = "Có lỗi xảy ra khi gửi lại OTP"
            };
        }
    }

    public async Task<bool> InvalidateOtpAsync(string email, string purpose)
    {
        try
        {
            var otpsToInvalidate = await _context.OtpTokens
                .Where(x => x.Email == email && x.Purpose == purpose && !x.IsUsed)
                .ToListAsync();

            foreach (var otp in otpsToInvalidate)
            {
                otp.IsUsed = true;
                otp.UpdatedDate = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error invalidating OTP for {Email}", email);
            return false;
        }
    }

    public async Task<int> CleanupExpiredOtpsAsync()
    {
        try
        {
            var expiredOtps = await _context.OtpTokens
                .Where(x => x.ExpiresAt < DateTime.UtcNow || x.IsUsed)
                .Where(x => x.CreatedDate < DateTime.UtcNow.AddDays(-7)) // Keep for 7 days for audit
                .ToListAsync();

            _context.OtpTokens.RemoveRange(expiredOtps);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Cleaned up {Count} expired OTP tokens", expiredOtps.Count);
            return expiredOtps.Count;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error cleaning up expired OTPs");
            return 0;
        }
    }

    #region Private Methods

    private string GenerateOtpCode()
    {
        using var rng = RandomNumberGenerator.Create();
        var randomNumber = new byte[4];
        rng.GetBytes(randomNumber);
        var value = BitConverter.ToUInt32(randomNumber, 0);
        var maxValue = (int)Math.Pow(10, _otpSettings.CodeLength);
        return (value % maxValue).ToString($"D{_otpSettings.CodeLength}");
    }

    private string HashOtpCode(string otpCode)
    {
        using var sha256 = SHA256.Create();
        var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(otpCode));
        return Convert.ToHexString(hashBytes);
    }

    private bool IsValidEmail(string email)
    {
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }

    private async Task<(bool IsAllowed, int RetryAfterSeconds)> CheckRateLimitAsync(
        string email,
        string purpose)
    {
        var windowStart = DateTime.UtcNow.AddMinutes(-_otpSettings.RateLimitWindowMinutes);
        var recentRequests = await _context.OtpTokens
            .Where(x => x.Email == email
                && x.Purpose == purpose
                && x.CreatedDate >= windowStart)
            .OrderBy(x => x.CreatedDate)
            .ToListAsync();

        if (recentRequests.Count >= _otpSettings.RateLimitRequests)
        {
            var oldestRequest = recentRequests.First();
            var windowEnd = oldestRequest.CreatedDate.AddMinutes(_otpSettings.RateLimitWindowMinutes);
            var timeUntilReset = (windowEnd - DateTime.UtcNow).TotalSeconds;
            
            var retryAfter = (int)Math.Max(1, Math.Ceiling(timeUntilReset));
            
            _logger.LogWarning("Rate limit exceeded for {Email}. {Count} requests in {Minutes} minutes. Retry after {Seconds} seconds", 
                email, recentRequests.Count, _otpSettings.RateLimitWindowMinutes, retryAfter);
            
            return (false, retryAfter);
        }

        return (true, 0);
    }

    #endregion

    #region IP Blocking Methods

    private async Task<bool> IsIpBlockedAsync(string ipAddress)
    {
        var blockedIp = await _context.BlockedIps
            .Where(x => x.IpAddress == ipAddress)
            .Where(x => !x.IsDeleted)
            .Where(x => x.IsPermanent || x.BlockedUntil > DateTime.UtcNow)
            .FirstOrDefaultAsync();

        return blockedIp != null;
    }

    private async Task BlockIpAsync(string ipAddress, string email, string reason, int hours = 24)
    {
        var existingBlock = await _context.BlockedIps
            .Where(x => x.IpAddress == ipAddress && !x.IsDeleted)
            .FirstOrDefaultAsync();

        if (existingBlock != null)
        {
            existingBlock.ViolationCount++;
            existingBlock.BlockedUntil = DateTime.UtcNow.AddHours(hours * existingBlock.ViolationCount);
            existingBlock.Reason = reason;
            existingBlock.RelatedEmail = email;
            existingBlock.UpdatedDate = DateTime.UtcNow;
        }
        else
        {
            var blockedIp = new BlockedIp
            {
                IpAddress = ipAddress,
                Reason = reason,
                ViolationCount = 1,
                BlockedUntil = DateTime.UtcNow.AddHours(hours),
                IsPermanent = false,
                RelatedEmail = email,
                CreatedDate = DateTime.UtcNow
            };

            _context.BlockedIps.Add(blockedIp);
        }

        await _context.SaveChangesAsync();
        _logger.LogWarning("IP {IpAddress} blocked until {Until} for {Reason}", ipAddress, existingBlock?.BlockedUntil, reason);
    }

    #endregion
}
