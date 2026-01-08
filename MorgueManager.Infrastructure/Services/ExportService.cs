using Microsoft.EntityFrameworkCore;
using MiniExcelLibs;
using MorgueManager.Core.Common;
using MorgueManager.Core.DTOs;
using MorgueManager.Core.Enums;
using MorgueManager.Core.Interfaces.Services;
using MorgueManager.Infrastructure.Data;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace MorgueManager.Infrastructure.Services
{
    public class ExportService : IExportService
    {
        private readonly MorgueDbContext _context;
        private readonly IActivityLogService _activityLogService;
        private readonly ICacheService _cacheService;

        // Font hỗ trợ tiếng Việt Unicode
        private const string VietnameseFont = "Times New Roman";
        
        // Cache keys
        private const string CACHE_KEY_REPORT_SUMMARY = "ReportSummary_{0}_{1}";
        private const string CACHE_KEY_STORAGE_STATS = "StorageStats";
        private const string CACHE_PATTERN_REPORTS = "ReportSummary_";

        public ExportService(
            MorgueDbContext context, 
            IActivityLogService activityLogService,
            ICacheService cacheService)
        {
            _context = context;
            _activityLogService = activityLogService;
            _cacheService = cacheService;
            QuestPDF.Settings.License = LicenseType.Community;
        }

        #region Corpse Export

        public async Task<ServiceResult<byte[]>> ExportCorpseListToExcelAsync(CorpseFilterRequest? filter = null)
        {
            try
            {
                var query = _context.Corpses
                    .Include(c => c.Storage)
                    .AsNoTracking()
                    .AsQueryable();

                // Apply filters
                if (filter != null)
                {
                    if (!string.IsNullOrEmpty(filter.Keyword))
                    {
                        query = query.Where(c => c.FullName.Contains(filter.Keyword) ||
                                                  (c.IdentityNumber != null && c.IdentityNumber.Contains(filter.Keyword)));
                    }
                    if (filter.Status.HasValue)
                        query = query.Where(c => c.Status == filter.Status);
                    if (filter.Zone.HasValue)
                        query = query.Where(c => c.Storage != null && c.Storage.Zone == filter.Zone);
                    if (filter.FromDate.HasValue)
                        query = query.Where(c => c.ReceptionTime >= filter.FromDate.Value);
                    if (filter.ToDate.HasValue)
                        query = query.Where(c => c.ReceptionTime <= filter.ToDate.Value.AddDays(1));
                }

                var data = await query
                    .OrderByDescending(c => c.ReceptionTime)
                    .Select(c => new
                    {
                        MaHoSo = c.Id,
                        HoTen = c.FullName,
                        GioiTinh = c.Gender == Gender.Male ? "Nam" : (c.Gender == Gender.Female ? "Nữ" : "Chưa rõ"),
                        Tuoi = c.Age,
                        CCCD = c.IdentityNumber ?? "",
                        ViTriLuuTru = c.Storage != null ? c.Storage.LocationCode : "",
                        TrangThai = c.Status == CorpseStatus.Received ? "Mới tiếp nhận" :
                                    (c.Status == CorpseStatus.InStorage ? "Đang lưu kho" : "Đã bàn giao"),
                        NgayTiepNhan = c.ReceptionTime.ToString("dd/MM/yyyy HH:mm"),
                        NgayTuVong = c.DeathTime.HasValue ? c.DeathTime.Value.ToString("dd/MM/yyyy HH:mm") : "",
                        NguyenNhanTuVong = c.CauseOfDeath ?? "",
                        ThanNhan = c.RelativeName ?? "",
                        SoDienThoai = c.RelativePhone ?? ""
                    })
                    .ToListAsync();

                using var stream = new MemoryStream();
                await stream.SaveAsAsync(data);

                await _activityLogService.LogActivityAsync(new CreateActivityLogRequest
                {
                    ActionType = "Export",
                    Description = $"Xuất danh sách thi thể ({data.Count} hồ sơ)",
                    EntityType = "Corpse"
                });

                return ServiceResult<byte[]>.Ok(stream.ToArray());
            }
            catch (Exception ex)
            {
                return ServiceResult<byte[]>.Fail($"Lỗi xuất Excel: {ex.Message}");
            }
        }

        #endregion

        #region Statistics Report

        public async Task<ServiceResult<byte[]>> ExportStatisticsReportAsync(DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                var summary = await GetReportSummaryInternalAsync(fromDate, toDate);

                var document = Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4);
                        page.Margin(1.5f, Unit.Centimetre);
                        page.PageColor(Colors.White);
                        page.DefaultTextStyle(x => x.FontFamily(VietnameseFont).FontSize(10));

                        // Header
                        page.Header().Column(col =>
                        {
                            col.Item().Row(row =>
                            {
                                row.RelativeItem().Column(c =>
                                {
                                    c.Item().Text("HỆ THỐNG QUẢN LÝ NHÀ XÁC").Bold().FontSize(12);
                                    c.Item().Text("MORGUE MANAGER").FontSize(9).FontColor(Colors.Grey.Medium);
                                });
                                row.ConstantItem(150).AlignRight().Text($"Ngày in: {DateTime.Now:dd/MM/yyyy}").FontSize(9);
                            });
                            col.Item().PaddingTop(10).Text("BÁO CÁO THỐNG KÊ TỔNG HỢP").Bold().FontSize(16).FontColor(Colors.Blue.Darken2).AlignCenter();
                            col.Item().Text($"Từ {summary.FromDate:dd/MM/yyyy} đến {summary.ToDate:dd/MM/yyyy}").FontSize(11).AlignCenter();
                            col.Item().PaddingTop(5).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                        });

                        // Content
                        page.Content().PaddingTop(15).Column(col =>
                        {
                            // Section 1: Tổng quan thi thể
                            col.Item().Text("I. THỐNG KÊ THI THỂ").Bold().FontSize(12).FontColor(Colors.Blue.Darken2);
                            col.Item().PaddingTop(8).Row(row =>
                            {
                                row.RelativeItem().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(10).Column(c =>
                                {
                                    c.Item().Text("Tiếp nhận").FontSize(9).FontColor(Colors.Grey.Darken1);
                                    c.Item().Text(summary.TotalReceived.ToString()).Bold().FontSize(20).FontColor(Colors.Blue.Medium);
                                });
                                row.ConstantItem(10);
                                row.RelativeItem().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(10).Column(c =>
                                {
                                    c.Item().Text("Đang lưu kho").FontSize(9).FontColor(Colors.Grey.Darken1);
                                    c.Item().Text(summary.TotalInStorage.ToString()).Bold().FontSize(20).FontColor(Colors.Orange.Medium);
                                });
                                row.ConstantItem(10);
                                row.RelativeItem().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(10).Column(c =>
                                {
                                    c.Item().Text("Đã bàn giao").FontSize(9).FontColor(Colors.Grey.Darken1);
                                    c.Item().Text(summary.TotalHandedOver.ToString()).Bold().FontSize(20).FontColor(Colors.Green.Medium);
                                });
                                row.ConstantItem(10);
                                row.RelativeItem().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(10).Column(c =>
                                {
                                    c.Item().Text("Quá hạn").FontSize(9).FontColor(Colors.Grey.Darken1);
                                    c.Item().Text(summary.TotalOverdue.ToString()).Bold().FontSize(20).FontColor(Colors.Red.Medium);
                                });
                            });

                            // Section 2: Công suất kho lạnh
                            col.Item().PaddingTop(20).Text("II. CÔNG SUẤT KHO LẠNH").Bold().FontSize(12).FontColor(Colors.Blue.Darken2);
                            col.Item().PaddingTop(8).Border(1).BorderColor(Colors.Grey.Lighten2).Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn(2);
                                    columns.RelativeColumn(1);
                                    columns.RelativeColumn(1);
                                    columns.RelativeColumn(1);
                                    columns.RelativeColumn(1);
                                });

                                table.Header(header =>
                                {
                                    header.Cell().Background(Colors.Grey.Lighten3).Padding(6).Text("Khu vực").Bold().FontSize(9);
                                    header.Cell().Background(Colors.Grey.Lighten3).Padding(6).Text("Tổng").Bold().FontSize(9);
                                    header.Cell().Background(Colors.Grey.Lighten3).Padding(6).Text("Đang dùng").Bold().FontSize(9);
                                    header.Cell().Background(Colors.Grey.Lighten3).Padding(6).Text("Trống").Bold().FontSize(9);
                                    header.Cell().Background(Colors.Grey.Lighten3).Padding(6).Text("Tỷ lệ").Bold().FontSize(9);
                                });

                                foreach (var zone in summary.ZoneStats)
                                {
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(zone.ZoneName);
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(zone.TotalSlots.ToString());
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(zone.OccupiedSlots.ToString());
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(zone.AvailableSlots.ToString());
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text($"{zone.UsagePercentage}%");
                                }

                                // Total row
                                table.Cell().Background(Colors.Grey.Lighten4).Padding(5).Text("TỔNG CỘNG").Bold();
                                table.Cell().Background(Colors.Grey.Lighten4).Padding(5).Text(summary.TotalStorageSlots.ToString()).Bold();
                                table.Cell().Background(Colors.Grey.Lighten4).Padding(5).Text(summary.OccupiedSlots.ToString()).Bold();
                                table.Cell().Background(Colors.Grey.Lighten4).Padding(5).Text(summary.AvailableSlots.ToString()).Bold();
                                table.Cell().Background(Colors.Grey.Lighten4).Padding(5).Text($"{summary.UsagePercentage}%").Bold();
                            });

                            // Section 3: Thống kê theo ngày
                            col.Item().PaddingTop(20).Text("III. CHI TIẾT THEO NGÀY").Bold().FontSize(12).FontColor(Colors.Blue.Darken2);
                            col.Item().PaddingTop(8).Border(1).BorderColor(Colors.Grey.Lighten2).Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn(2);
                                    columns.RelativeColumn(1);
                                    columns.RelativeColumn(1);
                                    columns.RelativeColumn(2);
                                });

                                table.Header(header =>
                                {
                                    header.Cell().Background(Colors.Grey.Lighten3).Padding(6).Text("Ngày").Bold().FontSize(9);
                                    header.Cell().Background(Colors.Grey.Lighten3).Padding(6).Text("Tiếp nhận").Bold().FontSize(9);
                                    header.Cell().Background(Colors.Grey.Lighten3).Padding(6).Text("Bàn giao").Bold().FontSize(9);
                                    header.Cell().Background(Colors.Grey.Lighten3).Padding(6).Text("Doanh thu").Bold().FontSize(9);
                                });

                                foreach (var day in summary.DailyStats.Take(15))
                                {
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(day.DateDisplay).FontSize(9);
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(day.ReceivedCount.ToString()).FontSize(9);
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(day.HandedOverCount.ToString()).FontSize(9);
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).Text($"{day.Revenue:N0}đ").FontSize(9);
                                }
                            });

                            // Section 4: Top nguyên nhân tử vong
                            if (summary.TopCausesOfDeath.Any())
                            {
                                col.Item().PaddingTop(20).Text("IV. NGUYÊN NHÂN TỬ VONG PHỔ BIẾN").Bold().FontSize(12).FontColor(Colors.Blue.Darken2);
                                col.Item().PaddingTop(8).Border(1).BorderColor(Colors.Grey.Lighten2).Table(table =>
                                {
                                    table.ColumnsDefinition(columns =>
                                    {
                                        columns.ConstantColumn(30);
                                        columns.RelativeColumn(3);
                                        columns.RelativeColumn(1);
                                        columns.RelativeColumn(1);
                                    });

                                    table.Header(header =>
                                    {
                                        header.Cell().Background(Colors.Grey.Lighten3).Padding(6).Text("#").Bold().FontSize(9);
                                        header.Cell().Background(Colors.Grey.Lighten3).Padding(6).Text("Nguyên nhân").Bold().FontSize(9);
                                        header.Cell().Background(Colors.Grey.Lighten3).Padding(6).Text("Số ca").Bold().FontSize(9);
                                        header.Cell().Background(Colors.Grey.Lighten3).Padding(6).Text("Tỷ lệ").Bold().FontSize(9);
                                    });

                                    int rank = 1;
                                    foreach (var cause in summary.TopCausesOfDeath.Take(10))
                                    {
                                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(rank++.ToString()).FontSize(9);
                                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(cause.CauseOfDeath).FontSize(9);
                                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(cause.Count.ToString()).FontSize(9);
                                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).Text($"{cause.Percentage:F1}%").FontSize(9);
                                    }
                                });
                            }
                        });

                        // Footer
                        page.Footer().AlignCenter().Column(col =>
                        {
                            col.Item().LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                            col.Item().PaddingTop(5).Text(text =>
                            {
                                text.Span("MorgueManager © 2024 | ").FontSize(8).FontColor(Colors.Grey.Medium);
                                text.Span($"In lúc: {DateTime.Now:HH:mm dd/MM/yyyy}").FontSize(8).FontColor(Colors.Grey.Medium);
                            });
                        });
                    });
                });

                var pdfBytes = document.GeneratePdf();

                await _activityLogService.LogActivityAsync(new CreateActivityLogRequest
                {
                    ActionType = "Export",
                    Description = $"Xuất báo cáo thống kê từ {summary.FromDate:dd/MM/yyyy} đến {summary.ToDate:dd/MM/yyyy}",
                    EntityType = "Report"
                });

                return ServiceResult<byte[]>.Ok(pdfBytes);
            }
            catch (Exception ex)
            {
                return ServiceResult<byte[]>.Fail($"Lỗi xuất báo cáo: {ex.Message}");
            }
        }

        #endregion

        #region Financial Report

        public async Task<ServiceResult<byte[]>> ExportFinancialReportAsync(DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                var from = fromDate ?? DateTime.Now.AddMonths(-1);
                var to = toDate ?? DateTime.Now;

                var priceConfig = await _context.SystemConfigs.FirstOrDefaultAsync(x => x.Key == "PricePerDay");
                decimal pricePerDay = priceConfig != null && decimal.TryParse(priceConfig.Value, out decimal p) ? p : 500000;

                var corpses = await _context.Corpses
                    .Include(c => c.Storage)
                    .AsNoTracking()
                    .Where(c => c.ReceptionTime >= from && c.ReceptionTime <= to.AddDays(1))
                    .OrderByDescending(c => c.ReceptionTime)
                    .ToListAsync();

                var details = corpses.Select(c =>
                {
                    var endDate = c.HandoverTime ?? DateTime.Now;
                    var days = Math.Max(1, (int)(endDate - c.ReceptionTime).TotalDays);
                    return new FinancialDetailDto
                    {
                        CorpseId = c.Id,
                        FullName = c.FullName,
                        StorageLocation = c.Storage?.LocationCode ?? "N/A",
                        ReceptionTime = c.ReceptionTime,
                        HandoverTime = c.HandoverTime,
                        DaysInStorage = days,
                        PricePerDay = pricePerDay,
                        TotalCost = days * pricePerDay,
                        Status = c.Status == CorpseStatus.HandedOver ? "Đã bàn giao" : "Đang lưu kho"
                    };
                }).ToList();

                var totalRevenue = details.Sum(d => d.TotalCost);
                var totalDays = (to - from).Days + 1;

                var document = Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4);
                        page.Margin(1.5f, Unit.Centimetre);
                        page.PageColor(Colors.White);
                        page.DefaultTextStyle(x => x.FontFamily(VietnameseFont).FontSize(10));

                        page.Header().Column(col =>
                        {
                            col.Item().Text("BÁO CÁO TÀI CHÍNH").Bold().FontSize(16).FontColor(Colors.Green.Darken2).AlignCenter();
                            col.Item().Text($"Từ {from:dd/MM/yyyy} đến {to:dd/MM/yyyy}").FontSize(11).AlignCenter();
                            col.Item().PaddingTop(5).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                        });

                        page.Content().PaddingTop(15).Column(col =>
                        {
                            // Summary
                            col.Item().Text("I. TỔNG QUAN").Bold().FontSize(12).FontColor(Colors.Green.Darken2);
                            col.Item().PaddingTop(8).Row(row =>
                            {
                                row.RelativeItem().Border(1).BorderColor(Colors.Green.Lighten2).Background(Colors.Green.Lighten5).Padding(12).Column(c =>
                                {
                                    c.Item().Text("TỔNG DOANH THU").FontSize(9).FontColor(Colors.Grey.Darken1);
                                    c.Item().Text($"{totalRevenue:N0} VNĐ").Bold().FontSize(18).FontColor(Colors.Green.Darken2);
                                });
                                row.ConstantItem(10);
                                row.RelativeItem().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(12).Column(c =>
                                {
                                    c.Item().Text("Số hồ sơ").FontSize(9).FontColor(Colors.Grey.Darken1);
                                    c.Item().Text(details.Count.ToString()).Bold().FontSize(18);
                                });
                                row.ConstantItem(10);
                                row.RelativeItem().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(12).Column(c =>
                                {
                                    c.Item().Text("Đơn giá/ngày").FontSize(9).FontColor(Colors.Grey.Darken1);
                                    c.Item().Text($"{pricePerDay:N0}đ").Bold().FontSize(18);
                                });
                            });

                            // Detail table
                            col.Item().PaddingTop(20).Text("II. CHI TIẾT TỪNG HỒ SƠ").Bold().FontSize(12).FontColor(Colors.Green.Darken2);
                            col.Item().PaddingTop(8).Border(1).BorderColor(Colors.Grey.Lighten2).Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.ConstantColumn(25);
                                    columns.RelativeColumn(2);
                                    columns.RelativeColumn(1);
                                    columns.RelativeColumn(1.5f);
                                    columns.RelativeColumn(1);
                                    columns.RelativeColumn(1.5f);
                                });

                                table.Header(header =>
                                {
                                    header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("#").Bold().FontSize(8);
                                    header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Họ tên").Bold().FontSize(8);
                                    header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Ngăn").Bold().FontSize(8);
                                    header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Tiếp nhận").Bold().FontSize(8);
                                    header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Số ngày").Bold().FontSize(8);
                                    header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Thành tiền").Bold().FontSize(8);
                                });

                                int index = 1;
                                foreach (var d in details.Take(30))
                                {
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(index++.ToString()).FontSize(8);
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(d.FullName).FontSize(8);
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(d.StorageLocation).FontSize(8);
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(d.ReceptionTime.ToString("dd/MM/yy")).FontSize(8);
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(d.DaysInStorage.ToString() + " ngày").FontSize(8);
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(d.TotalCost.ToString("N0") + "đ").FontSize(8);
                                }

                                // Total
                                table.Cell().ColumnSpan(5).Background(Colors.Green.Lighten4).Padding(6).Text("TỔNG CỘNG").Bold();
                                table.Cell().Background(Colors.Green.Lighten4).Padding(6).Text($"{totalRevenue:N0}đ").Bold();
                            });

                            if (details.Count > 30)
                            {
                                col.Item().PaddingTop(5).Text($"* Hiển thị 30/{details.Count} hồ sơ đầu tiên").FontSize(8).Italic().FontColor(Colors.Grey.Medium);
                            }
                        });

                        page.Footer().AlignCenter().Text($"MorgueManager © 2024 | In lúc: {DateTime.Now:HH:mm dd/MM/yyyy}").FontSize(8).FontColor(Colors.Grey.Medium);
                    });
                });

                var pdfBytes = document.GeneratePdf();

                await _activityLogService.LogActivityAsync(new CreateActivityLogRequest
                {
                    ActionType = "Export",
                    Description = $"Xuất báo cáo tài chính từ {from:dd/MM/yyyy} đến {to:dd/MM/yyyy}",
                    EntityType = "Financial"
                });

                return ServiceResult<byte[]>.Ok(pdfBytes);
            }
            catch (Exception ex)
            {
                return ServiceResult<byte[]>.Fail($"Lỗi xuất báo cáo tài chính: {ex.Message}");
            }
        }

        #endregion

        #region Storage Capacity Report

        public async Task<ServiceResult<byte[]>> ExportStorageCapacityReportAsync(DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                var summary = await GetReportSummaryInternalAsync(fromDate, toDate);

                var document = Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4);
                        page.Margin(1.5f, Unit.Centimetre);
                        page.PageColor(Colors.White);
                        page.DefaultTextStyle(x => x.FontFamily(VietnameseFont).FontSize(10));

                        page.Header().Column(col =>
                        {
                            col.Item().Text("BÁO CÁO CÔNG SUẤT KHO LẠNH").Bold().FontSize(16).FontColor(Colors.Blue.Darken2).AlignCenter();
                            col.Item().Text($"Ngày {DateTime.Now:dd/MM/yyyy}").FontSize(11).AlignCenter();
                            col.Item().PaddingTop(5).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                        });

                        page.Content().PaddingTop(15).Column(col =>
                        {
                            // Overview
                            col.Item().Text("I. TỔNG QUAN").Bold().FontSize(12).FontColor(Colors.Blue.Darken2);
                            col.Item().PaddingTop(10).Row(row =>
                            {
                                void AddStatBox(string label, string value, Color color)
                                {
                                    row.RelativeItem().Border(1).BorderColor(color).Padding(12).Column(c =>
                                    {
                                        c.Item().Text(label).FontSize(9).FontColor(Colors.Grey.Darken1);
                                        c.Item().Text(value).Bold().FontSize(22).FontColor(color);
                                    });
                                    row.ConstantItem(8);
                                }

                                AddStatBox("Tổng ngăn", summary.TotalStorageSlots.ToString(), Colors.Blue.Medium);
                                AddStatBox("Đang dùng", summary.OccupiedSlots.ToString(), Colors.Red.Medium);
                                AddStatBox("Trống", summary.AvailableSlots.ToString(), Colors.Green.Medium);
                                AddStatBox("Bảo trì", summary.MaintenanceSlots.ToString(), Colors.Orange.Medium);
                            });

                            // Usage percentage
                            col.Item().PaddingTop(15).Border(1).BorderColor(Colors.Grey.Lighten2).Padding(12).Column(c =>
                            {
                                c.Item().Text($"TỶ LỆ SỬ DỤNG: {summary.UsagePercentage}%").Bold().FontSize(14);
                                // Simple progress bar
                                c.Item().PaddingTop(8).Height(20).Row(r =>
                                {
                                    r.RelativeItem((float)summary.UsagePercentage).Background(Colors.Blue.Medium);
                                    r.RelativeItem((float)(100 - summary.UsagePercentage)).Background(Colors.Grey.Lighten3);
                                });
                            });

                            // Zone details
                            col.Item().PaddingTop(20).Text("II. CHI TIẾT THEO KHU VỰC").Bold().FontSize(12).FontColor(Colors.Blue.Darken2);
                            col.Item().PaddingTop(8).Border(1).BorderColor(Colors.Grey.Lighten2).Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn(2);
                                    columns.RelativeColumn(1);
                                    columns.RelativeColumn(1);
                                    columns.RelativeColumn(1);
                                    columns.RelativeColumn(1);
                                    columns.RelativeColumn(1);
                                });

                                table.Header(header =>
                                {
                                    header.Cell().Background(Colors.Blue.Lighten4).Padding(8).Text("Khu vực").Bold();
                                    header.Cell().Background(Colors.Blue.Lighten4).Padding(8).Text("Tổng").Bold();
                                    header.Cell().Background(Colors.Blue.Lighten4).Padding(8).Text("Đang dùng").Bold();
                                    header.Cell().Background(Colors.Blue.Lighten4).Padding(8).Text("Trống").Bold();
                                    header.Cell().Background(Colors.Blue.Lighten4).Padding(8).Text("Bảo trì").Bold();
                                    header.Cell().Background(Colors.Blue.Lighten4).Padding(8).Text("Tỷ lệ").Bold();
                                });

                                foreach (var zone in summary.ZoneStats)
                                {
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(6).Text(zone.ZoneName);
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(6).Text(zone.TotalSlots.ToString());
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(6).Text(zone.OccupiedSlots.ToString()).FontColor(Colors.Red.Medium);
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(6).Text(zone.AvailableSlots.ToString()).FontColor(Colors.Green.Medium);
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(6).Text(zone.MaintenanceSlots.ToString()).FontColor(Colors.Orange.Medium);
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(6).Text($"{zone.UsagePercentage}%");
                                }
                            });
                        });

                        page.Footer().AlignCenter().Text($"MorgueManager © 2024 | In lúc: {DateTime.Now:HH:mm dd/MM/yyyy}").FontSize(8).FontColor(Colors.Grey.Medium);
                    });
                });

                var pdfBytes = document.GeneratePdf();
                return ServiceResult<byte[]>.Ok(pdfBytes);
            }
            catch (Exception ex)
            {
                return ServiceResult<byte[]>.Fail($"Lỗi xuất báo cáo: {ex.Message}");
            }
        }

        #endregion

        #region Maintenance Report

        public async Task<ServiceResult<byte[]>> ExportMaintenanceReportAsync(DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                var from = fromDate ?? DateTime.Now.AddMonths(-3);
                var to = toDate ?? DateTime.Now;

                var maintenanceLogs = await _context.MaintenanceLogs
                    .Include(m => m.Storage)
                    .AsNoTracking()
                    .Where(m => m.StartDate >= from && m.StartDate <= to.AddDays(1))
                    .OrderByDescending(m => m.StartDate)
                    .Select(m => new MaintenanceReportDto
                    {
                        LogId = m.Id,
                        StorageCode = m.Storage.LocationCode,
                        Zone = m.Storage.Zone == StorageZone.A ? "A" : "B",
                        StartDate = m.StartDate,
                        EndDate = m.EndDate,
                        Reason = m.Reason,
                        PerformedBy = m.PerformedBy,
                        Note = m.Note ?? ""
                    })
                    .ToListAsync();

                using var stream = new MemoryStream();
                await stream.SaveAsAsync(maintenanceLogs.Select(m => new
                {
                    MaLog = m.LogId,
                    NganLanh = m.StorageCode,
                    KhuVuc = $"Khu {m.Zone}",
                    NgayBatDau = m.StartDate.ToString("dd/MM/yyyy HH:mm"),
                    NgayKetThuc = m.EndDate.HasValue ? m.EndDate.Value.ToString("dd/MM/yyyy HH:mm") : "Chua hoan tat",
                    LyDo = m.Reason,
                    NguoiThucHien = m.PerformedBy,
                    GhiChu = m.Note,
                    TrangThai = m.Status,
                    SoNgay = m.DurationDays
                }));

                await _activityLogService.LogActivityAsync(new CreateActivityLogRequest
                {
                    ActionType = "Export",
                    Description = $"Xuất báo cáo bảo trì ({maintenanceLogs.Count} bản ghi)",
                    EntityType = "Maintenance"
                });

                return ServiceResult<byte[]>.Ok(stream.ToArray());
            }
            catch (Exception ex)
            {
                return ServiceResult<byte[]>.Fail($"Lỗi xuất báo cáo bảo trì: {ex.Message}");
            }
        }

        #endregion

        #region Storage Map & List

        public async Task<ServiceResult<byte[]>> ExportStorageMapToPdfAsync()
        {
            try
            {
                var storages = await _context.Storages
                    .Include(s => s.Corpses.Where(c => c.Status == CorpseStatus.InStorage))
                    .AsNoTracking()
                    .OrderBy(s => s.LocationCode)
                    .ToListAsync();

                var document = Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4.Landscape());
                        page.Margin(1, Unit.Centimetre);
                        page.PageColor(Colors.White);
                        page.DefaultTextStyle(x => x.FontFamily(VietnameseFont).FontSize(9));

                        page.Header().Column(col =>
                        {
                            col.Item().Text("SƠ ĐỒ KHO LẠNH").Bold().FontSize(18).FontColor(Colors.Blue.Darken2).AlignCenter();
                            col.Item().Text($"Cập nhật: {DateTime.Now:HH:mm dd/MM/yyyy}").FontSize(10).AlignCenter();
                            col.Item().PaddingTop(5).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                        });

                        page.Content().PaddingTop(10).Column(col =>
                        {
                            var zoneA = storages.Where(s => s.Zone == StorageZone.A).ToList();
                            var zoneB = storages.Where(s => s.Zone == StorageZone.B).ToList();

                            void RenderZone(string zoneName, List<Core.Entities.Storage> zoneStorages)
                            {
                                col.Item().PaddingTop(10).Text($"KHU {zoneName}").Bold().FontSize(12);
                                col.Item().PaddingTop(5).Row(row =>
                                {
                                    foreach (var storage in zoneStorages)
                                    {
                                        var bgColor = storage.State switch
                                        {
                                            StorageState.Available => Colors.Green.Lighten2,
                                            StorageState.Occupied => Colors.Red.Lighten2,
                                            StorageState.Maintenance => Colors.Orange.Lighten2,
                                            StorageState.PendingCleaning => Colors.Purple.Lighten2,
                                            _ => Colors.Grey.Lighten2
                                        };

                                        var corpse = storage.Corpses.FirstOrDefault();
                                        var statusText = storage.State switch
                                        {
                                            StorageState.Available => "Trống",
                                            StorageState.Occupied => corpse?.FullName ?? "Có người",
                                            StorageState.Maintenance => "Bảo trì",
                                            StorageState.PendingCleaning => "Chờ VS",
                                            _ => ""
                                        };

                                        row.ConstantItem(70).Height(50).Border(1).BorderColor(Colors.Grey.Medium)
                                            .Background(bgColor).Padding(3).Column(c =>
                                            {
                                                c.Item().Text(storage.LocationCode).Bold().FontSize(10).AlignCenter();
                                                c.Item().Text(statusText.Length > 10 ? statusText.Substring(0, 10) + "..." : statusText).FontSize(7).AlignCenter();
                                            });
                                        row.ConstantItem(3);
                                    }
                                });
                            }

                            RenderZone("A", zoneA);
                            RenderZone("B", zoneB);

                            // Legend
                            col.Item().PaddingTop(20).Row(row =>
                            {
                                void AddLegend(string label, Color color)
                                {
                                    row.ConstantItem(15).Height(15).Background(color);
                                    row.ConstantItem(5);
                                    row.ConstantItem(80).Text(label).FontSize(9);
                                    row.ConstantItem(15);
                                }

                                AddLegend("Trống", Colors.Green.Lighten2);
                                AddLegend("Đang dùng", Colors.Red.Lighten2);
                                AddLegend("Bảo trì", Colors.Orange.Lighten2);
                                AddLegend("Chờ vệ sinh", Colors.Purple.Lighten2);
                            });
                        });

                        page.Footer().AlignCenter().Text($"MorgueManager © 2024").FontSize(8).FontColor(Colors.Grey.Medium);
                    });
                });

                var pdfBytes = document.GeneratePdf();
                return ServiceResult<byte[]>.Ok(pdfBytes);
            }
            catch (Exception ex)
            {
                return ServiceResult<byte[]>.Fail($"Lỗi xuất sơ đồ: {ex.Message}");
            }
        }

        public async Task<ServiceResult<byte[]>> ExportStorageListToExcelAsync()
        {
            try
            {
                var storages = await _context.Storages
                    .Include(s => s.Corpses.Where(c => c.Status == CorpseStatus.InStorage))
                    .AsNoTracking()
                    .OrderBy(s => s.LocationCode)
                    .ToListAsync();

                var data = storages.Select(s =>
                {
                    var corpse = s.Corpses.FirstOrDefault();
                    return new
                    {
                        MaNgan = s.LocationCode,
                        KhuVuc = s.Zone == StorageZone.A ? "Khu A" : "Khu B",
                        TrangThai = s.State switch
                        {
                            StorageState.Available => "Trống",
                            StorageState.Occupied => "Đang sử dụng",
                            StorageState.Maintenance => "Bảo trì",
                            StorageState.PendingCleaning => "Chờ vệ sinh",
                            _ => "Không xác định"
                        },
                        NguoiLuuTru = corpse?.FullName ?? "",
                        NgayTiepNhan = corpse?.ReceptionTime.ToString("dd/MM/yyyy") ?? "",
                        SoNgayLuu = corpse != null ? (int)(DateTime.Now - corpse.ReceptionTime).TotalDays : 0
                    };
                }).ToList();

                using var stream = new MemoryStream();
                await stream.SaveAsAsync(data);

                return ServiceResult<byte[]>.Ok(stream.ToArray());
            }
            catch (Exception ex)
            {
                return ServiceResult<byte[]>.Fail($"Lỗi xuất Excel: {ex.Message}");
            }
        }

        #endregion

        #region Activity Log Export

        public async Task<ServiceResult<byte[]>> ExportActivityLogToExcelAsync(ActivityLogFilterRequest? filter = null)
        {
            try
            {
                var query = _context.ActivityLogs.AsNoTracking().AsQueryable();

                if (filter != null)
                {
                    if (!string.IsNullOrEmpty(filter.ActionType))
                        query = query.Where(x => x.ActionType == filter.ActionType);
                    if (!string.IsNullOrEmpty(filter.EntityType))
                        query = query.Where(x => x.EntityType == filter.EntityType);
                    if (filter.FromDate.HasValue)
                        query = query.Where(x => x.ActionTime >= filter.FromDate.Value);
                    if (filter.ToDate.HasValue)
                        query = query.Where(x => x.ActionTime <= filter.ToDate.Value.AddDays(1));
                }

                var data = await query
                    .OrderByDescending(x => x.ActionTime)
                    .Select(x => new
                    {
                        ThoiGian = x.ActionTime.ToString("dd/MM/yyyy HH:mm:ss"),
                        LoaiHoatDong = x.ActionType,
                        MoTa = x.Description,
                        DoiTuong = x.EntityType,
                        MaDoiTuong = x.EntityId,
                        NguoiThucHien = x.UserName
                    })
                    .ToListAsync();

                using var stream = new MemoryStream();
                await stream.SaveAsAsync(data);

                return ServiceResult<byte[]>.Ok(stream.ToArray());
            }
            catch (Exception ex)
            {
                return ServiceResult<byte[]>.Fail($"Lỗi xuất Excel: {ex.Message}");
            }
        }

        #endregion

        #region Report Summary with Caching

        public async Task<ServiceResult<ReportSummaryDto>> GetReportSummaryAsync(DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                var from = fromDate ?? DateTime.Now.AddMonths(-1);
                var to = toDate ?? DateTime.Now;
                
                // Generate cache key
                var cacheKey = string.Format(CACHE_KEY_REPORT_SUMMARY, from.ToString("yyyyMMdd"), to.ToString("yyyyMMdd"));
                
                // Try get from cache
                var cachedSummary = _cacheService.Get<ReportSummaryDto>(cacheKey);
                if (cachedSummary != null)
                {
                    return ServiceResult<ReportSummaryDto>.Ok(cachedSummary);
                }
                
                // If not in cache, get from database
                var summary = await GetReportSummaryInternalAsync(fromDate, toDate);
                
                // Cache for 5 minutes
                _cacheService.Set(cacheKey, summary, TimeSpan.FromMinutes(5));
                
                return ServiceResult<ReportSummaryDto>.Ok(summary);
            }
            catch (Exception ex)
            {
                return ServiceResult<ReportSummaryDto>.Fail($"Lỗi lấy dữ liệu báo cáo: {ex.Message}");
            }
        }

        private async Task<ReportSummaryDto> GetReportSummaryInternalAsync(DateTime? fromDate, DateTime? toDate)
        {
            var from = fromDate ?? DateTime.Now.AddMonths(-1);
            var to = toDate ?? DateTime.Now;

            var summary = new ReportSummaryDto
            {
                FromDate = from,
                ToDate = to
            };

            // Price config - cache this
            var priceConfig = await _context.SystemConfigs
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Key == "PricePerDay");
            summary.PricePerDay = priceConfig != null && decimal.TryParse(priceConfig.Value, out decimal p) ? p : 500000;

            var warningConfig = await _context.SystemConfigs
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Key == "WarningThreshold");
            int warningDays = warningConfig != null && int.TryParse(warningConfig.Value, out int w) ? w : 30;

            // ✅ OPTIMIZATION: Single query với projection
            var corpseStats = await _context.Corpses
                .AsNoTracking()
                .Where(c => c.ReceptionTime >= from && c.ReceptionTime <= to.AddDays(1))
                .Select(c => new
                {
                    c.Status,
                    c.ReceptionTime,
                    c.HandoverTime,
                    c.CauseOfDeath,
                    IsOverdue = c.Status != CorpseStatus.HandedOver && 
                               c.ReceptionTime.AddDays(warningDays) <= DateTime.Now
                })
                .ToListAsync();

            summary.TotalReceived = corpseStats.Count;
            summary.TotalHandedOver = corpseStats.Count(c => c.Status == CorpseStatus.HandedOver);
            summary.TotalInStorage = corpseStats.Count(c => c.Status == CorpseStatus.InStorage);
            summary.TotalOverdue = corpseStats.Count(c => c.IsOverdue);

            // ✅ OPTIMIZATION: Cache storage stats
            var storageStats = _cacheService.Get<List<StorageStatCache>>(CACHE_KEY_STORAGE_STATS);
            if (storageStats == null)
            {
                storageStats = await _context.Storages
                    .AsNoTracking()
                    .Select(s => new StorageStatCache
                    {
                        Zone = s.Zone,
                        State = s.State
                    })
                    .ToListAsync();
                
                _cacheService.Set(CACHE_KEY_STORAGE_STATS, storageStats, TimeSpan.FromMinutes(10));
            }

            summary.TotalStorageSlots = storageStats.Count;
            summary.AvailableSlots = storageStats.Count(s => s.State == StorageState.Available);
            summary.OccupiedSlots = storageStats.Count(s => s.State == StorageState.Occupied);
            summary.MaintenanceSlots = storageStats.Count(s => s.State == StorageState.Maintenance);
            summary.PendingCleaningSlots = storageStats.Count(s => s.State == StorageState.PendingCleaning);

            // Zone stats
            summary.ZoneStats = storageStats
                .GroupBy(s => s.Zone)
                .Select(g => new ZoneReportDto
                {
                    ZoneName = $"Khu {g.Key}",
                    TotalSlots = g.Count(),
                    OccupiedSlots = g.Count(s => s.State == StorageState.Occupied),
                    AvailableSlots = g.Count(s => s.State == StorageState.Available),
                    MaintenanceSlots = g.Count(s => s.State == StorageState.Maintenance)
                })
                .OrderBy(z => z.ZoneName)
                .ToList();

            // ✅ OPTIMIZATION: Daily stats - in-memory calculation
            summary.DailyStats = new List<DailyStatDto>();
            for (var date = from.Date; date <= to.Date; date = date.AddDays(1))
            {
                var received = corpseStats.Count(c => c.ReceptionTime.Date == date);
                var handedOver = corpseStats.Count(c => c.HandoverTime?.Date == date);
                var dailyCorpses = corpseStats.Where(c => c.ReceptionTime.Date <= date &&
                                                       (c.HandoverTime == null || c.HandoverTime.Value.Date >= date));
                var revenue = dailyCorpses.Count() * summary.PricePerDay;

                summary.DailyStats.Add(new DailyStatDto
                {
                    Date = date,
                    ReceivedCount = received,
                    HandedOverCount = handedOver,
                    Revenue = revenue
                });
            }

            // Financial
            summary.TotalStorageDays = corpseStats.Sum(c =>
            {
                var end = c.HandoverTime ?? DateTime.Now;
                return Math.Max(1, (int)(end - c.ReceptionTime).TotalDays);
            });
            summary.TotalRevenue = summary.TotalStorageDays * summary.PricePerDay;
            var totalDays = (to - from).Days + 1;
            summary.AverageDailyRevenue = totalDays > 0 ? summary.TotalRevenue / totalDays : 0;

            // Top causes of death - only if needed
            var causeGroups = corpseStats
                .Where(c => !string.IsNullOrEmpty(c.CauseOfDeath))
                .GroupBy(c => c.CauseOfDeath)
                .Select(g => new { Cause = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(10)
                .ToList();

            var totalWithCause = causeGroups.Sum(x => x.Count);
            summary.TopCausesOfDeath = causeGroups.Select(x => new CauseOfDeathStatDto
            {
                CauseOfDeath = x.Cause ?? "Không xác định",
                Count = x.Count,
                Percentage = totalWithCause > 0 ? Math.Round((double)x.Count / totalWithCause * 100, 1) : 0
            }).ToList();

            // Maintenance stats
            summary.TotalMaintenanceCount = await _context.MaintenanceLogs
                .AsNoTracking()
                .CountAsync(m => m.StartDate >= from && m.StartDate <= to.AddDays(1));
            summary.CompletedMaintenanceCount = await _context.MaintenanceLogs
                .AsNoTracking()
                .CountAsync(m => m.StartDate >= from && m.StartDate <= to.AddDays(1) && m.EndDate != null);

            return summary;
        }

        #endregion
    }

    // Helper class for caching
    internal class StorageStatCache
    {
        public StorageZone Zone { get; set; }
        public StorageState State { get; set; }
    }
}
