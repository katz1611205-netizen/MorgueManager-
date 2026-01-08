using MorgueManager.Core.DTOs;
using MorgueManager.Core.Interfaces.Services;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace MorgueManager.Infrastructure.Services
{
    public class PdfService : IPdfService
    {
        // Font hỗ trợ tiếng Việt Unicode
        private const string VietnameseFont = "Times New Roman";

        public PdfService()
        {
            // Cấu hình License Cộng đồng (Miễn phí)
            QuestPDF.Settings.License = LicenseType.Community;
        }

        public byte[] GenerateHandoverRecord(CorpseDetailDto data)
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    // Cấu hình trang A4
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    // Sử dụng font Times New Roman - hỗ trợ tiếng Việt Unicode tốt
                    page.DefaultTextStyle(x => x.FontFamily(VietnameseFont).FontSize(11));

                    // 1. Header (Tiêu đề)
                    page.Header().Column(col =>
                    {
                        col.Item().Text("CỘNG HÒA XÃ HỘI CHỦ NGHĨA VIỆT NAM").Bold().FontSize(12).AlignCenter();
                        col.Item().Text("Độc lập - Tự do - Hạnh phúc").FontSize(12).AlignCenter();
                        col.Item().PaddingTop(5).LineHorizontal(1);

                        col.Item().PaddingTop(20).Text("BIÊN BẢN BÀN GIAO THI THỂ").Bold().FontSize(20).FontColor(Colors.Blue.Medium).AlignCenter();
                        col.Item().Text($"(Số phiếu: {data.Id:000000})").FontSize(10).Italic().AlignCenter();
                    });

                    // 2. Content (Nội dung)
                    page.Content().PaddingTop(15).Column(col =>
                    {
                        col.Item().Text($"Hôm nay, ngày {DateTime.Now:dd} tháng {DateTime.Now:MM} năm {DateTime.Now:yyyy}, tại Nhà đại thể Bệnh viện.").FontSize(11);
                        col.Item().PaddingTop(8).Text("Chúng tôi gồm có:").Bold();

                        // Bảng thông tin thi thể
                        col.Item().PaddingTop(10).Text("I. THÔNG TIN THI THỂ").Bold().FontSize(12).FontColor(Colors.Blue.Darken2);
                        col.Item().PaddingTop(5).Border(1).BorderColor(Colors.Grey.Lighten2).Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(150);
                                columns.RelativeColumn();
                            });

                            // Helper function vẽ hàng
                            void AddRow(string label, string value)
                            {
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(label).SemiBold();
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(value ?? "-");
                            }

                            AddRow("Họ và Tên:", data.FullName.ToUpper());
                            AddRow("Giới tính:", data.Gender);
                            AddRow("Tuổi:", data.Age?.ToString() ?? "Chưa rõ");
                            AddRow("Số CCCD:", data.IdentityNumber);
                            AddRow("Ngày giờ tiếp nhận:", data.ReceptionTime.ToString("HH:mm dd/MM/yyyy"));
                            AddRow("Thời gian tử vong:", data.DeathTime?.ToString("HH:mm dd/MM/yyyy") ?? "Chưa xác định");
                            AddRow("Vị trí lưu kho:", data.StorageLocation);
                            AddRow("Trạng thái:", data.Status);
                            AddRow("Nguyên nhân tử vong:", data.CauseOfDeath);
                            AddRow("Đặc điểm nhận dạng:", data.HealthTags);
                        });

                        // Thông tin thân nhân
                        col.Item().PaddingTop(15).Text("II. THÔNG TIN THÂN NHÂN").Bold().FontSize(12).FontColor(Colors.Blue.Darken2);
                        col.Item().PaddingTop(5).Border(1).BorderColor(Colors.Grey.Lighten2).Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(150);
                                columns.RelativeColumn();
                            });

                            // Helper function vẽ hàng
                            void AddRow(string label, string value)
                            {
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(label).SemiBold();
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(string.IsNullOrEmpty(value) ? "-" : value);
                            }

                            AddRow("Họ tên người nhận:", data.RelativeName);
                            AddRow("Số điện thoại:", data.RelativePhone);
                            AddRow("Địa chỉ:", data.RelativeAddress);
                        });

                        // Tài sản cá nhân
                        col.Item().PaddingTop(15).Text("III. TÀI SẢN CÁ NHÂN").Bold().FontSize(12).FontColor(Colors.Blue.Darken2);
                        col.Item().PaddingTop(5).Border(1).BorderColor(Colors.Grey.Lighten2).Padding(8)
                            .Text(string.IsNullOrEmpty(data.BelongingsInfo) ? "Không có" : data.BelongingsInfo);

                        // Chi phí
                        col.Item().PaddingTop(15).Text("IV. CHI PHÍ LƯU TRỮ").Bold().FontSize(12).FontColor(Colors.Blue.Darken2);
                        col.Item().PaddingTop(5).Border(1).BorderColor(Colors.Grey.Lighten2).Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(150);
                                columns.RelativeColumn();
                            });

                            // Helper function vẽ hàng
                            void AddRow(string label, string value)
                            {
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(label).SemiBold();
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(value);
                            }

                            AddRow("Thời gian lưu:", $"{data.DaysInStorage} ngày");
                            AddRow("Đơn giá:", string.Format("{0:N0} VNĐ/ngày", data.PricePerDay));
                            AddRow("TỔNG CHI PHÍ:", string.Format("{0:N0} VNĐ", data.TotalCost));
                        });

                        col.Item().PaddingTop(15).Text("Đại diện gia đình/Người nhận xác nhận đã kiểm tra kỹ lưỡng, nhận bàn giao thi thể và tư trang (nếu có) đầy đủ.").Italic();
                    });

                    // 3. Footer - Chữ ký
                    page.Footer().PaddingTop(15).Column(col =>
                    {
                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text("ĐẠI DIỆN BÊN GIAO").Bold().AlignCenter();
                                c.Item().Text("(Ký, ghi rõ họ tên)").FontSize(9).Italic().AlignCenter();
                                c.Item().PaddingTop(50).Text("............................").AlignCenter();
                            });

                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text("ĐẠI DIỆN BÊN NHẬN").Bold().AlignCenter();
                                c.Item().Text("(Ký, ghi rõ họ tên)").FontSize(9).Italic().AlignCenter();
                                c.Item().PaddingTop(50).Text("............................").AlignCenter();
                            });
                        });

                        col.Item().PaddingTop(20).Text($"In lúc: {DateTime.Now:HH:mm dd/MM/yyyy}").FontSize(8).FontColor(Colors.Grey.Medium).AlignCenter();
                        col.Item().Text("Hệ thống quản lý nhà xác - MorgueManager").FontSize(8).FontColor(Colors.Grey.Medium).AlignCenter();
                    });
                });
            });

            return document.GeneratePdf();
        }
    }
}
