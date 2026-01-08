namespace MorgueManager.Core.DTOs
{
    /// <summary>
    /// DTO hi?n th? thông tin ng?n l?u tr? công khai (cho web QR scan)
    /// </summary>
    public class StoragePublicDto
    {
        public string LocationCode { get; set; } = string.Empty;
        public string Zone { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string StatusColor { get; set; } = string.Empty;
        
        // Thông tin ng??i ?ang l?u tr? (n?u có)
        public bool IsOccupied { get; set; }
        public string? OccupantName { get; set; }
        public string? Gender { get; set; }
        public int? Age { get; set; }
        public string? ReceptionDate { get; set; }
        public string? DeathDate { get; set; }
        public int DaysInStorage { get; set; }
        
        // Thông tin chi ti?t
        public string? CauseOfDeath { get; set; }
        public string? HealthTags { get; set; }
        public string? Notes { get; set; }
        
        // Hình ?nh nh?n d?ng
        public string? ImagePath { get; set; }
        
        // Thông tin thân nhân
        public string? RelativeName { get; set; }
        public string? RelativePhone { get; set; }
        public string? RelativeAddress { get; set; }
        
        // C?nh báo
        public bool IsOverdue { get; set; }
        public string? AlertMessage { get; set; }
        
        // Th?i gian c?p nh?t
        public string LastUpdated { get; set; } = string.Empty;
    }

    /// <summary>
    /// DTO ??n gi?n cho s? ?? kho l?nh
    /// </summary>
    public class StorageMapItemDto
    {
        public string LocationCode { get; set; } = string.Empty;
        public string Zone { get; set; } = string.Empty;
        public int State { get; set; } // 0=Available, 1=Occupied, 2=Maintenance, 3=PendingCleaning
    }
}
