using System.Globalization;

namespace MorgueManager.MauiApp.Services;

public static class ReportFormatHelper
{
    private static readonly CultureInfo VietnameseCulture = new("vi-VN");

    public static string FormatCurrency(decimal amount)
    {
        return $"{amount:N0} VNĐ";
    }

    public static string FormatCurrencyShort(decimal amount)
    {
        if (amount >= 1_000_000_000)
            return $"{amount / 1_000_000_000:F1}B VNĐ";
        if (amount >= 1_000_000)
            return $"{amount / 1_000_000:F1}M VNĐ";
        if (amount >= 1_000)
            return $"{amount / 1_000:F0}K VNĐ";
        return $"{amount:F0} VNĐ";
    }

    public static string FormatNumber(int number)
    {
        return number.ToString("N0", VietnameseCulture);
    }

    public static string FormatPercentage(double percentage)
    {
        return $"{percentage:F1}%";
    }

    public static string FormatDate(DateTime date)
    {
        return date.ToString("dd/MM/yyyy", VietnameseCulture);
    }

    public static string FormatDateTime(DateTime dateTime)
    {
        return dateTime.ToString("dd/MM/yyyy HH:mm", VietnameseCulture);
    }

    public static string FormatDateRange(DateTime fromDate, DateTime toDate)
    {
        return $"{FormatDate(fromDate)} - {FormatDate(toDate)}";
    }

    public static string GetReportTypeDisplayName(string reportType)
    {
        return reportType switch
        {
            "Summary" => "Báo cáo Tổng hợp",
            "Storage" => "Báo cáo Kho lạnh",
            "Financial" => "Báo cáo Tài chính",
            "Overdue" => "Báo cáo Quá hạn",
            _ => reportType
        };
    }

    public static string GetReportIcon(string reportType)
    {
        return reportType switch
        {
            "Summary" => "📈",
            "Storage" => "🗄️",
            "Financial" => "💰",
            "Overdue" => "⚠️",
            _ => "📊"
        };
    }

    public static string GetFormatIcon(string format)
    {
        return format.ToLower() switch
        {
            "pdf" => "📄",
            "excel" => "📊",
            "csv" => "📋",
            _ => "📁"
        };
    }

    public static string GetSeverityColor(string severity)
    {
        return severity switch
        {
            "Critical" => "#ef4444",
            "Warning" => "#f59e0b",
            "Info" => "#3b82f6",
            "Success" => "#10b981",
            _ => "#6b7280"
        };
    }

    public static string GetSeverityBadge(string severity)
    {
        return severity switch
        {
            "Critical" => "🔴 Nghiêm trọng",
            "Warning" => "⚠️ Cảnh báo",
            "Info" => "ℹ️ Thông tin",
            "Success" => "✅ Bình thường",
            _ => severity
        };
    }

    public static string GetStatusDisplay(string status)
    {
        return status switch
        {
            "Available" => "✓ Trống",
            "Occupied" => "● Đang dùng",
            "Maintenance" => "⚙ Bảo trì",
            "PendingCleaning" => "🧹 Chờ vệ sinh",
            "InStorage" => "Đang lưu",
            "HandedOver" => "Đã bàn giao",
            "Decomposed" => "Đã hỏa táng",
            _ => status
        };
    }

    public static string GetUsageClass(double percentage)
    {
        if (percentage >= 90) return "usage-critical";
        if (percentage >= 80) return "usage-high";
        if (percentage >= 60) return "usage-medium";
        return "usage-normal";
    }

    public static string GetUsageLabel(double percentage)
    {
        if (percentage >= 90) return "⚠️ Gần đầy";
        if (percentage >= 80) return "⚠ Cao";
        if (percentage >= 60) return "📊 Trung bình";
        return "✓ Bình thường";
    }

    public static string FormatDuration(int days)
    {
        if (days == 0) return "Hôm nay";
        if (days == 1) return "1 ngày";
        if (days < 30) return $"{days} ngày";
        
        var months = days / 30;
        var remainingDays = days % 30;
        
        if (remainingDays == 0)
            return $"{months} tháng";
        
        return $"{months} tháng {remainingDays} ngày";
    }

    public static string GetTrendIcon(double? trend)
    {
        if (!trend.HasValue) return "";
        if (trend.Value > 0) return "↑";
        if (trend.Value < 0) return "↓";
        return "→";
    }

    public static string GetTrendClass(double? trend)
    {
        if (!trend.HasValue) return "";
        if (trend.Value > 0) return "trend-up";
        if (trend.Value < 0) return "trend-down";
        return "trend-stable";
    }

    public static string GetFileSize(long bytes)
    {
        string[] sizes = { "B", "KB", "MB", "GB" };
        double len = bytes;
        int order = 0;
        
        while (len >= 1024 && order < sizes.Length - 1)
        {
            order++;
            len /= 1024;
        }

        return $"{len:F1} {sizes[order]}";
    }

    public static string GetRelativeTime(DateTime dateTime)
    {
        var now = DateTime.Now;
        var diff = now - dateTime;

        if (diff.TotalMinutes < 1)
            return "Vừa xong";
        if (diff.TotalMinutes < 60)
            return $"{(int)diff.TotalMinutes} phút trước";
        if (diff.TotalHours < 24)
            return $"{(int)diff.TotalHours} giờ trước";
        if (diff.TotalDays < 7)
            return $"{(int)diff.TotalDays} ngày trước";
        if (diff.TotalDays < 30)
            return $"{(int)(diff.TotalDays / 7)} tuần trước";
        if (diff.TotalDays < 365)
            return $"{(int)(diff.TotalDays / 30)} tháng trước";
        
        return $"{(int)(diff.TotalDays / 365)} năm trước";
    }

    public static string GenerateFileName(string reportType, string format, DateTime? fromDate = null, DateTime? toDate = null)
    {
        var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        var dateRange = "";

        if (fromDate.HasValue && toDate.HasValue)
        {
            dateRange = $"_{fromDate.Value:yyyyMMdd}_{toDate.Value:yyyyMMdd}";
        }

        var extension = format.ToLower() == "pdf" ? "pdf" : "xlsx";

        return $"{reportType}{dateRange}_{timestamp}.{extension}";
    }

    public static bool IsRecentExport(DateTime exportTime, int minutesThreshold = 30)
    {
        return (DateTime.Now - exportTime).TotalMinutes <= minutesThreshold;
    }

    public static string GetExportStatusBadge(DateTime exportTime)
    {
        if (IsRecentExport(exportTime, 5))
            return "🆕 Mới";
        if (IsRecentExport(exportTime, 30))
            return "⏰ Gần đây";
        return "";
    }
}
