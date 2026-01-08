using Hangfire;
using MorgueManager.Core.Interfaces.Services;

namespace MorgueManager.Infrastructure.Jobs;

/// <summary>
/// Background job to cleanup expired OTP tokens
/// </summary>
public static class OtpCleanupJob
{
    /// <summary>
    /// Schedule recurring job to cleanup expired OTPs
    /// Runs every day at 2:00 AM
    /// </summary>
    public static void Schedule()
    {
        RecurringJob.AddOrUpdate<IOtpService>(
            "otp-cleanup",
            service => service.CleanupExpiredOtpsAsync(),
            "0 2 * * *"); // Cron: Daily at 2:00 AM
    }
}
