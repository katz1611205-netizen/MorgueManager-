namespace MorgueManager.Core.Interfaces.Services;

/// <summary>
/// Service để monitor performance của Reports
/// </summary>
public interface IPerformanceMonitorService
{
    /// <summary>
    /// Bắt đầu đo performance
    /// </summary>
    IDisposable BeginMeasure(string operationName);

    /// <summary>
    /// Log performance metric
    /// </summary>
    void LogMetric(string metricName, double value, string unit = "ms");

    /// <summary>
    /// Lấy performance statistics
    /// </summary>
    Task<PerformanceStatistics> GetStatisticsAsync(DateTime fromDate, DateTime toDate);

    /// <summary>
    /// Lấy slow queries (queries > threshold)
    /// </summary>
    Task<List<SlowQueryLog>> GetSlowQueriesAsync(int thresholdMs = 1000, int top = 50);
}

/// <summary>
/// DTO cho performance statistics
/// </summary>
public class PerformanceStatistics
{
    public int TotalOperations { get; set; }
    public double AverageDurationMs { get; set; }
    public double MedianDurationMs { get; set; }
    public double P95DurationMs { get; set; }
    public double P99DurationMs { get; set; }
    public double MinDurationMs { get; set; }
    public double MaxDurationMs { get; set; }
    public Dictionary<string, OperationStats> OperationStats { get; set; } = new();
}

public class OperationStats
{
    public string OperationName { get; set; } = "";
    public int Count { get; set; }
    public double AverageDurationMs { get; set; }
    public double MaxDurationMs { get; set; }
}

public class SlowQueryLog
{
    public DateTime Timestamp { get; set; }
    public string OperationName { get; set; } = "";
    public double DurationMs { get; set; }
    public string? Parameters { get; set; }
    public string? StackTrace { get; set; }
}
