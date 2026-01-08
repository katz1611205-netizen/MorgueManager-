using System;
using System.Collections.Generic;

namespace MorgueManager.Core.DTOs
{
    /// <summary>
    /// Advanced search request for shift schedules
    /// </summary>
    public class ShiftSearchRequest
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? UserId { get; set; }
        public int? ShiftId { get; set; }
        public int? Status { get; set; }
        public bool? IsCheckedIn { get; set; }
        public bool? IsCheckedOut { get; set; }
        public bool? HasSubstitute { get; set; }
        public bool? HasIssues { get; set; }
        public int? MinActivities { get; set; }
        public int? MaxActivities { get; set; }
        public string? Keyword { get; set; }
        public string? SortBy { get; set; }
        public bool SortDescending { get; set; }
    }

    /// <summary>
    /// Search result with metadata
    /// </summary>
    public class ShiftSearchResult
    {
        public List<ScheduleDto> Schedules { get; set; } = new();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => PageSize > 0 ? (int)Math.Ceiling(TotalCount / (double)PageSize) : 0;
        public ShiftSearchStatistics Statistics { get; set; } = new();
    }

    /// <summary>
    /// Statistics for search results
    /// </summary>
    public class ShiftSearchStatistics
    {
        public int TotalSchedules { get; set; }
        public int CompletedShifts { get; set; }
        public int PendingShifts { get; set; }
        public int CancelledShifts { get; set; }
        public int TotalActivities { get; set; }
        public int TotalIssues { get; set; }
        public TimeSpan TotalDuration { get; set; }
        public Dictionary<string, int> ByShift { get; set; } = new();
        public Dictionary<string, int> ByStatus { get; set; } = new();
    }
}
