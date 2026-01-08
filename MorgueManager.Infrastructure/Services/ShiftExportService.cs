using MorgueManager.Core.DTOs;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MorgueManager.Infrastructure.Services
{
    /// <summary>
    /// Service for exporting shift data to various formats
    /// </summary>
    public class ShiftExportService
    {
        /// <summary>
        /// Export shift schedules to CSV format
        /// </summary>
        public async Task<byte[]> ExportToCSVAsync(List<ScheduleDto> schedules)
        {
            var sb = new StringBuilder();
            
            // Header
            sb.AppendLine("Ngày,Ca trực,Nhân viên,Trạng thái,Check-in,Check-out,Thời lượng,Hoạt động,Sự cố,Ghi chú");
            
            // Data rows
            foreach (var schedule in schedules)
            {
                var duration = CalculateDuration(schedule);
                var checkIn = schedule.CheckInTime?.ToString("HH:mm:ss") ?? "-";
                var checkOut = schedule.CheckOutTime?.ToString("HH:mm:ss") ?? "-";
                var notes = (schedule.Notes ?? "").Replace(",", ";").Replace("\n", " ");
                
                sb.AppendLine($"{schedule.DisplayDate}," +
                    $"{schedule.ShiftName}," +
                    $"{schedule.UserFullName}," +
                    $"{GetStatusText(schedule.StatusCode)}," +
                    $"{checkIn}," +
                    $"{checkOut}," +
                    $"{duration}," +
                    $"{schedule.TotalActivities}," +
                    $"{schedule.IssuesReported}," +
                    $"\"{notes}\"");
            }
            
            return await Task.FromResult(Encoding.UTF8.GetBytes(sb.ToString()));
        }

        /// <summary>
        /// Export to Excel-compatible HTML format
        /// </summary>
        public async Task<byte[]> ExportToExcelHTMLAsync(List<ScheduleDto> schedules)
        {
            var html = new StringBuilder();
            
            html.AppendLine("<html xmlns:x=\"urn:schemas-microsoft-com:office:excel\">");
            html.AppendLine("<head>");
            html.AppendLine("<meta http-equiv=\"content-type\" content=\"text/html; charset=UTF-8\"/>");
            html.AppendLine("<style>");
            html.AppendLine("table { border-collapse: collapse; width: 100%; }");
            html.AppendLine("th, td { border: 1px solid #ddd; padding: 8px; text-align: left; }");
            html.AppendLine("th { background-color: #4F46E5; color: white; font-weight: bold; }");
            html.AppendLine("tr:nth-child(even) { background-color: #f2f2f2; }");
            html.AppendLine(".status-0 { color: #64748B; }");
            html.AppendLine(".status-1 { color: #3B82F6; }");
            html.AppendLine(".status-2 { color: #10B981; font-weight: bold; }");
            html.AppendLine(".status-3 { color: #22C55E; }");
            html.AppendLine(".status-4 { color: #EF4444; }");
            html.AppendLine(".status-5 { color: #F59E0B; }");
            html.AppendLine("</style>");
            html.AppendLine("</head>");
            html.AppendLine("<body>");
            
            html.AppendLine("<h1>Báo cáo lịch trực</h1>");
            html.AppendLine($"<p>Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm:ss}</p>");
            html.AppendLine($"<p>Tổng số ca: {schedules.Count}</p>");
            
            html.AppendLine("<table>");
            html.AppendLine("<tr>");
            html.AppendLine("<th>STT</th>");
            html.AppendLine("<th>Ngày</th>");
            html.AppendLine("<th>Ca trực</th>");
            html.AppendLine("<th>Nhân viên</th>");
            html.AppendLine("<th>Trạng thái</th>");
            html.AppendLine("<th>Check-in</th>");
            html.AppendLine("<th>Check-out</th>");
            html.AppendLine("<th>Thời lượng</th>");
            html.AppendLine("<th>Hoạt động</th>");
            html.AppendLine("<th>Sự cố</th>");
            html.AppendLine("<th>Ghi chú</th>");
            html.AppendLine("</tr>");
            
            int index = 1;
            foreach (var schedule in schedules)
            {
                var duration = CalculateDuration(schedule);
                var checkIn = schedule.CheckInTime?.ToString("HH:mm:ss") ?? "-";
                var checkOut = schedule.CheckOutTime?.ToString("HH:mm:ss") ?? "-";
                var notes = (schedule.Notes ?? "-").Replace("<", "&lt;").Replace(">", "&gt;");
                
                html.AppendLine("<tr>");
                html.AppendLine($"<td>{index}</td>");
                html.AppendLine($"<td>{schedule.DisplayDate}</td>");
                html.AppendLine($"<td>{schedule.ShiftIcon} {schedule.ShiftName}</td>");
                html.AppendLine($"<td>{schedule.UserFullName}</td>");
                html.AppendLine($"<td class=\"status-{schedule.StatusCode}\">{GetStatusText(schedule.StatusCode)}</td>");
                html.AppendLine($"<td>{checkIn}</td>");
                html.AppendLine($"<td>{checkOut}</td>");
                html.AppendLine($"<td>{duration}</td>");
                html.AppendLine($"<td>{schedule.TotalActivities}</td>");
                html.AppendLine($"<td>{schedule.IssuesReported}</td>");
                html.AppendLine($"<td>{notes}</td>");
                html.AppendLine("</tr>");
                index++;
            }
            
            html.AppendLine("</table>");
            html.AppendLine("</body>");
            html.AppendLine("</html>");
            
            return await Task.FromResult(Encoding.UTF8.GetBytes(html.ToString()));
        }

        /// <summary>
        /// Export performance report to HTML
        /// </summary>
        public async Task<byte[]> ExportPerformanceReportAsync(ShiftPerformanceReportDto report)
        {
            var html = new StringBuilder();
            
            html.AppendLine("<html>");
            html.AppendLine("<head>");
            html.AppendLine("<meta charset=\"UTF-8\"/>");
            html.AppendLine("<style>");
            html.AppendLine("body { font-family: Arial, sans-serif; margin: 20px; }");
            html.AppendLine("h1 { color: #4F46E5; }");
            html.AppendLine(".summary { background: #f8f9fa; padding: 15px; border-radius: 8px; margin-bottom: 20px; }");
            html.AppendLine(".metric { display: inline-block; margin: 10px 20px; }");
            html.AppendLine(".metric-label { color: #666; font-size: 14px; }");
            html.AppendLine(".metric-value { color: #4F46E5; font-size: 24px; font-weight: bold; }");
            html.AppendLine("table { border-collapse: collapse; width: 100%; margin-top: 20px; }");
            html.AppendLine("th, td { border: 1px solid #ddd; padding: 12px; text-align: left; }");
            html.AppendLine("th { background-color: #4F46E5; color: white; }");
            html.AppendLine("</style>");
            html.AppendLine("</head>");
            html.AppendLine("<body>");
            
            html.AppendLine("<h1>📊 Báo cáo hiệu suất ca trực</h1>");
            html.AppendLine($"<p>Kỳ báo cáo: {report.StartDate:dd/MM/yyyy} - {report.EndDate:dd/MM/yyyy}</p>");
            html.AppendLine($"<p>Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm:ss}</p>");
            
            html.AppendLine("<div class=\"summary\">");
            html.AppendLine("<h2>Tổng quan</h2>");
            html.AppendLine($"<div class=\"metric\"><div class=\"metric-label\">Tổng ca trực</div><div class=\"metric-value\">{report.TotalShifts}</div></div>");
            html.AppendLine($"<div class=\"metric\"><div class=\"metric-label\">Hoàn thành</div><div class=\"metric-value\">{report.CompletedShifts}</div></div>");
            html.AppendLine($"<div class=\"metric\"><div class=\"metric-label\">Tỷ lệ hoàn thành</div><div class=\"metric-value\">{report.CompletionRate:F1}%</div></div>");
            
            var avgActivities = report.TotalShifts > 0 ? report.TotalActivities / (double)report.TotalShifts : 0;
            html.AppendLine($"<div class=\"metric\"><div class=\"metric-label\">Hoạt động/Ca</div><div class=\"metric-value\">{avgActivities:F1}</div></div>");
            html.AppendLine("</div>");
            
            html.AppendLine("<h2>Hiệu suất nhân viên</h2>");
            html.AppendLine("<table>");
            html.AppendLine("<tr><th>STT</th><th>Nhân viên</th><th>Ca hoàn thành</th><th>Hoạt động</th><th>Sự cố</th><th>Đánh giá</th></tr>");
            
            int rank = 1;
            foreach (var emp in report.EmployeePerformances.OrderByDescending(e => e.PerformanceRating))
            {
                html.AppendLine("<tr>");
                html.AppendLine($"<td>{rank}</td>");
                html.AppendLine($"<td>{emp.UserFullName}</td>");
                html.AppendLine($"<td>{emp.CompletedShifts}</td>");
                html.AppendLine($"<td>{emp.TotalActivities}</td>");
                html.AppendLine($"<td>{emp.IssuesReported}</td>");
                html.AppendLine($"<td>{emp.PerformanceRating:F2} ⭐</td>");
                html.AppendLine("</tr>");
                rank++;
            }
            
            html.AppendLine("</table>");
            html.AppendLine("</body>");
            html.AppendLine("</html>");
            
            return await Task.FromResult(Encoding.UTF8.GetBytes(html.ToString()));
        }

        /// <summary>
        /// Export to iCal format for calendar integration
        /// </summary>
        public async Task<byte[]> ExportToICalAsync(List<ScheduleDto> schedules)
        {
            var sb = new StringBuilder();
            
            sb.AppendLine("BEGIN:VCALENDAR");
            sb.AppendLine("VERSION:2.0");
            sb.AppendLine("PRODID:-//Morgue Manager//Shift Schedule//VI");
            sb.AppendLine("CALSCALE:GREGORIAN");
            sb.AppendLine("METHOD:PUBLISH");
            sb.AppendLine("X-WR-CALNAME:Lịch trực Morgue Manager");
            sb.AppendLine("X-WR-TIMEZONE:Asia/Ho_Chi_Minh");
            
            foreach (var schedule in schedules)
            {
                var startTime = schedule.Date.Date.Add(schedule.ShiftStartTime);
                var endTime = schedule.Date.Date.Add(schedule.ShiftEndTime);
                
                sb.AppendLine("BEGIN:VEVENT");
                sb.AppendLine($"UID:{schedule.ScheduleId}@morguemanager.com");
                sb.AppendLine($"DTSTAMP:{DateTime.UtcNow:yyyyMMddTHHmmssZ}");
                sb.AppendLine($"DTSTART:{startTime:yyyyMMddTHHmmss}");
                sb.AppendLine($"DTEND:{endTime:yyyyMMddTHHmmss}");
                sb.AppendLine($"SUMMARY:{schedule.ShiftIcon} {schedule.ShiftName} - {schedule.UserFullName}");
                sb.AppendLine($"DESCRIPTION:Trạng thái: {GetStatusText(schedule.StatusCode)}\\nHoạt động: {schedule.TotalActivities}\\nSự cố: {schedule.IssuesReported}");
                sb.AppendLine($"LOCATION:Morgue Facility");
                sb.AppendLine($"STATUS:{GetICalStatus(schedule.StatusCode)}");
                
                // Add alarm 15 minutes before
                sb.AppendLine("BEGIN:VALARM");
                sb.AppendLine("TRIGGER:-PT15M");
                sb.AppendLine("ACTION:DISPLAY");
                sb.AppendLine($"DESCRIPTION:Ca trực {schedule.ShiftName} sắp bắt đầu");
                sb.AppendLine("END:VALARM");
                
                sb.AppendLine("END:VEVENT");
            }
            
            sb.AppendLine("END:VCALENDAR");
            
            return await Task.FromResult(Encoding.UTF8.GetBytes(sb.ToString()));
        }

        /// <summary>
        /// Generate statistics summary
        /// </summary>
        public ShiftExportStatistics GenerateStatistics(List<ScheduleDto> schedules)
        {
            return new ShiftExportStatistics
            {
                TotalSchedules = schedules.Count,
                CompletedShifts = schedules.Count(s => s.StatusCode == 3),
                PendingShifts = schedules.Count(s => s.StatusCode <= 1),
                CancelledShifts = schedules.Count(s => s.StatusCode == 4),
                TotalActivities = schedules.Sum(s => s.TotalActivities),
                TotalIssues = schedules.Sum(s => s.IssuesReported),
                ByShift = schedules.GroupBy(s => s.ShiftName).ToDictionary(g => g.Key, g => g.Count()),
                ByStatus = schedules.GroupBy(s => s.StatusCode).ToDictionary(g => GetStatusText(g.Key), g => g.Count())
            };
        }

        private string CalculateDuration(ScheduleDto schedule)
        {
            if (schedule.CheckInTime.HasValue && schedule.CheckOutTime.HasValue)
            {
                var duration = schedule.CheckOutTime.Value - schedule.CheckInTime.Value;
                return $"{duration.Hours}h {duration.Minutes}m";
            }
            return "-";
        }

        private string GetStatusText(int status)
        {
            return status switch
            {
                0 => "Đã lên lịch",
                1 => "Đã xác nhận",
                2 => "Đang trực",
                3 => "Hoàn thành",
                4 => "Đã hủy",
                5 => "Vắng mặt",
                _ => "Không xác định"
            };
        }

        private string GetICalStatus(int status)
        {
            return status switch
            {
                3 => "CONFIRMED",
                4 => "CANCELLED",
                _ => "TENTATIVE"
            };
        }
    }

    public class ShiftExportStatistics
    {
        public int TotalSchedules { get; set; }
        public int CompletedShifts { get; set; }
        public int PendingShifts { get; set; }
        public int CancelledShifts { get; set; }
        public int TotalActivities { get; set; }
        public int TotalIssues { get; set; }
        public Dictionary<string, int> ByShift { get; set; } = new();
        public Dictionary<string, int> ByStatus { get; set; } = new();
    }
}
