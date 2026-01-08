namespace MorgueManager.Core.Enums;

/// <summary>
/// Quyền hạn trong hệ thống Reports
/// </summary>
public enum ReportPermission
{
    /// <summary>
    /// Xem báo cáo (tất cả users)
    /// </summary>
    ViewReports = 1,

    /// <summary>
    /// Xem trước báo cáo
    /// </summary>
    PreviewReports = 2,

    /// <summary>
    /// Xuất báo cáo PDF (Admin only)
    /// </summary>
    ExportPdf = 10,

    /// <summary>
    /// Xuất báo cáo Excel (Admin only)
    /// </summary>
    ExportExcel = 11,

    /// <summary>
    /// Gửi email báo cáo (Admin only)
    /// </summary>
    SendEmail = 20,

    /// <summary>
    /// Lên lịch báo cáo tự động (Admin only)
    /// </summary>
    ScheduleReports = 30,

    /// <summary>
    /// Quản lý template báo cáo (Admin only)
    /// </summary>
    ManageTemplates = 40,

    /// <summary>
    /// Xem audit log (Admin only)
    /// </summary>
    ViewAuditLog = 50,

    /// <summary>
    /// Xóa báo cáo đã lưu (Admin only)
    /// </summary>
    DeleteReports = 60
}
