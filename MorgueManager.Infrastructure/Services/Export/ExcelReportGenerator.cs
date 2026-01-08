using OfficeOpenXml;
using OfficeOpenXml.Style;
using MorgueManager.Core.DTOs;
using System.Drawing;

namespace MorgueManager.Infrastructure.Services.Export;

public class ExcelReportGenerator
{
    static ExcelReportGenerator()
    {
        // ✅ FIX EPPlus 8 License - Dùng SetNonCommercialPersonal() cho noncommercial use
        ExcelPackage.License.SetNonCommercialPersonal("MorgueManager");
    }

    public ExcelReportGenerator()
    {
        // Constructor không cần set license vì đã set trong static constructor
    }

    #region Summary Report

    public byte[] GenerateSummaryReportExcel(ReportSummaryDto data)
    {
        using var package = new ExcelPackage();

        CreateSummarySheet(package.Workbook.Worksheets.Add("Tổng quan"), data);
        
        if (data.DailyStats.Any())
            CreateDailyStatsSheet(package.Workbook.Worksheets.Add("Chi tiết theo ngày"), data.DailyStats);
        
        if (data.ZoneStats.Any())
            CreateZoneStatsSheet(package.Workbook.Worksheets.Add("Theo khu vực"), data.ZoneStats);
        
        if (data.TopCausesOfDeath.Any())
            CreateCausesSheet(package.Workbook.Worksheets.Add("Nguyên nhân tử vong"), data.TopCausesOfDeath);

        return package.GetAsByteArray();
    }

    private void CreateSummarySheet(ExcelWorksheet ws, ReportSummaryDto data)
    {
        ws.Cells["A1"].Value = "BÁO CÁO TỔNG HỢP";
        ws.Cells["A1:E1"].Merge = true;
        StyleHeader(ws.Cells["A1:E1"], 16, true);

        ws.Cells["A2"].Value = $"Từ ngày: {data.FromDate:dd/MM/yyyy}";
        ws.Cells["D2"].Value = $"Đến ngày: {data.ToDate:dd/MM/yyyy}";

        int row = 4;
        ws.Cells[row, 1].Value = "THỐNG KÊ THI THỂ";
        StyleSectionHeader(ws.Cells[row, 1, row, 2]);
        row++;

        var corpseStats = new (string label, object value)[]
        {
            ("Tổng tiếp nhận", data.TotalReceived),
            ("Đang lưu kho", data.TotalInStorage),
            ("Đã bàn giao", data.TotalHandedOver),
            ("Quá hạn", data.TotalOverdue)
        };

        foreach (var stat in corpseStats)
        {
            ws.Cells[row, 1].Value = stat.label;
            ws.Cells[row, 2].Value = stat.value;
            ws.Cells[row, 2].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
            row++;
        }

        row++;
        ws.Cells[row, 1].Value = "THỐNG KÊ KHO LẠNH";
        StyleSectionHeader(ws.Cells[row, 1, row, 2]);
        row++;

        var storageStats = new (string label, object value)[]
        {
            ("Tổng số ngăn", data.TotalStorageSlots),
            ("Đang sử dụng", data.OccupiedSlots),
            ("Còn trống", data.AvailableSlots),
            ("Bảo trì", data.MaintenanceSlots),
            ("Tỷ lệ lấp đầy", $"{data.UsagePercentage}%")
        };

        foreach (var stat in storageStats)
        {
            ws.Cells[row, 1].Value = stat.label;
            ws.Cells[row, 2].Value = stat.value;
            ws.Cells[row, 2].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
            row++;
        }

        row++;
        ws.Cells[row, 1].Value = "THỐNG KÊ TÀI CHÍNH";
        StyleSectionHeader(ws.Cells[row, 1, row, 2]);
        row++;

        var financialStats = new (string label, object value)[]
        {
            ("Tổng doanh thu", $"{data.TotalRevenue:N0} VNĐ"),
            ("Doanh thu TB/ngày", $"{data.AverageDailyRevenue:N0} VNĐ"),
            ("Giá/ngày", $"{data.PricePerDay:N0} VNĐ"),
            ("Tổng ngày lưu trữ", data.TotalStorageDays)
        };

        foreach (var stat in financialStats)
        {
            ws.Cells[row, 1].Value = stat.label;
            ws.Cells[row, 2].Value = stat.value;
            ws.Cells[row, 2].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
            row++;
        }

        ws.Cells[ws.Dimension.Address].AutoFitColumns();
    }

