using System;
using System.Collections.Generic;

namespace MorgueManager.Core.DTOs
{
    /// <summary>
    /// Tour configuration cho từng module
    /// </summary>
    public class TourDto
    {
        public int Id { get; set; }
        public string ModuleName { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int TotalSteps { get; set; }
        public bool IsEnabled { get; set; } = true;
        public string Version { get; set; } = "1.0";
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? UpdatedDate { get; set; }
        public List<TourStepDto> Steps { get; set; } = new List<TourStepDto>();
    }

    /// <summary>
    /// Chi tiết từng bước trong tour
    /// </summary>
    public class TourStepDto
    {
        public int Id { get; set; }
        public int TourId { get; set; }
        public int StepNumber { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? TargetElementId { get; set; }
        public TourStepPosition Position { get; set; } = TourStepPosition.Bottom;
        public string Icon { get; set; } = "📋";
        public string? ImageUrl { get; set; }
        public string NextButtonText { get; set; } = "Tiếp theo →";
        public string PreviousButtonText { get; set; } = "← Quay lại";
        public bool ShowSkipButton { get; set; } = true;
        public int DisplayDuration { get; set; } = 0;
        public string? ActionType { get; set; }
        public string? ActionData { get; set; }
    }

    /// <summary>
    /// Vị trí hiển thị tooltip
    /// </summary>
    public enum TourStepPosition
    {
        Top,
        Bottom,
        Left,
        Right,
        Center,
        TopLeft,
        TopRight,
        BottomLeft,
        BottomRight
    }

    /// <summary>
    /// Track progress của user với tour
    /// </summary>
    public class UserTourProgressDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string ModuleName { get; set; } = string.Empty;
        public int CurrentStep { get; set; } = 0;
        public bool IsCompleted { get; set; } = false;
        public bool NeverShowAgain { get; set; } = false;
        public DateTime? LastViewedDate { get; set; }
        public DateTime? CompletedDate { get; set; }
        public List<int> CompletedSteps { get; set; } = new List<int>();
        public int ViewCount { get; set; } = 0;
        public int SkipCount { get; set; } = 0;
    }

    /// <summary>
    /// Request để bắt đầu tour
    /// </summary>
    public class StartTourRequest
    {
        public string ModuleName { get; set; } = string.Empty;
        public bool ForceRestart { get; set; } = false;
    }

    /// <summary>
    /// Request cập nhật progress
    /// </summary>
    public class UpdateTourProgressRequest
    {
        public string ModuleName { get; set; } = string.Empty;
        public int StepNumber { get; set; }
        public bool IsCompleted { get; set; } = false;
        public bool NeverShowAgain { get; set; } = false;
    }

    /// <summary>
    /// Request reset tour
    /// </summary>
    public class ResetTourRequest
    {
        public string? ModuleName { get; set; }
        public bool ResetAllModules { get; set; } = false;
    }

    /// <summary>
    /// Response cho tour API
    /// </summary>
    public class TourResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public TourDto? Tour { get; set; }
        public UserTourProgressDto? Progress { get; set; }
        public bool ShouldShowTour { get; set; } = false;
    }

    /// <summary>
    /// Statistics cho admin
    /// </summary>
    public class TourStatisticsDto
    {
        public string ModuleName { get; set; } = string.Empty;
        public int TotalUsers { get; set; }
        public int CompletedUsers { get; set; }
        public int InProgressUsers { get; set; }
        public int SkippedUsers { get; set; }
        public double CompletionRate { get; set; }
        public double AverageStepsCompleted { get; set; }
        public Dictionary<int, int> StepDropOffCounts { get; set; } = new Dictionary<int, int>();
        public DateTime? LastUpdated { get; set; }
    }
}
