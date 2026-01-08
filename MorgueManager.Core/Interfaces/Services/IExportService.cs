using MorgueManager.Core.Common;
using MorgueManager.Core.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MorgueManager.Core.Interfaces.Services
{
    /// <summary>
    /// Service xu?t báo cáo
    /// </summary>
    public interface IExportService
    {
        /// <summary>
        /// Xu?t danh sách thi th? ra Excel
        /// </summary>
        Task<ServiceResult<byte[]>> ExportCorpseListToExcelAsync(CorpseFilterRequest? filter = null);

        /// <summary>
        /// Xu?t báo cáo th?ng kê ra PDF
        /// </summary>
        Task<ServiceResult<byte[]>> ExportStatisticsReportAsync(DateTime? fromDate, DateTime? toDate);

        /// <summary>
        /// Xu?t l?ch s? ho?t ??ng ra Excel
        /// </summary>
        Task<ServiceResult<byte[]>> ExportActivityLogToExcelAsync(ActivityLogFilterRequest? filter = null);

        /// <summary>
        /// Xu?t báo cáo công su?t kho l?nh ra PDF
        /// </summary>
        Task<ServiceResult<byte[]>> ExportStorageCapacityReportAsync(DateTime? fromDate, DateTime? toDate);

        /// <summary>
        /// Xu?t báo cáo tài chính (chi phí l?u tr?) ra PDF
        /// </summary>
        Task<ServiceResult<byte[]>> ExportFinancialReportAsync(DateTime? fromDate, DateTime? toDate);

        /// <summary>
        /// Xu?t báo cáo b?o trì ra Excel
        /// </summary>
        Task<ServiceResult<byte[]>> ExportMaintenanceReportAsync(DateTime? fromDate, DateTime? toDate);

        /// <summary>
        /// Xu?t s? ?? kho l?nh ra PDF (b?n ?? hi?n t?i)
        /// </summary>
        Task<ServiceResult<byte[]>> ExportStorageMapToPdfAsync();

        /// <summary>
        /// Xu?t danh sách ng?n l?nh ra Excel
        /// </summary>
        Task<ServiceResult<byte[]>> ExportStorageListToExcelAsync();

        /// <summary>
        /// L?y d? li?u báo cáo t?ng h?p
        /// </summary>
        Task<ServiceResult<ReportSummaryDto>> GetReportSummaryAsync(DateTime? fromDate, DateTime? toDate);
    }
}