    private void CreateDailyStatsSheet(ExcelWorksheet ws, List<DailyStatDto> data)
    {
        ws.Cells["A1"].Value = "CHI TIẾT THEO NGÀY";
        StyleHeader(ws.Cells["A1:E1"], 14, true);

        string[] headers = { "Ngày", "Tiếp nhận", "Bàn giao", "Doanh thu", "Doanh thu (VNĐ)" };
        for (int i = 0; i < headers.Length; i++)
        {
            ws.Cells[3, i + 1].Value = headers[i];
        }
        StyleTableHeader(ws.Cells[3, 1, 3, headers.Length]);

        int row = 4;
        foreach (var item in data.OrderByDescending(d => d.Date))
        {
            ws.Cells[row, 1].Value = item.Date.ToString("dd/MM/yyyy");
            ws.Cells[row, 2].Value = item.ReceivedCount;
            ws.Cells[row, 3].Value = item.HandedOverCount;
            ws.Cells[row, 4].Value = item.Revenue;
            ws.Cells[row, 4].Style.Numberformat.Format = "#,##0";
            ws.Cells[row, 5].Value = $"{item.Revenue:N0}";
            
            if (row % 2 == 0)
                ws.Cells[row, 1, row, 5].Style.Fill.SetBackground(Color.FromArgb(240, 240, 240));
            
            row++;
        }

        ws.Cells[row, 1].Value = "TỔNG CỘNG";
        ws.Cells[row, 1].Style.Font.Bold = true;
        ws.Cells[row, 2].Formula = $"=SUM(B4:B{row - 1})";
        ws.Cells[row, 3].Formula = $"=SUM(C4:C{row - 1})";
        ws.Cells[row, 4].Formula = $"=SUM(D4:D{row - 1})";
        ws.Cells[row, 4].Style.Numberformat.Format = "#,##0";
        ws.Cells[row, 1, row, 5].Style.Fill.SetBackground(Color.FromArgb(200, 220, 255));
        ws.Cells[row, 1, row, 5].Style.Font.Bold = true;

        ws.Cells[ws.Dimension.Address].AutoFitColumns();
    }

    private void CreateZoneStatsSheet(ExcelWorksheet ws, List<ZoneReportDto> data)
    {
        ws.Cells["A1"].Value = "THỐNG KÊ THEO KHU VỰC";
        StyleHeader(ws.Cells["A1:G1"], 14, true);

        string[] headers = { "Khu vực", "Tổng ngăn", "Đang dùng", "Còn trống", "Bảo trì", "Tỷ lệ sử dụng", "Trạng thái" };
        for (int i = 0; i < headers.Length; i++)
        {
            ws.Cells[3, i + 1].Value = headers[i];
        }
        StyleTableHeader(ws.Cells[3, 1, 3, headers.Length]);

        int row = 4;
        foreach (var zone in data.OrderBy(z => z.ZoneName))
        {
            ws.Cells[row, 1].Value = $"Khu {zone.ZoneName}";
            ws.Cells[row, 2].Value = zone.TotalSlots;
            ws.Cells[row, 3].Value = zone.OccupiedSlots;
            ws.Cells[row, 4].Value = zone.AvailableSlots;
            ws.Cells[row, 5].Value = zone.MaintenanceSlots;
            ws.Cells[row, 6].Value = zone.UsagePercentage / 100;
            ws.Cells[row, 6].Style.Numberformat.Format = "0.0%";
            ws.Cells[row, 7].Value = zone.UsagePercentage > 90 ? "⚠️ Gần đầy" : zone.UsagePercentage > 80 ? "⚠ Cao" : "✓ Bình thường";

            if (zone.UsagePercentage > 90)
                ws.Cells[row, 1, row, 7].Style.Fill.SetBackground(Color.FromArgb(255, 220, 220));
            else if (zone.UsagePercentage > 80)
                ws.Cells[row, 1, row, 7].Style.Fill.SetBackground(Color.FromArgb(255, 245, 220));

            row++;
        }

        ws.Cells[ws.Dimension.Address].AutoFitColumns();
    }

