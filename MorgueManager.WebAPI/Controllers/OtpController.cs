using Microsoft.AspNetCore.Mvc;
using MorgueManager.Core.DTOs;
using MorgueManager.Core.Interfaces.Services;

namespace MorgueManager.WebAPI.Controllers;

/// <summary>
/// OTP Controller - Phase 2: API Endpoints
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class OtpController : ControllerBase
{
    private readonly IOtpService _otpService;
    private readonly ILogger<OtpController> _logger;

    public OtpController(IOtpService otpService, ILogger<OtpController> logger)
    {
        _otpService = otpService;
        _logger = logger;
    }

    /// <summary>
    /// Gửi mã OTP qua email
    /// POST: api/otp/send
    /// </summary>
    [HttpPost("send")]
    public async Task<ActionResult<OtpResponseDto>> SendOtp([FromBody] OtpRequestDto request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new OtpResponseDto
                {
                    Success = false,
                    Message = "Dữ liệu không hợp lệ"
                });
            }

            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
            var userAgent = Request.Headers["User-Agent"].ToString();

            var result = await _otpService.GenerateOtpAsync(
                request.Email,
                request.Purpose,
                ipAddress,
                userAgent);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending OTP to {Email}", request.Email);
            return StatusCode(500, new OtpResponseDto
            {
                Success = false,
                Message = "Có lỗi xảy ra khi gửi OTP"
            });
        }
    }

    /// <summary>
    /// Xác thực mã OTP
    /// POST: api/otp/validate
    /// </summary>
    [HttpPost("validate")]
    public async Task<ActionResult<OtpResponseDto>> ValidateOtp([FromBody] OtpValidationDto request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new OtpResponseDto
                {
                    Success = false,
                    Message = "Dữ liệu không hợp lệ"
                });
            }

            var result = await _otpService.ValidateOtpAsync(
                request.Email,
                request.OtpCode,
                request.Purpose);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error validating OTP for {Email}", request.Email);
            return StatusCode(500, new OtpResponseDto
            {
                Success = false,
                Message = "Có lỗi xảy ra khi xác thực OTP"
            });
        }
    }

    /// <summary>
    /// Gửi lại mã OTP
    /// POST: api/otp/resend
    /// </summary>
    [HttpPost("resend")]
    public async Task<ActionResult<OtpResponseDto>> ResendOtp([FromBody] OtpRequestDto request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new OtpResponseDto
                {
                    Success = false,
                    Message = "Dữ liệu không hợp lệ"
                });
            }

            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
            var userAgent = Request.Headers["User-Agent"].ToString();

            var result = await _otpService.ResendOtpAsync(
                request.Email,
                request.Purpose,
                ipAddress,
                userAgent);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error resending OTP to {Email}", request.Email);
            return StatusCode(500, new OtpResponseDto
            {
                Success = false,
                Message = "Có lỗi xảy ra khi gửi lại OTP"
            });
        }
    }

    /// <summary>
    /// Hủy mã OTP
    /// POST: api/otp/invalidate
    /// </summary>
    [HttpPost("invalidate")]
    public async Task<ActionResult<bool>> InvalidateOtp([FromBody] OtpRequestDto request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(false);
            }

            var result = await _otpService.InvalidateOtpAsync(
                request.Email,
                request.Purpose);

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error invalidating OTP for {Email}", request.Email);
            return StatusCode(500, false);
        }
    }

    /// <summary>
    /// Cleanup OTP hết hạn (admin only)
    /// POST: api/otp/cleanup
    /// </summary>
    [HttpPost("cleanup")]
    public async Task<ActionResult<int>> CleanupExpiredOtps()
    {
        try
        {
            var count = await _otpService.CleanupExpiredOtpsAsync();
            return Ok(count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error cleaning up expired OTPs");
            return StatusCode(500, 0);
        }
    }
}
