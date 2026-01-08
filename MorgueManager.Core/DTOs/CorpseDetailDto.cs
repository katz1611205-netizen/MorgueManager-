using System;

namespace MorgueManager.Core.DTOs
{
    public class CorpseDetailDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public int? Age { get; set; }
        public string IdentityNumber { get; set; } = string.Empty;
        public DateTime ReceptionTime { get; set; }
        public DateTime? DeathTime { get; set; }
        public DateTime? HandoverTime { get; set; }

        // Thông tin lưu trữ
        public string StorageLocation { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public string CauseOfDeath { get; set; } = string.Empty;
        public string HealthTags { get; set; } = string.Empty;
        public string ImagePath { get; set; } = string.Empty;

        // Thông tin thân nhân
        public string RelativeName { get; set; } = string.Empty;
        public string RelativePhone { get; set; } = string.Empty;
        public string RelativeAddress { get; set; } = string.Empty;

        // Tài sản cá nhân
        public string BelongingsInfo { get; set; } = string.Empty;

        // Thông tin thanh toán (Tính toán)
        public int DaysInStorage { get; set; }
        public decimal PricePerDay { get; set; }
        public decimal TotalCost { get; set; }
    }
}
