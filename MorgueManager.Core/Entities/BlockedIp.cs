using MorgueManager.Core.Common;

namespace MorgueManager.Core.Entities;

/// <summary>
/// Entity tracking blocked IP addresses
/// </summary>
public class BlockedIp : BaseEntity
{
    /// <summary>
    /// IP Address bị block
    /// </summary>
    public string IpAddress { get; set; } = string.Empty;

    /// <summary>
    /// Lý do block
    /// </summary>
    public string Reason { get; set; } = string.Empty;

    /// <summary>
    /// Số lần vi phạm
    /// </summary>
    public int ViolationCount { get; set; }

    /// <summary>
    /// Thời gian block đến
    /// </summary>
    public DateTime BlockedUntil { get; set; }

    /// <summary>
    /// Block vĩnh viễn
    /// </summary>
    public bool IsPermanent { get; set; }

    /// <summary>
    /// Email liên quan (nếu có)
    /// </summary>
    public string? RelatedEmail { get; set; }

    /// <summary>
    /// Ngày unblock (nếu đã unblock)
    /// </summary>
    public DateTime? UnblockedAt { get; set; }

    /// <summary>
    /// Người unblock
    /// </summary>
    public string? UnblockedBy { get; set; }
}
