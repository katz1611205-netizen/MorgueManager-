using MorgueManager.Core.Enums;
using System;

namespace MorgueManager.Core.DTOs
{
    public class CreateCorpseRequest
    {
        public string FullName { get; set; } = string.Empty;
        public Gender Gender { get; set; }
        public string? IdentityNumber { get; set; } // CCCD
        public DateTime ReceptionTime { get; set; } = DateTime.Now;
        public int? StorageId { get; set; } // Ngăn lạnh được chọn
        public string? ImagePath { get; set; } // Đường dẫn ảnh
        
        // Thông tin y tế - Tách riêng từng trường
        public string? CauseOfDeath { get; set; } // Nguyên nhân tử vong
        public string? HealthTags { get; set; } // Cảnh báo y tế
        public int? Age { get; set; } // Tuổi
        public DateTime? DeathTime { get; set; } // Thời gian tử vong
        public string? Notes { get; set; } // Ghi chú bổ sung
        
        // Thông tin thân nhân
        public string? RelativeName { get; set; }
        public string? RelativePhone { get; set; }
        public string? RelativeAddress { get; set; }
        
        // Tài sản cá nhân
        public string? PersonalBelongings { get; set; }
    }
}