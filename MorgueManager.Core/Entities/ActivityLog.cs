using MorgueManager.Core.Common;
using System;

namespace MorgueManager.Core.Entities
{
    /// <summary>
    /// L?u tr? l?ch s? ho?t ??ng trong h? th?ng
    /// </summary>
    public class ActivityLog : BaseEntity
    {
        /// <summary>
        /// Lo?i ho?t ??ng: Create, Update, Delete, Handover, Transfer, Export, Login, etc.
        /// </summary>
        public string ActionType { get; set; } = string.Empty;

        /// <summary>
        /// Mô t? chi ti?t ho?t ??ng
        /// </summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Tên b?ng/entity liên quan (vd: Corpse, Storage, User)
        /// </summary>
        public string EntityType { get; set; } = string.Empty;

        /// <summary>
        /// ID c?a entity liên quan
        /// </summary>
        public int? EntityId { get; set; }

        /// <summary>
        /// D? li?u c? (JSON) tr??c khi thay ??i
        /// </summary>
        public string? OldValues { get; set; }

        /// <summary>
        /// D? li?u m?i (JSON) sau khi thay ??i
        /// </summary>
        public string? NewValues { get; set; }

        /// <summary>
        /// ID ng??i th?c hi?n
        /// </summary>
        public int? UserId { get; set; }

        /// <summary>
        /// Tên ng??i th?c hi?n
        /// </summary>
        public string UserName { get; set; } = string.Empty;

        /// <summary>
        /// ??a ch? IP
        /// </summary>
        public string? IpAddress { get; set; }

        /// <summary>
        /// Th?i gian th?c hi?n
        /// </summary>
        public DateTime ActionTime { get; set; } = DateTime.Now;

        // Navigation
        public virtual AppUser? User { get; set; }
    }
}
