using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using MorgueManager.Core.DTOs;

namespace MorgueManager.Infrastructure.Services.Export;

/// <summary>
/// Service để export báo cáo ra PDF sử dụng QuestPDF
/// </summary>
public class PdfReportGenerator
{
    public PdfReportGenerator()
    {
        // Set license (Community - Free)
        QuestPDF.Settings.License = LicenseType.Community;
    }

    #region Summary Report PDF

    public byte[] GenerateSummaryReportPdf(ReportSummaryDto data)
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(11).FontFamily("Segoe UI"));

                page.Header().Element(container => ComposeHeader(container, "BÁO CÁO TỔNG HỢP"));
                page.Content().Element(container => ComposeSummaryContent(container, data));
                page.Footer().Element(ComposeFooter);
            });
        });

        return document.GeneratePdf();
    }

    private void ComposeSummaryContent(IContainer container, ReportSummaryDto data)
    {
        container.Column(column =>
        {
            column.Spacing(15);

            // Thời gian báo cáo
            column.Item().Row(row =>
            {
                row.RelativeItem().Text($"Từ ngày: {data.FromDate:dd/MM/yyyy}").FontSize(12);
                row.RelativeItem().Text($"Đến ngày: {data.ToDate:dd/MM/yyyy}").FontSize(12);
            });

            // Thống kê tổng quan
            column.Item().Text("THỐNG KÊ TỔNG QUAN").Bold().FontSize(14).FontColor(Colors.Blue.Darken2);
            
            column.Item().Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn();
                    columns.RelativeColumn();
                });

                // Header
                table.Header(header =>
                {
                    header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Chỉ tiêu").Bold();
                    header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Số lượng").Bold();
                });

                // Rows
                table.Cell().Padding(5).Text("Tổng tiếp nhận");
                table.Cell().Padding(5).Text(data.TotalReceived.ToString()).AlignRight();

                table.Cell().Background(Colors.Grey.Lighten4).Padding(5).Text("Đang lưu kho");
                table.Cell().Background(Colors.Grey.Lighten4).Padding(5).Text(data.TotalInStorage.ToString()).AlignRight();

                table.Cell().Padding(5).Text("Đã bàn giao");
                table.Cell().Padding(5).Text(data.TotalHandedOver.ToString()).AlignRight();

                table.Cell().Background(Colors.Red.Lighten4).Padding(5).Text("Quá hạn").FontColor(Colors.Red.Darken1);
                table.Cell().Background(Colors.Red.Lighten4).Padding(5).Text(data.TotalOverdue.ToString()).AlignRight().FontColor(Colors.Red.Darken1);
            });

            // Thống kê kho lạnh
            column.Item().PaddingTop(15).Text("THỐNG KÊ KHO LẠNH").Bold().FontSize(14).FontColor(Colors.Blue.Darken2);
            
            column.Item().Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn();
                    columns.RelativeColumn();
                });

                table.Header(header =>
                {
                    header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Chỉ tiêu").Bold();
                    header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Số lượng").Bold();
                });

                table.Cell().Padding(5).Text("Tổng ngăn");
                table.Cell().Padding(5).Text(data.TotalStorageSlots.ToString()).AlignRight();

                table.Cell().Background(Colors.Grey.Lighten4).Padding(5).Text("Đang dùng");
                table.Cell().Background(Colors.Grey.Lighten4).Padding(5).Text(data.OccupiedSlots.ToString()).AlignRight();

                table.Cell().Padding(5).Text("Còn trống");
                table.Cell().Padding(5).Text(data.AvailableSlots.ToString()).AlignRight();

                table.Cell().Background(Colors.Grey.Lighten4).Padding(5).Text("Tỷ lệ lấp đầy");
                table.Cell().Background(Colors.Grey.Lighten4).Padding(5).Text($"{data.UsagePercentage}%").AlignRight();
            });

            // Thống kê tài chính
            column.Item().PaddingTop(15).Text("THỐNG KÊ TÀI CHÍNH").Bold().FontSize(14).FontColor(Colors.Blue.Darken2);
            
            column.Item().Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn();
                    columns.RelativeColumn();
                });

                table.Header(header =>
                {
                    header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Chỉ tiêu").Bold();
                    header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Giá trị").Bold();
                });

                table.Cell().Padding(5).Text("Tổng doanh thu");
                table.Cell().Padding(5).Text($"{data.TotalRevenue:N0} VNĐ").AlignRight();

                table.Cell().Background(Colors.Grey.Lighten4).Padding(5).Text("Doanh thu TB/ngày");
                table.Cell().Background(Colors.Grey.Lighten4).Padding(5).Text($"{data.AverageDailyRevenue:N0} VNĐ").AlignRight();

                table.Cell().Padding(5).Text("Giá/ngày");
                table.Cell().Padding(5).Text($"{data.PricePerDay:N0} VNĐ").AlignRight();

                table.Cell().Background(Colors.Grey.Lighten4).Padding(5).Text("Tổng ngày lưu trữ");
                table.Cell().Background(Colors.Grey.Lighten4).Padding(5).Text(data.TotalStorageDays.ToString()).AlignRight();
            });

            // Top nguyên nhân tử vong (nếu có)
            if (data.TopCausesOfDeath.Any())
            {
                column.Item().PaddingTop(15).Text("TOP NGUYÊN NHÂN TỬ VONG").Bold().FontSize(14).FontColor(Colors.Blue.Darken2);
                
                column.Item().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.ConstantColumn(30);
                        columns.RelativeColumn();
                        columns.ConstantColumn(60);
                        columns.ConstantColumn(60);
                    });

                    table.Header(header =>
                    {
                        header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("STT").Bold();
                        header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Nguyên nhân").Bold();
                        header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Số lượng").Bold();
                        header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Tỷ lệ").Bold();
                    });

                    var stt = 1;
                    foreach (var cause in data.TopCausesOfDeath.Take(10))
                    {
                        var isEven = stt % 2 == 0;
                        
                        table.Cell().Background(isEven ? Colors.Grey.Lighten4 : Colors.White).Padding(5).Text(stt.ToString()).AlignCenter();
                        table.Cell().Background(isEven ? Colors.Grey.Lighten4 : Colors.White).Padding(5).Text(cause.CauseOfDeath);
                        table.Cell().Background(isEven ? Colors.Grey.Lighten4 : Colors.White).Padding(5).Text(cause.Count.ToString()).AlignRight();
                        table.Cell().Background(isEven ? Colors.Grey.Lighten4 : Colors.White).Padding(5).Text($"{cause.Percentage}%").AlignRight();
                        
                        stt++;
                    }
                });
            }
        });
    }

    #endregion

    #region Financial Report PDF

    public byte[] GenerateFinancialReportPdf(FinancialReportDto data)
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape()); // Landscape cho bảng rộng
                page.Margin(2, Unit.Centimetre);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(10).FontFamily("Segoe UI"));

                page.Header().Element(container => ComposeHeader(container, "BÁO CÁO TÀI CHÍNH"));
                page.Content().Element(container => ComposeFinancialContent(container, data));
                page.Footer().Element(ComposeFooter);
            });
        });

        return document.GeneratePdf();
    }

    private void ComposeFinancialContent(IContainer container, FinancialReportDto data)
    {
        container.Column(column =>
        {
            column.Spacing(15);

            // Thời gian
            column.Item().Row(row =>
            {
                row.RelativeItem().Text($"Từ ngày: {data.FromDate:dd/MM/yyyy}").FontSize(11);
                row.RelativeItem().Text($"Đến ngày: {data.ToDate:dd/MM/yyyy}").FontSize(11);
            });

            // Tổng quan
            column.Item().Background(Colors.Blue.Lighten4).Padding(10).Row(row =>
            {
                row.RelativeItem().Column(col =>
                {
                    col.Item().Text("Tổng doanh thu").FontSize(10);
                    col.Item().Text($"{data.TotalRevenue:N0} VNĐ").Bold().FontSize(14).FontColor(Colors.Blue.Darken2);
                });
                
                row.RelativeItem().Column(col =>
                {
                    col.Item().Text("Đã thanh toán").FontSize(10);
                    col.Item().Text($"{data.PaidAmount:N0} VNĐ").Bold().FontSize(14).FontColor(Colors.Green.Darken1);
                });
                
                row.RelativeItem().Column(col =>
                {
                    col.Item().Text("Chưa thanh toán").FontSize(10);
                    col.Item().Text($"{data.UnpaidAmount:N0} VNĐ").Bold().FontSize(14).FontColor(Colors.Orange.Darken1);
                });
                
                row.RelativeItem().Column(col =>
                {
                    col.Item().Text("Trung bình/hồ sơ").FontSize(10);
                    col.Item().Text($"{data.AverageCostPerCase:N0} VNĐ").Bold().FontSize(14);
                });
            });

            // Chi tiết
            column.Item().PaddingTop(10).Text($"CHI TIẾT ({data.TotalCases} hồ sơ)").Bold().FontSize(12);

            column.Item().Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.ConstantColumn(30);
                    columns.RelativeColumn(2);
                    columns.RelativeColumn(1.5f);
                    columns.ConstantColumn(80);
                    columns.ConstantColumn(80);
                    columns.ConstantColumn(50);
                    columns.ConstantColumn(100);
                    columns.ConstantColumn(80);
                });

                table.Header(header =>
                {
                    header.Cell().Background(Colors.Grey.Darken1).Padding(5).Text("ID").Bold().FontColor(Colors.White);
                    header.Cell().Background(Colors.Grey.Darken1).Padding(5).Text("Họ tên").Bold().FontColor(Colors.White);
                    header.Cell().Background(Colors.Grey.Darken1).Padding(5).Text("Vị trí").Bold().FontColor(Colors.White);
                    header.Cell().Background(Colors.Grey.Darken1).Padding(5).Text("Ngày tiếp nhận").Bold().FontColor(Colors.White);
                    header.Cell().Background(Colors.Grey.Darken1).Padding(5).Text("Ngày bàn giao").Bold().FontColor(Colors.White);
                    header.Cell().Background(Colors.Grey.Darken1).Padding(5).Text("Số ngày").Bold().FontColor(Colors.White);
                    header.Cell().Background(Colors.Grey.Darken1).Padding(5).Text("Tổng tiền").Bold().FontColor(Colors.White);
                    header.Cell().Background(Colors.Grey.Darken1).Padding(5).Text("Trạng thái").Bold().FontColor(Colors.White);
                });

                var stt = 1;
                foreach (var detail in data.Details.Take(50)) // Giới hạn 50 rows cho mỗi trang
                {
                    var isEven = stt % 2 == 0;
                    var bg = isEven ? Colors.Grey.Lighten4 : Colors.White;

                    table.Cell().Background(bg).Padding(3).Text(detail.CorpseId.ToString()).AlignCenter();
                    table.Cell().Background(bg).Padding(3).Text(detail.FullName);
                    table.Cell().Background(bg).Padding(3).Text(detail.StorageLocation);
                    table.Cell().Background(bg).Padding(3).Text(detail.ReceptionTime.ToString("dd/MM/yyyy")).FontSize(9);
                    table.Cell().Background(bg).Padding(3).Text(detail.HandoverTime?.ToString("dd/MM/yyyy") ?? "-").FontSize(9);
                    table.Cell().Background(bg).Padding(3).Text(detail.DaysInStorage.ToString()).AlignRight();
                    table.Cell().Background(bg).Padding(3).Text($"{detail.TotalCost:N0}").AlignRight().FontSize(9);
                    table.Cell().Background(bg).Padding(3).Text(detail.Status).FontSize(9);

                    stt++;
                }
            });
        });
    }

    #endregion

    #region Storage Report PDF

    public byte[] GenerateStorageReportPdf(StorageReportDto data)
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(11).FontFamily("Segoe UI"));

                page.Header().Element(container => ComposeHeader(container, "BÁO CÁO KHO LẠNH"));
                page.Content().Element(container => ComposeStorageContent(container, data));
                page.Footer().Element(ComposeFooter);
            });
        });

        return document.GeneratePdf();
    }

    private void ComposeStorageContent(IContainer container, StorageReportDto data)
    {
        container.Column(column =>
        {
            column.Spacing(15);

            // Thời gian báo cáo
            column.Item().Row(row =>
            {
                row.RelativeItem().Text($"Từ ngày: {data.FromDate:dd/MM/yyyy}").FontSize(12);
                row.RelativeItem().Text($"Đến ngày: {data.ToDate:dd/MM/yyyy}").FontSize(12);
            });

            // Tổng quan
            column.Item().Text("TỔNG QUAN KHO LẠNH").Bold().FontSize(14).FontColor(Colors.Blue.Darken2);
            
            column.Item().Background(Colors.Blue.Lighten4).Padding(10).Row(row =>
            {
                row.RelativeItem().Column(col =>
                {
                    col.Item().Text("Tổng ngăn").FontSize(10);
                    col.Item().Text(data.TotalSlots.ToString()).Bold().FontSize(16);
                });
                row.RelativeItem().Column(col =>
                {
                    col.Item().Text("Đang dùng").FontSize(10).FontColor(Colors.Orange.Darken1);
                    col.Item().Text(data.OccupiedSlots.ToString()).Bold().FontSize(16).FontColor(Colors.Orange.Darken1);
                });
                row.RelativeItem().Column(col =>
                {
                    col.Item().Text("Còn trống").FontSize(10).FontColor(Colors.Green.Darken1);
                    col.Item().Text(data.AvailableSlots.ToString()).Bold().FontSize(16).FontColor(Colors.Green.Darken1);
                });
                row.RelativeItem().Column(col =>
                {
                    col.Item().Text("Bảo trì").FontSize(10).FontColor(Colors.Grey.Darken1);
                    col.Item().Text(data.MaintenanceSlots.ToString()).Bold().FontSize(16).FontColor(Colors.Grey.Darken1);
                });
                row.RelativeItem().Column(col =>
                {
                    col.Item().Text("Tỷ lệ lấp đầy").FontSize(10);
                    col.Item().Text($"{data.UsagePercentage:F1}%").Bold().FontSize(16);
                });
            });

            // Cảnh báo (nếu có)
            if (data.Warnings != null && data.Warnings.Any())
            {
                column.Item().PaddingTop(10).Background(Colors.Red.Lighten3).Padding(10).Column(col =>
                {
                    col.Item().Text("⚠️ CẢNH BÁO").Bold().FontSize(12).FontColor(Colors.Red.Darken2);
                    foreach (var warning in data.Warnings)
                    {
                        var warningColor = warning.WarningLevel == "High" ? Colors.Red.Darken1 : Colors.Orange.Darken1;
                        col.Item().PaddingTop(5).Text($"• [{warning.WarningLevel}] {warning.Message}")
                            .FontSize(10)
                            .FontColor(warningColor);
                    }
                });
            }

            // Thống kê theo khu vực
            column.Item().PaddingTop(15).Text("THỐNG KÊ THEO KHU VỰC").Bold().FontSize(14).FontColor(Colors.Blue.Darken2);

            if (data.ZoneDetails != null && data.ZoneDetails.Any())
            {
                column.Item().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(1);
                        columns.RelativeColumn(1);
                        columns.RelativeColumn(1);
                        columns.RelativeColumn(1);
                        columns.RelativeColumn(1);
                        columns.RelativeColumn(1.2f);
                    });

                    table.Header(header =>
                    {
                        header.Cell().Background(Colors.Grey.Darken1).Padding(5).Text("Khu vực").Bold().FontColor(Colors.White);
                        header.Cell().Background(Colors.Grey.Darken1).Padding(5).Text("Tổng ngăn").Bold().FontColor(Colors.White);
                        header.Cell().Background(Colors.Grey.Darken1).Padding(5).Text("Đang dùng").Bold().FontColor(Colors.White);
                        header.Cell().Background(Colors.Grey.Darken1).Padding(5).Text("Còn trống").Bold().FontColor(Colors.White);
                        header.Cell().Background(Colors.Grey.Darken1).Padding(5).Text("Bảo trì").Bold().FontColor(Colors.White);
                        header.Cell().Background(Colors.Grey.Darken1).Padding(5).Text("Tỷ lệ sử dụng").Bold().FontColor(Colors.White);
                    });

                    var zoneIndex = 0;
                    foreach (var zone in data.ZoneDetails.OrderBy(z => z.Zone))
                    {
                        var isEven = zoneIndex % 2 == 0;
                        var bg = isEven ? Colors.Grey.Lighten4 : Colors.White;

                        table.Cell().Background(bg).Padding(5).Text($"Khu {zone.Zone}").FontSize(10);
                        table.Cell().Background(bg).Padding(5).Text(zone.TotalSlots.ToString()).AlignCenter();
                        table.Cell().Background(bg).Padding(5).Text(zone.OccupiedSlots.ToString()).AlignCenter().FontColor(Colors.Orange.Darken1);
                        table.Cell().Background(bg).Padding(5).Text(zone.AvailableSlots.ToString()).AlignCenter().FontColor(Colors.Green.Darken1);
                        table.Cell().Background(bg).Padding(5).Text(zone.MaintenanceSlots.ToString()).AlignCenter().FontColor(Colors.Grey.Darken1);
                        table.Cell().Background(bg).Padding(5).Text($"{zone.UsagePercentage:F1}%").AlignCenter().Bold();

                        zoneIndex++;
                    }
                });

                // Chi tiết ngăn lưu trữ theo zone
                column.Item().PageBreak();
                column.Item().Text("CHI TIẾT NGĂN LƯU TRỮ THEO KHU VỰC").Bold().FontSize(14).FontColor(Colors.Blue.Darken2);

                foreach (var zone in data.ZoneDetails.OrderBy(z => z.Zone))
                {
                    column.Item().PaddingTop(15).Text($"Khu vực {zone.Zone}").Bold().FontSize(12).FontColor(Colors.Blue.Darken1);
                    column.Item().Text($"Sử dụng: {zone.OccupiedSlots}/{zone.TotalSlots} ngăn ({zone.UsagePercentage:F1}%)")
                        .FontSize(10)
                        .FontColor(Colors.Grey.Darken1);

                    if (zone.Slots != null && zone.Slots.Any())
                    {
                        // Lọc các ngăn đang sử dụng
                        var occupiedSlots = zone.Slots.Where(s => s.State == "Occupied").OrderBy(s => s.LocationCode).ToList();
                        
                        if (occupiedSlots.Any())
                        {
                            column.Item().PaddingTop(5).Text($"Ngăn đang sử dụng ({occupiedSlots.Count}):")
                                .FontSize(10)
                                .Bold();

                            column.Item().Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.ConstantColumn(80);
                                    columns.RelativeColumn(2);
                                    columns.ConstantColumn(80);
                                    columns.ConstantColumn(80);
                                });

                                table.Header(header =>
                                {
                                    header.Cell().Background(Colors.Grey.Lighten2).Padding(3).Text("Vị trí").Bold().FontSize(9);
                                    header.Cell().Background(Colors.Grey.Lighten2).Padding(3).Text("Thi thể").Bold().FontSize(9);
                                    header.Cell().Background(Colors.Grey.Lighten2).Padding(3).Text("Ngày tiếp nhận").Bold().FontSize(9);
                                    header.Cell().Background(Colors.Grey.Lighten2).Padding(3).Text("Số ngày lưu").Bold().FontSize(9);
                                });

                                var slotIndex = 0;
                                foreach (var slot in occupiedSlots.Take(20)) // Giới hạn 20 ngăn mỗi zone
                                {
                                    var isEven = slotIndex % 2 == 0;
                                    var bg = isEven ? Colors.Grey.Lighten4 : Colors.White;

                                    table.Cell().Background(bg).Padding(3).Text(slot.LocationCode ?? "N/A").FontSize(8);
                                    table.Cell().Background(bg).Padding(3).Text(slot.CorpseName ?? "N/A").FontSize(8);
                                    table.Cell().Background(bg).Padding(3).Text(slot.OccupiedSince?.ToString("dd/MM/yyyy") ?? "-").FontSize(8);
                                    table.Cell().Background(bg).Padding(3).Text(slot.DaysOccupied?.ToString() ?? "-").AlignCenter().FontSize(8);

                                    slotIndex++;
                                }

                                if (occupiedSlots.Count > 20)
                                {
                                    table.Cell().ColumnSpan(4).Padding(3).Text($"... và {occupiedSlots.Count - 20} ngăn khác")
                                        .FontSize(8)
                                        .Italic()
                                        .FontColor(Colors.Grey.Darken1);
                                }
                            });
                        }

                        // Hiển thị số ngăn trống và bảo trì
                        var availableCount = zone.Slots.Count(s => s.State == "Available");
                        var maintenanceCount = zone.Slots.Count(s => s.State == "Maintenance");

                        column.Item().PaddingTop(5).Row(row =>
                        {
                            if (availableCount > 0)
                            {
                                row.RelativeItem().Text($"✓ {availableCount} ngăn trống")
                                    .FontSize(9)
                                    .FontColor(Colors.Green.Darken1);
                            }
                            if (maintenanceCount > 0)
                            {
                                row.RelativeItem().Text($"⚠ {maintenanceCount} ngăn đang bảo trì")
                                    .FontSize(9)
                                    .FontColor(Colors.Orange.Darken1);
                            }
                        });
                    }
                }
            }
            else
            {
                column.Item().Text("Không có dữ liệu chi tiết theo khu vực").FontSize(10).Italic();
            }

            // Lịch sử sử dụng (nếu có)
            if (data.UsageHistory != null && data.UsageHistory.Any())
            {
                column.Item().PageBreak();
                column.Item().Text("LỊCH SỬ SỬ DỤNG KHO LẠNH").Bold().FontSize(14).FontColor(Colors.Blue.Darken2);

                column.Item().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.ConstantColumn(80);
                        columns.RelativeColumn();
                        columns.RelativeColumn();
                        columns.RelativeColumn();
                    });

                    table.Header(header =>
                    {
                        header.Cell().Background(Colors.Grey.Darken1).Padding(5).Text("Ngày").Bold().FontColor(Colors.White);
                        header.Cell().Background(Colors.Grey.Darken1).Padding(5).Text("Đang dùng").Bold().FontColor(Colors.White);
                        header.Cell().Background(Colors.Grey.Darken1).Padding(5).Text("Còn trống").Bold().FontColor(Colors.White);
                        header.Cell().Background(Colors.Grey.Darken1).Padding(5).Text("Tỷ lệ").Bold().FontColor(Colors.White);
                    });

                    var historyIndex = 0;
                    foreach (var history in data.UsageHistory.OrderByDescending(h => h.Date).Take(30))
                    {
                        var isEven = historyIndex % 2 == 0;
                        var bg = isEven ? Colors.Grey.Lighten4 : Colors.White;

                        table.Cell().Background(bg).Padding(3).Text(history.Date.ToString("dd/MM/yyyy")).FontSize(9);
                        table.Cell().Background(bg).Padding(3).Text(history.OccupiedCount.ToString()).AlignCenter();
                        table.Cell().Background(bg).Padding(3).Text(history.AvailableCount.ToString()).AlignCenter();
                        table.Cell().Background(bg).Padding(3).Text($"{history.UsagePercentage:F1}%").AlignCenter();

                        historyIndex++;
                    }
                });
            }
        });
    }

    #endregion

    #region Overdue Report PDF

    public byte[] GenerateOverdueReportPdf(OverdueReportDto data)
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(11).FontFamily("Segoe UI"));

                page.Header().Element(container => ComposeHeader(container, "BÁO CÁO QUÁ HẠN"));
                page.Content().Element(container => ComposeOverdueContent(container, data));
                page.Footer().Element(ComposeFooter);
            });
        });

        return document.GeneratePdf();
    }

    private void ComposeOverdueContent(IContainer container, OverdueReportDto data)
    {
        container.Column(column =>
        {
            column.Spacing(15);

            // Tổng quan
            column.Item().Background(Colors.Red.Lighten3).Padding(10).Row(row =>
            {
                row.RelativeItem().Column(col =>
                {
                    col.Item().Text("Tổng quá hạn").FontSize(10);
                    col.Item().Text(data.TotalOverdueCount.ToString()).Bold().FontSize(16);
                });
                row.RelativeItem().Column(col =>
                {
                    col.Item().Text("Nghiêm trọng").FontSize(10).FontColor(Colors.Red.Darken2);
                    col.Item().Text(data.CriticalCount.ToString()).Bold().FontSize(16).FontColor(Colors.Red.Darken2);
                });
                row.RelativeItem().Column(col =>
                {
                    col.Item().Text("Cảnh báo").FontSize(10).FontColor(Colors.Orange.Darken1);
                    col.Item().Text(data.WarningCount.ToString()).Bold().FontSize(16).FontColor(Colors.Orange.Darken1);
                });
            });

            // Danh sách
            column.Item().Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn(2);
                    columns.RelativeColumn(1);
                    columns.ConstantColumn(70);
                    columns.ConstantColumn(50);
                    columns.RelativeColumn(1.5f);
                });

                table.Header(header =>
                {
                    header.Cell().Background(Colors.Grey.Darken1).Padding(5).Text("Họ tên").Bold().FontColor(Colors.White);
                    header.Cell().Background(Colors.Grey.Darken1).Padding(5).Text("Vị trí").Bold().FontColor(Colors.White);
                    header.Cell().Background(Colors.Grey.Darken1).Padding(5).Text("Ngày nhận").Bold().FontColor(Colors.White);
                    header.Cell().Background(Colors.Grey.Darken1).Padding(5).Text("Số ngày").Bold().FontColor(Colors.White);
                    header.Cell().Background(Colors.Grey.Darken1).Padding(5).Text("Liên hệ").Bold().FontColor(Colors.White);
                });

                foreach (var corpse in data.OverdueCorpses)
                {
                    var bg = corpse.SeverityLevel == "Critical" ? Colors.Red.Lighten4 : Colors.Orange.Lighten4;

                    table.Cell().Background(bg).Padding(3).Text(corpse.FullName);
                    table.Cell().Background(bg).Padding(3).Text(corpse.StorageLocation);
                    table.Cell().Background(bg).Padding(3).Text(corpse.ReceptionTime.ToString("dd/MM/yyyy")).FontSize(9);
                    table.Cell().Background(bg).Padding(3).Text(corpse.DaysInStorage.ToString()).AlignRight().Bold();
                    table.Cell().Background(bg).Padding(3).Text(corpse.FamilyContactPhone ?? "N/A").FontSize(9);
                }
            });
        });
    }

    #endregion

    #region Common Layouts

    private void ComposeHeader(IContainer container, string title)
    {
        container.Row(row =>
        {
            row.RelativeItem().Column(column =>
            {
                column.Item().Text("HỆ THỐNG QUẢN LÝ NHÀ XÁC").FontSize(10).FontColor(Colors.Grey.Darken1);
                column.Item().Text(title).Bold().FontSize(18).FontColor(Colors.Blue.Darken2);
                column.Item().Text($"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}").FontSize(9).FontColor(Colors.Grey.Medium);
            });
            
            row.ConstantItem(100).Height(50).Placeholder(); // Logo placeholder
        });
    }

    private void ComposeFooter(IContainer container)
    {
        container.AlignCenter().Text(x =>
        {
            x.Span("Trang ");
            x.CurrentPageNumber();
            x.Span(" / ");
            x.TotalPages();
        });
    }

    #endregion
}
