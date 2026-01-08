using MorgueManager.Core.Enums;
using System;

namespace MorgueManager.Core.DTOs
{
    /// <summary>
    /// Request ?? c?p nh?t thông tin thi th?
    /// </summary>
    public class UpdateCorpseRequest
    {
        public int Id { get; set; }

        // Thông tin c? b?n
        public string FullName { get; set; } = string.Empty;
        public Gender Gender { get; set; }
        public int? Age { get; set; }
        public string? IdentityNumber { get; set; }

        // Chi ti?t
        public string? CauseOfDeath { get; set; }
        public string? HealthTags { get; set; }
        public DateTime? DeathTime { get; set; }

        // Thân nhân
        public string? RelativeName { get; set; }
        public string? RelativePhone { get; set; }
        public string? RelativeAddress { get; set; }

        // Tài s?n
        public string? BelongingsInfo { get; set; }

        // Ghi chú / Hình ?nh
        public string? Notes { get; set; }
        public string? ImagePath { get; set; }
    }

    /// <summary>
    /// Request ?? chuy?n ng?n l?u tr?
    /// </summary>
    public class TransferStorageRequest
    {
        public int CorpseId { get; set; }
        public int NewStorageId { get; set; }
        public string? Reason { get; set; }
    }
}