    private void CreateCausesSheet(ExcelWorksheet ws, List<CauseOfDeathStatDto> data)
    {
        ws.Cells["A1"].Value = "TOP NGUYÊN NHÂN TỬ VONG";
        StyleHeader(ws.Cells["A1:D1"], 14, true);

        string[] headers = { "STT", "Nguyên nhân", "Số lượng", "Tỷ lệ (%)" };
        for (int i = 0; i < headers.Length; i++)
        {
            ws.Cells[3, i + 1].Value = headers[i];
        }
        StyleTableHeader(ws.Cells[3, 1, 3, headers.Length]);

        int row = 4;
        int stt = 1;
        foreach (var cause in data)
        {
            ws.Cells[row, 1].Value = stt;
            ws.Cells[row, 2].Value = cause.CauseOfDeath;
            ws.Cells[row, 3].Value = cause.Count;
            ws.Cells[row, 4].Value = cause.Percentage;
            ws.Cells[row, 4].Style.Numberformat.Format = "0.0";

            if (row % 2 == 0)
                ws.Cells[row, 1, row, 4].Style.Fill.SetBackground(Color.FromArgb(240, 240, 240));

            row++;
            stt++;
        }

        ws.Cells[ws.Dimension.Address].AutoFitColumns();
    }

    #endregion

    #region Financial Report

