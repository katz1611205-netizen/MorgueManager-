using System;

namespace MorgueManager.Core.DTOs
{
    /// <summary>
    /// L?ch s? s? d?ng ng?n l?nh
    /// </summary>
    public class StorageHistoryDto
    {
        public int Id { get; set; }
        public int StorageId { get; set; }
        public string LocationCode { get; set; } = string.Empty;

        // Thông tin thi th? ?ã l?u
        public int? CorpseId { get; set; }
        public string? CorpseName { get; set; }
        public string? Gender { get; set; }

        // Th?i gian
        public DateTime? CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }
        public int DaysStored { get; set; }

        // Tr?ng thái
        public string ActionType { get; set; } = string.Empty; // CheckIn, CheckOut, Maintenance, Cleaning
        public string? Reason { get; set; }
        public string? PerformedBy { get; set; }

        // Hi?n th?
        public string ActionTypeDisplay => ActionType switch
        {
            "CheckIn" => "Ti?p nh?n",
            "CheckOut" => "Bàn giao",
            "Transfer" => "Chuy?n ng?n",
            "Maintenance" => "B?o trì",
            "Cleaning" => "V? sinh",
            _ => ActionType
        };

        public string TimeDisplay => CheckInTime?.ToString("dd/MM/yyyy HH:mm") ?? "";
    }

    /// <summary>
    /// Thông báo c?nh báo ng?n l?nh
    /// </summary>
    public class StorageAlertDto
    {
        public int StorageId { get; set; }
        public string LocationCode { get; set; } = string.Empty;
        public string CorpseName { get; set; } = string.Empty;
        public int DaysInStorage { get; set; }
        public int DaysOverdue { get; set; }
        public string AlertLevel { get; set; } = string.Empty; // Warning, Critical
        public string Message { get; set; } = string.Empty;

        public string AlertLevelDisplay => AlertLevel switch
        {
            "Warning" => "?? C?nh báo",
            "Critical" => "?? Nghiêm tr?ng",
            _ => AlertLevel
        };
    }
}
