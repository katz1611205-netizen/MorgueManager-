using Microsoft.AspNetCore.Mvc;
using MorgueManager.Infrastructure.Data;
using MorgueManager.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

namespace MorgueManager.WebAPI.Controllers;

/// <summary>
/// Admin controller for OTP management
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class OtpAdminController : ControllerBase
{
    private readonly MorgueDbContext _context;
    private readonly OtpAnalyticsService _analyticsService;
    private readonly ILogger<OtpAdminController> _logger;

    public OtpAdminController(
        MorgueDbContext context,
        OtpAnalyticsService analyticsService,
        ILogger<OtpAdminController> logger)
    {
        _context = context;
        _analyticsService = analyticsService;
        _logger = logger;
    }

    /// <summary>
    /// Get OTP analytics summary
    /// GET: api/otpadmin/analytics/summary
    /// </summary>
    [HttpGet("analytics/summary")]
    public async Task<ActionResult<OtpAnalyticsSummary>> GetAnalyticsSummary(
        [FromQuery] DateTime? from = null,
        [FromQuery] DateTime? to = null)
    {
        try
        {
            var fromDate = from ?? DateTime.UtcNow.AddDays(-30);
            var toDate = to ?? DateTime.UtcNow;

            var summary = await _analyticsService.GetSummaryAsync(fromDate, toDate);
            return Ok(summary);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting OTP analytics summary");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Get detailed analytics
    /// GET: api/otpadmin/analytics/details
    /// </summary>
    [HttpGet("analytics/details")]
    public async Task<ActionResult> GetAnalyticsDetails(
        [FromQuery] DateTime? from = null,
        [FromQuery] DateTime? to = null,
        [FromQuery] string? purpose = null)
    {
        try
        {
            var fromDate = from ?? DateTime.UtcNow.AddDays(-30);
            var toDate = to ?? DateTime.UtcNow;

            var analytics = await _analyticsService.GetAnalyticsAsync(fromDate, toDate, purpose);
            return Ok(analytics);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting OTP analytics details");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Get blocked IPs
    /// GET: api/otpadmin/blocked-ips
    /// </summary>
    [HttpGet("blocked-ips")]
    public async Task<ActionResult> GetBlockedIps([FromQuery] bool activeOnly = true)
    {
        try
        {
            var query = _context.BlockedIps.Where(x => !x.IsDeleted);

            if (activeOnly)
            {
                query = query.Where(x => x.IsPermanent || x.BlockedUntil > DateTime.UtcNow);
            }

            var blockedIps = await query
                .OrderByDescending(x => x.CreatedDate)
                .Select(x => new
                {
                    x.Id,
                    x.IpAddress,
                    x.Reason,
                    x.ViolationCount,
                    x.BlockedUntil,
                    x.IsPermanent,
                    x.RelatedEmail,
                    x.CreatedDate,
                    IsActive = x.IsPermanent || x.BlockedUntil > DateTime.UtcNow
                })
                .ToListAsync();

            return Ok(blockedIps);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting blocked IPs");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Unblock an IP
    /// POST: api/otpadmin/unblock-ip/{id}
    /// </summary>
    [HttpPost("unblock-ip/{id}")]
    public async Task<ActionResult> UnblockIp(int id)
    {
        try
        {
            var blockedIp = await _context.BlockedIps.FindAsync(id);
            if (blockedIp == null)
            {
                return NotFound("Blocked IP not found");
            }

            blockedIp.IsDeleted = true;
            blockedIp.UnblockedAt = DateTime.UtcNow;
            blockedIp.UnblockedBy = "Admin"; // TODO: Get from authenticated user
            await _context.SaveChangesAsync();

            _logger.LogInformation("IP {IpAddress} unblocked by admin", blockedIp.IpAddress);

            return Ok(new { message = "IP unblocked successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error unblocking IP {Id}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Get trusted devices
    /// GET: api/otpadmin/trusted-devices
    /// </summary>
    [HttpGet("trusted-devices")]
    public async Task<ActionResult> GetTrustedDevices([FromQuery] string? email = null)
    {
        try
        {
            var query = _context.TrustedDevices
                .Where(x => !x.IsDeleted && !x.IsRevoked);

            if (!string.IsNullOrEmpty(email))
            {
                query = query.Where(x => x.Email == email);
            }

            var devices = await query
                .OrderByDescending(x => x.TrustedAt)
                .Select(x => new
                {
                    x.Id,
                    x.Email,
                    x.DeviceName,
                    x.BrowserInfo,
                    x.OsInfo,
                    x.IpAddress,
                    x.TrustedAt,
                    x.ExpiresAt,
                    x.LastUsedAt,
                    IsExpired = x.ExpiresAt < DateTime.UtcNow
                })
                .ToListAsync();

            return Ok(devices);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting trusted devices");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Revoke a trusted device
    /// POST: api/otpadmin/revoke-device/{id}
    /// </summary>
    [HttpPost("revoke-device/{id}")]
    public async Task<ActionResult> RevokeDevice(int id)
    {
        try
        {
            var device = await _context.TrustedDevices.FindAsync(id);
            if (device == null)
            {
                return NotFound("Device not found");
            }

            device.IsRevoked = true;
            device.RevokedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            _logger.LogInformation("Device {DeviceName} revoked for {Email}", device.DeviceName, device.Email);

            return Ok(new { message = "Device revoked successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error revoking device {Id}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Get OTP statistics dashboard
    /// GET: api/otpadmin/dashboard
    /// </summary>
    [HttpGet("dashboard")]
    public async Task<ActionResult> GetDashboard()
    {
        try
        {
            var today = DateTime.UtcNow.Date;
            var last7Days = today.AddDays(-7);
            var last30Days = today.AddDays(-30);

            var summary7Days = await _analyticsService.GetSummaryAsync(last7Days, today);
            var summary30Days = await _analyticsService.GetSummaryAsync(last30Days, today);

            var activeBlockedIps = await _context.BlockedIps
                .Where(x => !x.IsDeleted)
                .Where(x => x.IsPermanent || x.BlockedUntil > DateTime.UtcNow)
                .CountAsync();

            var activeTrustedDevices = await _context.TrustedDevices
                .Where(x => !x.IsDeleted && !x.IsRevoked)
                .Where(x => x.ExpiresAt > DateTime.UtcNow)
                .CountAsync();

            return Ok(new
            {
                Last7Days = summary7Days,
                Last30Days = summary30Days,
                ActiveBlockedIps = activeBlockedIps,
                ActiveTrustedDevices = activeTrustedDevices
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting OTP dashboard");
            return StatusCode(500, "Internal server error");
        }
    }
}
