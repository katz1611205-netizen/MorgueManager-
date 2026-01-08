using MorgueManager.Core.Common;
using MorgueManager.Core.DTOs;

namespace MorgueManager.Core.Interfaces.Services;

/// <summary>
/// Interface cho dịch vụ báo cáo - Đồng bộ với Dashboard và StorageMap
/// </summary>
public interface IReportService
{
    #region Báo cáo dữ liệu (Data Reports)

    /// <summary>
    /// Lấy báo cáo thống nhất - Đồng bộ với Dashboard và StorageMap
    /// </summary>
    Task<ServiceResult<UnifiedReportDto>> GetUnifiedReportAsync(DateTime? fromDate, DateTime? toDate);

    /// <summary>
    /// Lấy dữ liệu báo cáo tổng hợp
    /// </summary>
    Task<ServiceResult<ReportSummaryDto>> GetSummaryReportAsync(DateTime? fromDate, DateTime? toDate);

    /// <summary>
    /// Lấy dữ liệu báo cáo kho lạnh
    /// </summary>
    Task<ServiceResult<StorageReportDto>> GetStorageReportAsync(DateTime? fromDate, DateTime? toDate);

    /// <summary>
    /// Lấy dữ liệu báo cáo tài chính
    /// </summary>
    Task<ServiceResult<FinancialReportDto>> GetFinancialReportAsync(DateTime? fromDate, DateTime? toDate);

    /// <summary>
    /// Lấy dữ liệu báo cáo quá hạn
    /// </summary>
    Task<ServiceResult<OverdueReportDto>> GetOverdueReportAsync(int warningThresholdDays = 15);

    #endregion

    #region Kiểm tra đồng bộ (Sync Check)

    /// <summary>
    /// Kiểm tra đồng bộ dữ liệu giữa Report, Dashboard và StorageMap
    /// </summary>
    Task<ServiceResult<DataSyncCheckDto>> CheckDataSyncAsync();

    #endregion

    #region Xuất báo cáo (Export Reports)

    /// <summary>
    /// Xuất báo cáo tổng hợp ra PDF
    /// </summary>
    Task<ServiceResult<byte[]>> ExportSummaryToPdfAsync(DateTime? fromDate, DateTime? toDate);

    /// <summary>
    /// Xuất báo cáo tổng hợp ra Excel
    /// </summary>
    Task<ServiceResult<byte[]>> ExportSummaryToExcelAsync(DateTime? fromDate, DateTime? toDate);

    /// <summary>
    /// Xuất báo cáo kho lạnh ra PDF
    /// </summary>
    Task<ServiceResult<byte[]>> ExportStorageToPdfAsync(DateTime? fromDate, DateTime? toDate);

    /// <summary>
    /// Xuất báo cáo kho lạnh ra Excel
    /// </summary>
    Task<ServiceResult<byte[]>> ExportStorageToExcelAsync(DateTime? fromDate, DateTime? toDate);

    /// <summary>
    /// Xuất báo cáo tài chính ra PDF
    /// </summary>
    Task<ServiceResult<byte[]>> ExportFinancialToPdfAsync(DateTime? fromDate, DateTime? toDate);

    /// <summary>
    /// Xuất báo cáo tài chính ra Excel
    /// </summary>
    Task<ServiceResult<byte[]>> ExportFinancialToExcelAsync(DateTime? fromDate, DateTime? toDate);

    /// <summary>
    /// Xuất báo cáo quá hạn ra PDF
    /// </summary>
    Task<ServiceResult<byte[]>> ExportOverdueToPdfAsync(int warningThresholdDays = 15);

    /// <summary>
    /// Xuất báo cáo quá hạn ra Excel
    /// </summary>
    Task<ServiceResult<byte[]>> ExportOverdueToExcelAsync(int warningThresholdDays = 15);

    #endregion
}
