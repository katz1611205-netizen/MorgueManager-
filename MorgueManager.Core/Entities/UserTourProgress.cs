using MorgueManager.Core.Common;
using System;

namespace MorgueManager.Core.Entities
{
    /// <summary>
    /// Entity lưu trữ tiến trình tour của user
    /// </summary>
    public class UserTourProgress : BaseEntity
    {
        public int UserId { get; set; }
        public string ModuleName { get; set; } = string.Empty;
        public int CurrentStep { get; set; } = 0;
        public bool IsCompleted { get; set; } = false;
        public bool NeverShowAgain { get; set; } = false;
        public DateTime? LastViewedDate { get; set; }
        public DateTime? CompletedDate { get; set; }
        public string CompletedStepsJson { get; set; } = "[]";
        public int ViewCount { get; set; } = 0;
        public int SkipCount { get; set; } = 0;

        public virtual AppUser? User { get; set; }
    }
}
