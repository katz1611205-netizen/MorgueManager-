using Microsoft.EntityFrameworkCore;
using MorgueManager.Core.Entities;
using MorgueManager.Infrastructure.Data;

namespace MorgueManager.Infrastructure.Services;

/// <summary>
/// Service for tracking and analyzing OTP usage
/// </summary>
public class OtpAnalyticsService
{
    private readonly MorgueDbContext _context;

    public OtpAnalyticsService(MorgueDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Record OTP generation
    /// </summary>
    public async Task RecordGenerationAsync(string purpose)
    {
        var today = DateTime.UtcNow.Date;
        var analytics = await GetOrCreateAnalyticsAsync(today, purpose);
        analytics.TotalGenerated++;
        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Record successful verification
    /// </summary>
    public async Task RecordSuccessAsync(string purpose, DateTime generatedAt)
    {
        var today = generatedAt.Date;
        var analytics = await GetOrCreateAnalyticsAsync(today, purpose);
        analytics.SuccessfulVerifications++;
        
        var verificationTime = (DateTime.UtcNow - generatedAt).TotalSeconds;
        analytics.AverageVerificationTime = 
            (analytics.AverageVerificationTime * (analytics.SuccessfulVerifications - 1) + verificationTime) 
            / analytics.SuccessfulVerifications;

        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Record failed verification
    /// </summary>
    public async Task RecordFailureAsync(string purpose)
    {
        var today = DateTime.UtcNow.Date;
        var analytics = await GetOrCreateAnalyticsAsync(today, purpose);
        analytics.FailedVerifications++;
        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Record OTP resend
    /// </summary>
    public async Task RecordResendAsync(string purpose)
    {
        var today = DateTime.UtcNow.Date;
        var analytics = await GetOrCreateAnalyticsAsync(today, purpose);
        analytics.ResendCount++;
        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Record expired unused OTP
    /// </summary>
    public async Task RecordExpiredAsync(string purpose)
    {
        var today = DateTime.UtcNow.Date;
        var analytics = await GetOrCreateAnalyticsAsync(today, purpose);
        analytics.ExpiredUnused++;
        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Record IP block
    /// </summary>
    public async Task RecordIpBlockAsync(string purpose)
    {
        var today = DateTime.UtcNow.Date;
        var analytics = await GetOrCreateAnalyticsAsync(today, purpose);
        analytics.BlockedIpCount++;
        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Get analytics for a date range
    /// </summary>
    public async Task<List<OtpAnalytics>> GetAnalyticsAsync(DateTime from, DateTime to, string? purpose = null)
    {
        var query = _context.OtpAnalytics
            .Where(x => x.Date >= from.Date && x.Date <= to.Date);

        if (!string.IsNullOrEmpty(purpose))
        {
            query = query.Where(x => x.Purpose == purpose);
        }

        return await query
            .OrderByDescending(x => x.Date)
            .ToListAsync();
    }

    /// <summary>
    /// Get summary statistics
    /// </summary>
    public async Task<OtpAnalyticsSummary> GetSummaryAsync(DateTime from, DateTime to)
    {
        var analytics = await GetAnalyticsAsync(from, to);

        return new OtpAnalyticsSummary
        {
            TotalOtpGenerated = analytics.Sum(x => x.TotalGenerated),
            TotalSuccessful = analytics.Sum(x => x.SuccessfulVerifications),
            TotalFailed = analytics.Sum(x => x.FailedVerifications),
            TotalExpired = analytics.Sum(x => x.ExpiredUnused),
            TotalResent = analytics.Sum(x => x.ResendCount),
            TotalIpBlocked = analytics.Sum(x => x.BlockedIpCount),
            AverageVerificationTime = analytics.Average(x => x.AverageVerificationTime),
            SuccessRate = analytics.Sum(x => x.TotalGenerated) > 0 
                ? (double)analytics.Sum(x => x.SuccessfulVerifications) / analytics.Sum(x => x.TotalGenerated) * 100 
                : 0
        };
    }

    private async Task<OtpAnalytics> GetOrCreateAnalyticsAsync(DateTime date, string purpose)
    {
        var analytics = await _context.OtpAnalytics
            .FirstOrDefaultAsync(x => x.Date == date && x.Purpose == purpose);

        if (analytics == null)
        {
            analytics = new OtpAnalytics
            {
                Date = date,
                Purpose = purpose,
                CreatedDate = DateTime.UtcNow
            };
            _context.OtpAnalytics.Add(analytics);
            await _context.SaveChangesAsync();
        }

        return analytics;
    }
}

/// <summary>
/// Summary statistics for OTP usage
/// </summary>
public class OtpAnalyticsSummary
{
    public int TotalOtpGenerated { get; set; }
    public int TotalSuccessful { get; set; }
    public int TotalFailed { get; set; }
    public int TotalExpired { get; set; }
    public int TotalResent { get; set; }
    public int TotalIpBlocked { get; set; }
    public double AverageVerificationTime { get; set; }
    public double SuccessRate { get; set; }
}