    public byte[] GenerateFinancialReportExcel(FinancialReportDto data)
    {
        using var package = new ExcelPackage();
        var ws = package.Workbook.Worksheets.Add("Báo cáo tài chính");

        ws.Cells["A1"].Value = "BÁO CÁO TÀI CHÍNH";
        StyleHeader(ws.Cells["A1:I1"], 16, true);

        ws.Cells["A2"].Value = $"Từ {data.FromDate:dd/MM/yyyy} đến {data.ToDate:dd/MM/yyyy}";
        ws.Cells["A2:I2"].Merge = true;
        ws.Cells["A2"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

        int row = 4;
        ws.Cells[row, 1].Value = "Tổng doanh thu:";
        ws.Cells[row, 2].Value = $"{data.TotalRevenue:N0} VNĐ";
        ws.Cells[row, 2].Style.Font.Bold = true;
        ws.Cells[row, 2].Style.Font.Color.SetColor(Color.Green);
        
        ws.Cells[row, 4].Value = "Đã thanh toán:";
        ws.Cells[row, 5].Value = $"{data.PaidAmount:N0} VNĐ";
        
        ws.Cells[row, 7].Value = "Chưa thanh toán:";
        ws.Cells[row, 8].Value = $"{data.UnpaidAmount:N0} VNĐ";
        ws.Cells[row, 8].Style.Font.Color.SetColor(Color.Red);

        row += 2;
        ws.Cells[row, 1].Value = "CHI TIẾT TÀI CHÍNH";
        StyleSectionHeader(ws.Cells[row, 1, row, 9]);
        row++;

        string[] headers = { "ID", "Họ tên", "Vị trí", "Ngày tiếp nhận", "Ngày bàn giao", "Số ngày", "Giá/ngày", "Tổng tiền", "Trạng thái" };
        for (int i = 0; i < headers.Length; i++)
        {
            ws.Cells[row, i + 1].Value = headers[i];
        }
        StyleTableHeader(ws.Cells[row, 1, row, headers.Length]);
        row++;

        foreach (var detail in data.Details)
        {
            ws.Cells[row, 1].Value = detail.CorpseId;
            ws.Cells[row, 2].Value = detail.FullName;
            ws.Cells[row, 3].Value = detail.StorageLocation;
            ws.Cells[row, 4].Value = detail.ReceptionTime.ToString("dd/MM/yyyy");
            ws.Cells[row, 5].Value = detail.HandoverTime?.ToString("dd/MM/yyyy") ?? "-";
            ws.Cells[row, 6].Value = detail.DaysInStorage;
            ws.Cells[row, 7].Value = detail.PricePerDay;
            ws.Cells[row, 7].Style.Numberformat.Format = "#,##0";
            ws.Cells[row, 8].Value = detail.TotalCost;
            ws.Cells[row, 8].Style.Numberformat.Format = "#,##0";
            ws.Cells[row, 9].Value = detail.Status == "HandedOver" ? "Đã bàn giao" : "Đang lưu";

            if (detail.Status != "HandedOver")
                ws.Cells[row, 1, row, 9].Style.Fill.SetBackground(Color.FromArgb(255, 245, 220));

            row++;
        }

        ws.Cells[row, 1].Value = "TỔNG CỘNG";
        ws.Cells[row, 1, row, 7].Merge = true;
        ws.Cells[row, 1].Style.Font.Bold = true;
        ws.Cells[row, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
        ws.Cells[row, 8].Formula = $"=SUM(H{row - data.Details.Count}:H{row - 1})";
        ws.Cells[row, 8].Style.Numberformat.Format = "#,##0";
        ws.Cells[row, 8].Style.Font.Bold = true;
        ws.Cells[row, 1, row, 9].Style.Fill.SetBackground(Color.FromArgb(200, 220, 255));

        ws.Cells[ws.Dimension.Address].AutoFitColumns();

        return package.GetAsByteArray();
    }

    #endregion

    #region Storage Report

    public byte[] GenerateStorageReportExcel(StorageReportDto data)
    {
        using var package = new ExcelPackage();
        
        CreateStorageOverviewSheet(package.Workbook.Worksheets.Add("Tổng quan"), data);
        
        if (data.ZoneDetails.Any())
            CreateZoneDetailsSheet(package.Workbook.Worksheets.Add("Chi tiết theo khu"), data.ZoneDetails);
        
        if (data.UsageHistory.Any())
            CreateUsageHistorySheet(package.Workbook.Worksheets.Add("Lịch sử sử dụng"), data.UsageHistory);

        return package.GetAsByteArray();
    }

    private void CreateStorageOverviewSheet(ExcelWorksheet ws, StorageReportDto data)
    {
        ws.Cells["A1"].Value = "BÁO CÁO KHO LẠNH";
        StyleHeader(ws.Cells["A1:E1"], 16, true);

        ws.Cells["A2"].Value = $"Từ {data.FromDate:dd/MM/yyyy} đến {data.ToDate:dd/MM/yyyy}";

        int row = 4;
        ws.Cells[row, 1].Value = "TỔNG QUAN";
        StyleSectionHeader(ws.Cells[row, 1, row, 2]);
        row++;

        var stats = new (string label, object value)[]
        {
            ("Tổng số ngăn", data.TotalSlots),
            ("Đang sử dụng", data.OccupiedSlots),
            ("Còn trống", data.AvailableSlots),
            ("Bảo trì", data.MaintenanceSlots),
            ("Chờ vệ sinh", data.PendingCleaningSlots),
            ("Tỷ lệ lấp đầy", $"{data.UsagePercentage:F1}%")
        };

        foreach (var stat in stats)
        {
            ws.Cells[row, 1].Value = stat.label;
            ws.Cells[row, 2].Value = stat.value;
            ws.Cells[row, 2].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
            row++;
        }

        if (data.Warnings.Any())
        {
            row += 2;
            ws.Cells[row, 1].Value = "⚠️ CẢNH BÁO";
            StyleSectionHeader(ws.Cells[row, 1, row, 3]);
            ws.Cells[row, 1, row, 3].Style.Fill.SetBackground(Color.FromArgb(255, 200, 200));
            row++;

            foreach (var warning in data.Warnings)
            {
                ws.Cells[row, 1].Value = warning.Zone;
                ws.Cells[row, 2].Value = $"{warning.UsagePercentage:F1}%";
                ws.Cells[row, 3].Value = warning.Message;
                ws.Cells[row, 1, row, 3].Style.Fill.SetBackground(
                    warning.WarningLevel == "High" ? Color.FromArgb(255, 220, 220) : Color.FromArgb(255, 245, 220)
                );
                row++;
            }
        }

        ws.Cells[ws.Dimension.Address].AutoFitColumns();
    }

    private void CreateZoneDetailsSheet(ExcelWorksheet ws, List<ZoneStorageDetailDto> zones)
    {
        ws.Cells["A1"].Value = "CHI TIẾT THEO KHU VỰC";
        StyleHeader(ws.Cells["A1:F1"], 14, true);

        int row = 3;
        foreach (var zone in zones.OrderBy(z => z.Zone))
        {
            ws.Cells[row, 1].Value = $"KHU {zone.Zone}";
            StyleSectionHeader(ws.Cells[row, 1, row, 6]);
            row++;

            string[] headers = { "Vị trí", "Trạng thái", "Thi thể", "Ngày tiếp nhận", "Số ngày lưu", "Ghi chú" };
            for (int i = 0; i < headers.Length; i++)
            {
                ws.Cells[row, i + 1].Value = headers[i];
            }
            StyleTableHeader(ws.Cells[row, 1, row, headers.Length]);
            row++;

            foreach (var slot in zone.Slots.OrderBy(s => s.LocationCode))
            {
                ws.Cells[row, 1].Value = slot.LocationCode;
                ws.Cells[row, 2].Value = GetStateDisplay(slot.State);
                ws.Cells[row, 3].Value = slot.CorpseName ?? "-";
                ws.Cells[row, 4].Value = slot.OccupiedSince?.ToString("dd/MM/yyyy") ?? "-";
                ws.Cells[row, 5].Value = slot.DaysOccupied?.ToString() ?? "-";

                if (slot.State == "Occupied")
                    ws.Cells[row, 1, row, 6].Style.Fill.SetBackground(Color.FromArgb(255, 245, 220));
                else if (slot.State == "Available")
                    ws.Cells[row, 1, row, 6].Style.Fill.SetBackground(Color.FromArgb(220, 255, 220));

                row++;
            }

            row++;
        }

        ws.Cells[ws.Dimension.Address].AutoFitColumns();
    }

    private void CreateUsageHistorySheet(ExcelWorksheet ws, List<StorageUsageHistoryDto> history)
    {
        ws.Cells["A1"].Value = "LỊCH SỬ SỬ DỤNG KHO LẠNH";
        StyleHeader(ws.Cells["A1:D1"], 14, true);

        string[] headers = { "Ngày", "Đang dùng", "Còn trống", "Tỷ lệ (%)" };
        for (int i = 0; i < headers.Length; i++)
        {
            ws.Cells[3, i + 1].Value = headers[i];
        }
        StyleTableHeader(ws.Cells[3, 1, 3, headers.Length]);

        int row = 4;
        foreach (var item in history.OrderByDescending(h => h.Date))
        {
            ws.Cells[row, 1].Value = item.Date.ToString("dd/MM/yyyy");
            ws.Cells[row, 2].Value = item.OccupiedCount;
            ws.Cells[row, 3].Value = item.AvailableCount;
            ws.Cells[row, 4].Value = item.UsagePercentage;
            ws.Cells[row, 4].Style.Numberformat.Format = "0.0";

            if (item.UsagePercentage > 90)
                ws.Cells[row, 1, row, 4].Style.Fill.SetBackground(Color.FromArgb(255, 220, 220));
            else if (row % 2 == 0)
                ws.Cells[row, 1, row, 4].Style.Fill.SetBackground(Color.FromArgb(240, 240, 240));

            row++;
        }

        ws.Cells[ws.Dimension.Address].AutoFitColumns();
    }

    #endregion

    #region Overdue Report

    public byte[] GenerateOverdueReportExcel(OverdueReportDto data)
    {
        using var package = new ExcelPackage();
        var ws = package.Workbook.Worksheets.Add("Báo cáo quá hạn");

        ws.Cells["A1"].Value = "BÁO CÁO QUÁ HẠN";
        StyleHeader(ws.Cells["A1:H1"], 16, true);
        ws.Cells["A1:H1"].Style.Fill.SetBackground(Color.FromArgb(255, 220, 220));

        ws.Cells["A2"].Value = $"Ngày báo cáo: {data.ReportDate:dd/MM/yyyy HH:mm}";

        int row = 4;
        ws.Cells[row, 1].Value = "Tổng số quá hạn:";
        ws.Cells[row, 2].Value = data.TotalOverdueCount;
        ws.Cells[row, 2].Style.Font.Bold = true;

        ws.Cells[row, 4].Value = "Nghiêm trọng:";
        ws.Cells[row, 5].Value = data.CriticalCount;
        ws.Cells[row, 5].Style.Font.Color.SetColor(Color.Red);
        ws.Cells[row, 5].Style.Font.Bold = true;

        ws.Cells[row, 7].Value = "Cảnh báo:";
        ws.Cells[row, 8].Value = data.WarningCount;
        ws.Cells[row, 8].Style.Font.Color.SetColor(Color.Orange);
        ws.Cells[row, 8].Style.Font.Bold = true;

        row += 2;
        ws.Cells[row, 1].Value = "DANH SÁCH CHI TIẾT";
        StyleSectionHeader(ws.Cells[row, 1, row, 8]);
        row++;

        string[] headers = { "Họ tên", "CMND/CCCD", "Vị trí", "Ngày tiếp nhận", "Số ngày lưu", "Mức độ", "Liên hệ", "Số điện thoại" };
        for (int i = 0; i < headers.Length; i++)
        {
            ws.Cells[row, i + 1].Value = headers[i];
        }
        StyleTableHeader(ws.Cells[row, 1, row, headers.Length]);
        row++;

        foreach (var corpse in data.OverdueCorpses.OrderByDescending(c => c.DaysInStorage))
        {
            ws.Cells[row, 1].Value = corpse.FullName;
            ws.Cells[row, 2].Value = corpse.IdentityNumber;
            ws.Cells[row, 3].Value = corpse.StorageLocation;
            ws.Cells[row, 4].Value = corpse.ReceptionTime.ToString("dd/MM/yyyy");
            ws.Cells[row, 5].Value = corpse.DaysInStorage;
            ws.Cells[row, 6].Value = corpse.SeverityLevel == "Critical" ? "🔴 Nghiêm trọng" : "⚠️ Cảnh báo";
            ws.Cells[row, 7].Value = corpse.FamilyContactName ?? "-";
            ws.Cells[row, 8].Value = corpse.FamilyContactPhone ?? "-";

            if (corpse.SeverityLevel == "Critical")
                ws.Cells[row, 1, row, 8].Style.Fill.SetBackground(Color.FromArgb(255, 220, 220));
            else
                ws.Cells[row, 1, row, 8].Style.Fill.SetBackground(Color.FromArgb(255, 245, 220));

            row++;
        }

        ws.Cells[ws.Dimension.Address].AutoFitColumns();

        return package.GetAsByteArray();
    }

    #endregion

    #region Helper Methods

    private void StyleHeader(ExcelRange range, int fontSize, bool bold)
    {
        range.Merge = true;
        range.Style.Font.Size = fontSize;
        range.Style.Font.Bold = bold;
        range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
        range.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
        range.Style.Fill.SetBackground(Color.FromArgb(79, 70, 229));
        range.Style.Font.Color.SetColor(Color.White);
    }

    private void StyleSectionHeader(ExcelRange range)
    {
        range.Merge = true;
        range.Style.Font.Bold = true;
        range.Style.Font.Size = 12;
        range.Style.Fill.SetBackground(Color.FromArgb(220, 220, 220));
        range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
    }

    private void StyleTableHeader(ExcelRange range)
    {
        range.Style.Font.Bold = true;
        range.Style.Fill.SetBackground(Color.FromArgb(200, 220, 255));
        range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
        range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
    }

    private string GetStateDisplay(string state)
    {
        return state switch
        {
            "Available" => "✓ Trống",
            "Occupied" => "● Đang dùng",
            "Maintenance" => "⚙ Bảo trì",
            "PendingCleaning" => "🧹 Chờ vệ sinh",
            _ => state
        };
    }

    #endregion
}
