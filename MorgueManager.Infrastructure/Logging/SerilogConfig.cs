using Serilog;
using Serilog.Events;
using System;
using System.IO;

namespace MorgueManager.Infrastructure.Logging
{
    /// <summary>
    /// Serilog configuration helper for the application
    /// </summary>
    public static class SerilogConfig
    {
        private static readonly string LogDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");

        /// <summary>
        /// Configure and create the Serilog logger
        /// </summary>
        public static ILogger CreateLogger()
        {
            // Ensure log directory exists
            if (!Directory.Exists(LogDirectory))
                Directory.CreateDirectory(LogDirectory);

            return new LoggerConfiguration()
                .MinimumLevel.Information()
                .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
                .MinimumLevel.Override("Microsoft.EntityFrameworkCore", LogEventLevel.Warning)
                .Enrich.FromLogContext()
                .WriteTo.File(
                    path: Path.Combine(LogDirectory, "app_.log"),
                    rollingInterval: RollingInterval.Day,
                    retainedFileCountLimit: 30,
                    outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level:u3}] [{SourceContext}] {Message:lj}{NewLine}{Exception}",
                    fileSizeLimitBytes: 10 * 1024 * 1024, // 10MB per file
                    rollOnFileSizeLimit: true
                )
                .WriteTo.File(
                    path: Path.Combine(LogDirectory, "errors_.log"),
                    restrictedToMinimumLevel: LogEventLevel.Error,
                    rollingInterval: RollingInterval.Day,
                    retainedFileCountLimit: 60,
                    outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level:u3}] [{SourceContext}] {Message:lj}{NewLine}{Exception}"
                )
                .CreateLogger();
        }

        /// <summary>
        /// Get the log directory path
        /// </summary>
        public static string GetLogDirectory() => LogDirectory;

        /// <summary>
        /// Clean up old log files beyond retention period
        /// </summary>
        public static int CleanupOldLogs(int daysToKeep = 30)
        {
            int deletedCount = 0;
            try
            {
                if (!Directory.Exists(LogDirectory)) return 0;

                var cutoffDate = DateTime.Now.AddDays(-daysToKeep);
                var logFiles = Directory.GetFiles(LogDirectory, "*.log");

                foreach (var file in logFiles)
                {
                    var fileInfo = new FileInfo(file);
                    if (fileInfo.LastWriteTime < cutoffDate)
                    {
                        try
                        {
                            File.Delete(file);
                            deletedCount++;
                        }
                        catch
                        {
                            // Ignore files that can't be deleted (in use)
                        }
                    }
                }
            }
            catch
            {
                // Ignore cleanup errors
            }

            return deletedCount;
        }

        /// <summary>
        /// Get total size of log files
        /// </summary>
        public static long GetLogFilesSize()
        {
            try
            {
                if (!Directory.Exists(LogDirectory)) return 0;

                var files = Directory.GetFiles(LogDirectory, "*.log");
                long totalSize = 0;
                foreach (var file in files)
                {
                    totalSize += new FileInfo(file).Length;
                }
                return totalSize;
            }
            catch
            {
                return 0;
            }
        }

        /// <summary>
        /// Format file size for display
        /// </summary>
        public static string FormatFileSize(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB" };
            int order = 0;
            double len = bytes;
            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len /= 1024;
            }
            return $"{len:0.##} {sizes[order]}";
        }
    }
}
