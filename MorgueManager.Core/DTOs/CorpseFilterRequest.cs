using MorgueManager.Core.Enums;
using System;

namespace MorgueManager.Core.DTOs
{
    /// <summary>
    /// Request cho b? l?c nâng cao danh sách thi th?
    /// </summary>
    public class CorpseFilterRequest
    {
        /// <summary>
        /// T? khóa tìm ki?m (tên, CCCD, mã ng?n)
        /// </summary>
        public string? Keyword { get; set; }

        /// <summary>
        /// L?c theo tr?ng thái
        /// </summary>
        public CorpseStatus? Status { get; set; }

        /// <summary>
        /// L?c theo khu v?c (Zone)
        /// </summary>
        public StorageZone? Zone { get; set; }

        /// <summary>
        /// L?c t? ngày ti?p nh?n
        /// </summary>
        public DateTime? FromDate { get; set; }

        /// <summary>
        /// L?c ??n ngày ti?p nh?n
        /// </summary>
        public DateTime? ToDate { get; set; }

        /// <summary>
        /// Ch? l?c các h? s? quá h?n (> ng??ng c?nh báo)
        /// </summary>
        public bool? IsOverdue { get; set; }

        /// <summary>
        /// L?c theo gi?i tính
        /// </summary>
        public Gender? Gender { get; set; }

        /// <summary>
        /// S?p x?p theo (ReceptionTime, FullName, Status)
        /// </summary>
        public string? SortBy { get; set; } = "ReceptionTime";

        /// <summary>
        /// Th? t? s?p x?p (asc/desc)
        /// </summary>
        public bool SortDescending { get; set; } = true;
    }
}
