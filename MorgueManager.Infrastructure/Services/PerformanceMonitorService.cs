using System.Collections.Concurrent;
using System.Diagnostics;
using Microsoft.Extensions.Logging;
using MorgueManager.Core.Interfaces.Services;

namespace MorgueManager.Infrastructure.Services;

/// <summary>
/// Implementation của Performance Monitor Service
/// </summary>
public class PerformanceMonitorService : IPerformanceMonitorService
{
    private readonly ILogger<PerformanceMonitorService> _logger;
    private static readonly ConcurrentBag<PerformanceMetric> _metrics = new();
    private static readonly ConcurrentBag<SlowQueryLog> _slowQueries = new();

    public PerformanceMonitorService(ILogger<PerformanceMonitorService> logger)
    {
        _logger = logger;
    }

    public IDisposable BeginMeasure(string operationName)
    {
        return new PerformanceMeasure(operationName, this);
    }

    public void LogMetric(string metricName, double value, string unit = "ms")
    {
        var metric = new PerformanceMetric
        {
            Timestamp = DateTime.Now,
            MetricName = metricName,
            Value = value,
            Unit = unit
        };

        _metrics.Add(metric);

        // Log slow operations (> 1000ms)
        if (unit == "ms" && value > 1000)
        {
            _slowQueries.Add(new SlowQueryLog
            {
                Timestamp = DateTime.Now,
                OperationName = metricName,
                DurationMs = value
            });

            _logger.LogWarning(
                "Slow operation detected: {Operation} took {Duration}ms",
                metricName, value);
        }

        // Cleanup old metrics (keep last 10000)
        if (_metrics.Count > 10000)
        {
            var toRemove = _metrics.OrderBy(m => m.Timestamp).Take(5000).ToList();
            foreach (var item in toRemove)
            {
                _metrics.TryTake(out _);
            }
        }
    }

    public Task<PerformanceStatistics> GetStatisticsAsync(DateTime fromDate, DateTime toDate)
    {
        var relevantMetrics = _metrics
            .Where(m => m.Timestamp >= fromDate && m.Timestamp <= toDate && m.Unit == "ms")
            .ToList();

        if (!relevantMetrics.Any())
        {
            return Task.FromResult(new PerformanceStatistics());
        }

        var durations = relevantMetrics.Select(m => m.Value).OrderBy(v => v).ToList();

        var stats = new PerformanceStatistics
        {
            TotalOperations = relevantMetrics.Count,
            AverageDurationMs = durations.Average(),
            MedianDurationMs = GetPercentile(durations, 50),
            P95DurationMs = GetPercentile(durations, 95),
            P99DurationMs = GetPercentile(durations, 99),
            MinDurationMs = durations.Min(),
            MaxDurationMs = durations.Max()
        };

        // Group by operation
        stats.OperationStats = relevantMetrics
            .GroupBy(m => m.MetricName)
            .ToDictionary(
                g => g.Key,
                g => new OperationStats
                {
                    OperationName = g.Key,
                    Count = g.Count(),
                    AverageDurationMs = g.Average(m => m.Value),
                    MaxDurationMs = g.Max(m => m.Value)
                });

        return Task.FromResult(stats);
    }

    public Task<List<SlowQueryLog>> GetSlowQueriesAsync(int thresholdMs = 1000, int top = 50)
    {
        var slowQueries = _slowQueries
            .Where(q => q.DurationMs >= thresholdMs)
            .OrderByDescending(q => q.DurationMs)
            .Take(top)
            .ToList();

        return Task.FromResult(slowQueries);
    }

    private double GetPercentile(List<double> sortedValues, int percentile)
    {
        if (!sortedValues.Any()) return 0;

        int index = (int)Math.Ceiling((percentile / 100.0) * sortedValues.Count) - 1;
        index = Math.Max(0, Math.Min(sortedValues.Count - 1, index));

        return sortedValues[index];
    }

    private class PerformanceMetric
    {
        public DateTime Timestamp { get; set; }
        public string MetricName { get; set; } = "";
        public double Value { get; set; }
        public string Unit { get; set; } = "";
    }

    private class PerformanceMeasure : IDisposable
    {
        private readonly string _operationName;
        private readonly PerformanceMonitorService _service;
        private readonly Stopwatch _stopwatch;

        public PerformanceMeasure(string operationName, PerformanceMonitorService service)
        {
            _operationName = operationName;
            _service = service;
            _stopwatch = Stopwatch.StartNew();
        }

        public void Dispose()
        {
            _stopwatch.Stop();
            _service.LogMetric(_operationName, _stopwatch.Elapsed.TotalMilliseconds);
        }
    }
}
