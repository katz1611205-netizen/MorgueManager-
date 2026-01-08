namespace MorgueManager.Core.Settings;

/// <summary>
/// OTP Configuration Settings
/// </summary>
public class OtpSettings
{
    /// <summary>
    /// OTP expiration time in minutes (default: 5)
    /// </summary>
    public int ExpirationMinutes { get; set; } = 5;

    /// <summary>
    /// OTP code length (default: 6)
    /// </summary>
    public int CodeLength { get; set; } = 6;

    /// <summary>
    /// Maximum validation attempts (default: 5)
    /// </summary>
    public int MaxAttempts { get; set; } = 5;

    /// <summary>
    /// Rate limit time window in minutes (default: 1)
    /// </summary>
    public int RateLimitMinutes { get; set; } = 1;

    /// <summary>
    /// Maximum requests within rate limit window (default: 3)
    /// </summary>
    public int RateLimitRequests { get; set; } = 3;

    /// <summary>
    /// Rate limit window in minutes (default: 15)
    /// </summary>
    public int RateLimitWindowMinutes { get; set; } = 15;

    /// <summary>
    /// Cooldown seconds before resending (default: 60)
    /// </summary>
    public int ResendCooldownSeconds { get; set; } = 60;

    /// <summary>
    /// Cleanup interval in minutes (default: 60)
    /// </summary>
    public int CleanupIntervalMinutes { get; set; } = 60;
}
