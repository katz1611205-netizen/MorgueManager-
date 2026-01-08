using System.Net.Http.Json;
using MorgueManager.Core.DTOs;
using Microsoft.Extensions.Logging;
using MorgueManager.MauiApp.Settings;

namespace MorgueManager.MauiApp.Services
{
    /// <summary>
    /// Interface cho Report API Service - Đồng bộ với Dashboard và StorageMap
    /// </summary>
    public interface IReportApiService
    {
        // Unified Report (đồng bộ)
        Task<UnifiedReportDto?> GetUnifiedReportAsync(DateTime? fromDate, DateTime? toDate);
        Task<DataSyncCheckDto?> CheckDataSyncAsync();

        // Data endpoints
        Task<ReportSummaryDto?> GetReportSummaryAsync(DateTime? fromDate, DateTime? toDate);
        Task<StorageReportDto?> GetStorageReportAsync(DateTime? fromDate, DateTime? toDate);
        Task<FinancialReportDto?> GetFinancialReportAsync(DateTime? fromDate, DateTime? toDate);
        Task<OverdueReportDto?> GetOverdueReportAsync(int warningThresholdDays = 15);

        // Export endpoints
        Task<byte[]?> ExportSummaryPdfAsync(DateTime? fromDate, DateTime? toDate);
        Task<byte[]?> ExportSummaryExcelAsync(DateTime? fromDate, DateTime? toDate);
        Task<byte[]?> ExportStoragePdfAsync(DateTime? fromDate, DateTime? toDate);
        Task<byte[]?> ExportStorageExcelAsync(DateTime? fromDate, DateTime? toDate);
        Task<byte[]?> ExportFinancialPdfAsync(DateTime? fromDate, DateTime? toDate);
        Task<byte[]?> ExportFinancialExcelAsync(DateTime? fromDate, DateTime? toDate);
        Task<byte[]?> ExportOverduePdfAsync(int warningThresholdDays = 15);
        Task<byte[]?> ExportOverdueExcelAsync(int warningThresholdDays = 15);
    }

    public class ReportApiService : IReportApiService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<ReportApiService> _logger;

        public ReportApiService(IHttpClientFactory httpClientFactory, ILogger<ReportApiService> logger)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;

            _logger.LogInformation($"✅ ReportApiService initialized with base URL: {AppSettings.WebApiBaseUrl}");
        }

        #region Unified Report Methods (Đồng bộ)

        public async Task<UnifiedReportDto?> GetUnifiedReportAsync(DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                var httpClient = _httpClientFactory.CreateClient("ReportApi");
                var query = BuildQueryString(fromDate, toDate);
                var url = $"api/Report/unified{query}";

                _logger.LogInformation($"📊 Calling: GET {url}");

                var response = await httpClient.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError($"❌ API Error ({response.StatusCode}): {errorContent}");
                    return null;
                }

                var result = await response.Content.ReadFromJsonAsync<UnifiedReportDto>();
                _logger.LogInformation($"✅ Unified report loaded - InStorage: {result?.TotalInStorage}, Available: {result?.AvailableSlots}");

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error getting unified report");
                return null;
            }
        }

        public async Task<DataSyncCheckDto?> CheckDataSyncAsync()
        {
            try
            {
                var httpClient = _httpClientFactory.CreateClient("ReportApi");
                var url = "api/Report/sync-check";

                _logger.LogInformation($"🔄 Calling: GET {url}");

                var response = await httpClient.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError($"❌ API Error ({response.StatusCode}): {errorContent}");
                    return null;
                }

                var result = await response.Content.ReadFromJsonAsync<DataSyncCheckDto>();

                if (result?.IsSynced == true)
                {
                    _logger.LogInformation($"✅ Data is synchronized across all modules");
                }
                else
                {
                    _logger.LogWarning($"⚠️ Data sync issues found: {string.Join(", ", result?.Discrepancies ?? [])}");
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error checking data sync");
                return null;
            }
        }

        #endregion

        #region Data Methods

        public async Task<ReportSummaryDto?> GetReportSummaryAsync(DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                var httpClient = _httpClientFactory.CreateClient("ReportApi");
                var query = BuildQueryString(fromDate, toDate);
                var url = $"api/Report/summary/data{query}";

                _logger.LogInformation($"📊 Calling: GET {url}");

                var response = await httpClient.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError($"❌ API Error ({response.StatusCode}): {errorContent}");
                    return null;
                }

                var result = await response.Content.ReadFromJsonAsync<ReportSummaryDto>();
                _logger.LogInformation($"✅ Summary data loaded: {result?.TotalReceived} received, {result?.TotalInStorage} in storage");

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error getting report summary");
                return null;
            }
        }

        public async Task<StorageReportDto?> GetStorageReportAsync(DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                var httpClient = _httpClientFactory.CreateClient("ReportApi");
                var query = BuildQueryString(fromDate, toDate);
                var url = $"api/Report/storage/data{query}";

                _logger.LogInformation($"📊 Calling: GET {url}");

                var response = await httpClient.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError($"❌ API Error ({response.StatusCode}): {errorContent}");
                    return null;
                }

                var result = await response.Content.ReadFromJsonAsync<StorageReportDto>();
                _logger.LogInformation($"✅ Storage data loaded: {result?.TotalSlots} total, {result?.OccupiedSlots} occupied");

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error getting storage report");
                return null;
            }
        }

        public async Task<FinancialReportDto?> GetFinancialReportAsync(DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                var httpClient = _httpClientFactory.CreateClient("ReportApi");
                var query = BuildQueryString(fromDate, toDate);
                var url = $"api/Report/financial/data{query}";

                _logger.LogInformation($"📊 Calling: GET {url}");

                var response = await httpClient.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError($"❌ API Error ({response.StatusCode}): {errorContent}");
                    return null;
                }

                var result = await response.Content.ReadFromJsonAsync<FinancialReportDto>();
                _logger.LogInformation($"✅ Financial data loaded: {result?.TotalRevenue:N0} VND total revenue");

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error getting financial report");
                return null;
            }
        }

        public async Task<OverdueReportDto?> GetOverdueReportAsync(int warningThresholdDays = 15)
        {
            try
            {
                var httpClient = _httpClientFactory.CreateClient("ReportApi");
                var url = $"api/Report/overdue/data?warningThresholdDays={warningThresholdDays}";

                _logger.LogInformation($"📊 Calling: GET {url}");

                var response = await httpClient.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError($"❌ API Error ({response.StatusCode}): {errorContent}");
                    return null;
                }

                var result = await response.Content.ReadFromJsonAsync<OverdueReportDto>();
                _logger.LogInformation($"✅ Overdue data loaded: {result?.TotalOverdueCount} overdue cases");

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error getting overdue report");
                return null;
            }
        }

        #endregion

        #region Export Methods

        public async Task<byte[]?> ExportSummaryPdfAsync(DateTime? fromDate, DateTime? toDate)
        {
            return await ExportReportAsync("api/Report/export/summary/pdf", fromDate, toDate);
        }

        public async Task<byte[]?> ExportSummaryExcelAsync(DateTime? fromDate, DateTime? toDate)
        {
            return await ExportReportAsync("api/Report/export/summary/excel", fromDate, toDate);
        }

        public async Task<byte[]?> ExportStoragePdfAsync(DateTime? fromDate, DateTime? toDate)
        {
            return await ExportReportAsync("api/Report/export/storage/pdf", fromDate, toDate);
        }

        public async Task<byte[]?> ExportStorageExcelAsync(DateTime? fromDate, DateTime? toDate)
        {
            return await ExportReportAsync("api/Report/export/storage/excel", fromDate, toDate);
        }

        public async Task<byte[]?> ExportFinancialPdfAsync(DateTime? fromDate, DateTime? toDate)
        {
            return await ExportReportAsync("api/Report/export/financial/pdf", fromDate, toDate);
        }

        public async Task<byte[]?> ExportFinancialExcelAsync(DateTime? fromDate, DateTime? toDate)
        {
            return await ExportReportAsync("api/Report/export/financial/excel", fromDate, toDate);
        }

        public async Task<byte[]?> ExportOverduePdfAsync(int warningThresholdDays = 15)
        {
            return await ExportReportAsync("api/Report/export/overdue/pdf", null, null, new { WarningThresholdDays = warningThresholdDays });
        }

        public async Task<byte[]?> ExportOverdueExcelAsync(int warningThresholdDays = 15)
        {
            return await ExportReportAsync("api/Report/export/overdue/excel", null, null, new { WarningThresholdDays = warningThresholdDays });
        }

        #endregion

        #region Helper Methods

        private async Task<byte[]?> ExportReportAsync(string endpoint, DateTime? fromDate, DateTime? toDate, object? additionalData = null)
        {
            try
            {
                var httpClient = _httpClientFactory.CreateClient("ReportApi");
                var request = additionalData ?? new { FromDate = fromDate, ToDate = toDate };

                _logger.LogInformation($"📥 Exporting: POST {endpoint}");

                var response = await httpClient.PostAsJsonAsync(endpoint, request);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError($"❌ Export failed ({response.StatusCode}): {errorContent}");
                    return null;
                }

                var bytes = await response.Content.ReadAsByteArrayAsync();
                _logger.LogInformation($"✅ Export successful: {bytes.Length} bytes");

                return bytes;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"❌ Error exporting from {endpoint}");
                return null;
            }
        }

        private string BuildQueryString(DateTime? fromDate, DateTime? toDate)
        {
            var queryParts = new List<string>();

            if (fromDate.HasValue)
                queryParts.Add($"fromDate={fromDate.Value:yyyy-MM-dd}");

            if (toDate.HasValue)
                queryParts.Add($"toDate={toDate.Value:yyyy-MM-dd}");

            return queryParts.Count > 0 ? "?" + string.Join("&", queryParts) : string.Empty;
        }

        #endregion
    }
}
